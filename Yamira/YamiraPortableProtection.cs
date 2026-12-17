using System;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace Yamira
{
    internal static class YamiraPortableProtection
    {
        internal enum ProtectionState { NotManaged, Restricted, Active, Recovery }

        private const string MarkerName = ".__yamira_protection_v1";
        private const string MarkerMagic = "Yamira NTFS protection v1";
        private const int MaximumMarkerSize = 256 * 1024;
        private const AccessControlSections Dacl = AccessControlSections.Access;
        private const InheritanceFlags Descendants = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
        private static readonly SecurityIdentifier Everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
        private static readonly SecurityIdentifier Administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
        private static readonly SecurityIdentifier SystemAccount = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);

        private sealed class Receipt
        {
            internal uint Serial;
            internal string Folder;
            internal string RootBefore, RootAfter, FolderBefore, FolderAfter;
        }

        internal static ProtectionState GetState(YamiraVolumeTarget target, string folderName)
        {
            if (!string.Equals(target.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase))
                return target.IsReadOnly ? ProtectionState.Restricted : ProtectionState.NotManaged;
            return GetStateAt(target.VolumePath, target.Serial, folderName, target.IsReadOnly);
        }

        internal static void Protect(YamiraVolumeTarget target, string folderName)
        {
            YamiraVolumeTarget.RequireCurrent(target, true);
            if (target.IsReadOnly) throw new YamiraOperationException("y_protect_restricted");
            ProtectAt(target.VolumePath, target.Serial, folderName);
        }

        internal static void Remove(YamiraVolumeTarget target, string folderName)
        {
            YamiraVolumeTarget.RequireCurrent(target, true);
            if (target.IsReadOnly) throw new YamiraOperationException("y_protect_restricted");
            RemoveAt(target.VolumePath, target.Serial, folderName);
        }

        internal static ProtectionState GetStateAt(string rootPath, uint serial, string folderName, bool isReadOnly)
        {
            try
            {
                string folder = CombineFolder(rootPath, folderName);
                string marker = Path.Combine(rootPath, MarkerName);
                var attrs = AttributesOrMissing(marker);
                if (attrs == null)
                {
                    if (AttributesOrMissing(folder) != null)
                    {
                        RequireDirectory(folder);
                        if (HasClassicProtection(Directory.GetAccessControl(rootPath, Dacl), Directory.GetAccessControl(folder, Dacl)))
                            return ProtectionState.Active;
                    }
                    if (isReadOnly) return ProtectionState.Restricted;
                    using (var identity = WindowsIdentity.GetCurrent())
                    {
                        var rules = Directory.GetAccessControl(rootPath, Dacl).GetAccessRules(true, true, typeof(SecurityIdentifier));
                        bool denied = rules.OfType<FileSystemAccessRule>().Any(r =>
                            r.AccessControlType == AccessControlType.Deny
                            && (r.PropagationFlags & PropagationFlags.InheritOnly) == 0
                            && (r.FileSystemRights & (FileSystemRights.CreateFiles | FileSystemRights.CreateDirectories)) != 0
                            && (r.IdentityReference.Equals(Everyone) || r.IdentityReference.Equals(identity.User)
                                || (identity.Groups != null && identity.Groups.Contains(r.IdentityReference))));
                        return denied ? ProtectionState.Restricted : ProtectionState.NotManaged;
                    }
                }
                var saved = ReadReceipt(marker, serial, folderName);
                return DaclMatches(ReadDacl(rootPath), saved.RootAfter) && DaclMatches(ReadDacl(folder), saved.FolderAfter)
                    ? ProtectionState.Active : ProtectionState.Recovery;
            }
            catch (IOException) { return ProtectionState.Recovery; }
            catch (UnauthorizedAccessException) { return ProtectionState.Recovery; }
            catch (ArgumentException) { return ProtectionState.Recovery; }
            catch (InvalidOperationException) { return ProtectionState.Recovery; }
            catch (System.Security.SecurityException) { return ProtectionState.Recovery; }
        }

        internal static void ProtectAt(string rootPath, uint serial, string folderName)
        {
            RequireAdministrator();
            string folder = CombineFolder(rootPath, folderName);
            string marker = Path.Combine(rootPath, MarkerName);
            if (AttributesOrMissing(marker) != null)
                throw new YamiraOperationException("y_protect_on");
            if (GetStateAt(rootPath, serial, folderName, false) != ProtectionState.NotManaged)
                throw new YamiraOperationException("y_protect_restricted");

            Directory.CreateDirectory(folder);
            string rootBefore = ReadDacl(rootPath);
            string folderBefore = ReadDacl(folder);
            var rootAcl = FromDacl(rootBefore);
            var folderAcl = FromDacl(folderBefore);
            if (folderAcl.GetAccessRules(true, false, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().Any(r =>
                r.AccessControlType == AccessControlType.Deny && r.IdentityReference.Equals(Everyone)
                && (r.FileSystemRights & (FileSystemRights.CreateFiles | FileSystemRights.CreateDirectories)) != 0))
                throw new YamiraOperationException("y_error_permission_conflict");

            // Classic behavior: one inheritable write denial on the root and a write allowance on the data folder.
            // A well-known SID makes the same rules recognizable on Windows installations in other languages.
            rootAcl.AddAccessRule(ClassicWriteRule(AccessControlType.Deny));
            folderAcl.AddAccessRule(ClassicWriteRule(AccessControlType.Allow));
            string rootAfter = Describe(rootAcl);
            string folderAfter = Describe(folderAcl);
            try
            {
                SetIfExpected(folder, folderBefore, folderAfter);
                SetIfExpected(rootPath, rootBefore, rootAfter);
                if (!HasClassicProtection(Directory.GetAccessControl(rootPath, Dacl), Directory.GetAccessControl(folder, Dacl)))
                    throw new YamiraOperationException("y_error_permission_unverified");
            }
            catch (Exception operationError)
            {
                try
                {
                    if (DaclMatches(ReadDacl(rootPath), rootAfter)) SetIfExpected(rootPath, rootAfter, rootBefore);
                    if (DaclMatches(ReadDacl(folder), folderAfter)) SetIfExpected(folder, folderAfter, folderBefore);
                    if (!DaclMatches(ReadDacl(rootPath), rootBefore) || !DaclMatches(ReadDacl(folder), folderBefore))
                        throw new YamiraOperationException("y_error_permission_unverified");
                }
                catch (Exception rollbackError)
                {
                    throw new YamiraOperationException("y_error_rollback",
                        new AggregateException(operationError, rollbackError));
                }
                throw;
            }
        }

        internal static void RemoveAt(string rootPath, uint serial, string folderName)
        {
            RequireAdministrator();
            string folder = CombineFolder(rootPath, folderName);
            string marker = Path.Combine(rootPath, MarkerName);
            if (AttributesOrMissing(marker) != null)
            {
                // Recovery only for disks protected by the intervening receipt-based build.
                var saved = ReadReceipt(marker, serial, folderName);
                RestorePair(rootPath, folder, saved);
                File.Delete(marker);
                if (AttributesOrMissing(marker) != null) throw new YamiraOperationException("y_error_protection_record");
                return;
            }

            if (AttributesOrMissing(folder) == null)
                throw new YamiraOperationException("y_protect_off");
            RequireDirectory(folder);
            var rootAcl = Directory.GetAccessControl(rootPath, Dacl);
            var folderAcl = Directory.GetAccessControl(folder, Dacl);
            if (!HasClassicProtection(rootAcl, folderAcl))
                throw new YamiraOperationException("y_error_permission_conflict");

            string before = Describe(rootAcl);
            rootAcl.RemoveAccessRuleSpecific(ClassicWriteRule(AccessControlType.Deny));
            SetIfExpected(rootPath, before, Describe(rootAcl));
            if (HasClassicProtection(Directory.GetAccessControl(rootPath, Dacl), folderAcl))
                throw new YamiraOperationException("y_error_permission_unverified");
        }

        private static FileSystemAccessRule ClassicWriteRule(AccessControlType kind)
        {
            return new FileSystemAccessRule(Everyone, FileSystemRights.Write, Descendants, PropagationFlags.None, kind);
        }

        private static bool MatchesClassicWrite(FileSystemAccessRule rule, AccessControlType kind)
        {
            return !rule.IsInherited && rule.IdentityReference.Equals(Everyone) && rule.AccessControlType == kind
                && rule.FileSystemRights == ClassicWriteRule(kind).FileSystemRights
                && rule.InheritanceFlags == Descendants && rule.PropagationFlags == PropagationFlags.None;
        }

        private static bool HasClassicProtection(DirectorySecurity root, DirectorySecurity folder)
        {
            return root.GetAccessRules(true, false, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>()
                .Count(rule => MatchesClassicWrite(rule, AccessControlType.Deny)) == 1
                && folder.GetAccessRules(true, false, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>()
                .Any(rule => MatchesClassicWrite(rule, AccessControlType.Allow));
        }

        private static void RestorePair(string rootPath, string folder, Receipt saved)
        {
            string rootNow = ReadDacl(rootPath);
            string folderNow = AttributesOrMissing(folder) == null ? null : ReadDacl(folder);
            if ((!DaclMatches(rootNow, saved.RootBefore) && !DaclMatches(rootNow, saved.RootAfter)) ||
                (folderNow != null && !DaclMatches(folderNow, saved.FolderBefore) && !DaclMatches(folderNow, saved.FolderAfter)))
                throw new YamiraOperationException("y_error_permission_conflict");

            // Remove the root policy first, so its inheritance is no longer in effect when the folder is restored.
            if (DaclMatches(rootNow, saved.RootAfter)) SetIfExpected(rootPath, saved.RootAfter, saved.RootBefore);
            if (folderNow != null && DaclMatches(folderNow, saved.FolderAfter)) SetIfExpected(folder, saved.FolderAfter, saved.FolderBefore);
            if (!DaclMatches(ReadDacl(rootPath), saved.RootBefore) || (folderNow != null && !DaclMatches(ReadDacl(folder), saved.FolderBefore)))
                throw new YamiraOperationException("y_error_permission_unverified");
        }

        private static DirectorySecurity BuildDataFolderPolicy(string before)
        {
            // Windows converts inherited ACEs to explicit ACEs when inheritance is stopped.
            // Materialize that conversion before recording the policy so another host sees the same rules.
            var original = new RawSecurityDescriptor(before);
            if (original.DiscretionaryAcl == null) throw new YamiraOperationException("y_error_permission_conflict");
            var copy = new RawAcl(original.DiscretionaryAcl.Revision, original.DiscretionaryAcl.Count);
            foreach (GenericAce originalAce in original.DiscretionaryAcl)
            {
                GenericAce ace = originalAce.Copy();
                ace.AceFlags &= ~AceFlags.Inherited;
                copy.InsertAce(copy.Count, ace);
            }
            original.DiscretionaryAcl = copy;
            original.SetFlags(original.ControlFlags | ControlFlags.DiscretionaryAclProtected);
            var rules = FromDacl(original.GetSddlForm(Dacl));
            if (!rules.AreAccessRulesCanonical)
                throw new YamiraOperationException("y_error_permission_conflict");
            // The original desktop user's SID is not needed to restore this directory on another PC.
            AddPortableAdministrator(rules);
            return rules;
        }

        private static void AddPortableAdministrator(DirectorySecurity rules)
        {
            var adminRights = FileSystemRights.ReadPermissions | FileSystemRights.ChangePermissions;
            var obstructed = rules.GetAccessRules(true, true, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>()
                .Any(r => r.AccessControlType == AccessControlType.Deny && (r.PropagationFlags & PropagationFlags.InheritOnly) == 0 &&
                    (r.FileSystemRights & adminRights) != 0 && (r.IdentityReference.Equals(Everyone) || r.IdentityReference.Equals(Administrators)
                    || r.IdentityReference.Equals(new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null))));
            if (obstructed) throw new YamiraOperationException("y_error_permission_conflict");
            rules.AddAccessRule(new FileSystemAccessRule(Administrators, adminRights, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
        }

        private static void AddRootProtection(DirectorySecurity rules)
        {
            // Well-known groups keep this reversible on another Windows PC with an elevated administrator.
            // This does not give administrators content-write permission or grant Everyone any new rights.
            AddPortableAdministrator(rules);
            rules.AddAccessRule(new FileSystemAccessRule(Everyone, FileSystemRights.Write | FileSystemRights.Delete | FileSystemRights.DeleteSubdirectoriesAndFiles,
                Descendants, PropagationFlags.None, AccessControlType.Deny));
        }

        private static void RequireAdministrator()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                if (!new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator))
                    throw new YamiraOperationException("y_error_admin_required");
            }
        }

        private static string CombineFolder(string root, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name == "." || name == ".." || name.Equals(MarkerName, StringComparison.OrdinalIgnoreCase)
                || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Path.IsPathRooted(name))
                throw new YamiraOperationException("y_error_unsafe_path");
            RequireDirectory(root);
            return Path.Combine(root, name);
        }

        private static FileAttributes? AttributesOrMissing(string path)
        {
            try { return File.GetAttributes(path); }
            catch (FileNotFoundException) { return null; }
        }

        private static void RequireDirectory(string path)
        {
            var attrs = File.GetAttributes(path);
            if ((attrs & FileAttributes.Directory) == 0 || (attrs & FileAttributes.ReparsePoint) != 0)
                throw new YamiraOperationException("y_error_unsafe_path");
        }

        private static string Describe(DirectorySecurity acl) => acl.GetSecurityDescriptorSddlForm(Dacl);

        private static string ReadDacl(string directory)
        {
            RequireDirectory(directory);
            return Describe(Directory.GetAccessControl(directory, Dacl));
        }

        // The filesystem may sort equivalent ACEs. Keep ordering between deny/allow and
        // inherited/explicit runs; compare binary ACEs within each equivalent run.
        private static bool DaclMatches(string left, string right)
        {
            if (string.Equals(left, right, StringComparison.Ordinal)) return true;
            var a = new RawSecurityDescriptor(left);
            var b = new RawSecurityDescriptor(right);
            const ControlFlags relevant = ControlFlags.DiscretionaryAclPresent | ControlFlags.DiscretionaryAclProtected;
            if ((a.ControlFlags & relevant) != (b.ControlFlags & relevant)) return false;
            if (a.DiscretionaryAcl == null || b.DiscretionaryAcl == null) return a.DiscretionaryAcl == b.DiscretionaryAcl;
            if (a.DiscretionaryAcl.Count != b.DiscretionaryAcl.Count) return false;
            int Group(GenericAce ace) => ((int)ace.AceType << 8) | (int)(ace.AceFlags & AceFlags.Inherited);
            string Token(GenericAce ace)
            {
                var data = new byte[ace.BinaryLength];
                ace.GetBinaryForm(data, 0);
                return Convert.ToBase64String(data);
            }
            for (int first = 0; first < a.DiscretionaryAcl.Count;)
            {
                int group = Group(a.DiscretionaryAcl[first]);
                if (Group(b.DiscretionaryAcl[first]) != group) return false;
                int endA = first + 1, endB = first + 1;
                while (endA < a.DiscretionaryAcl.Count && Group(a.DiscretionaryAcl[endA]) == group) endA++;
                while (endB < b.DiscretionaryAcl.Count && Group(b.DiscretionaryAcl[endB]) == group) endB++;
                if (endA != endB) return false;
                var range = Enumerable.Range(first, endA - first);
                if (!range.Select(i => Token(a.DiscretionaryAcl[i])).OrderBy(x => x, StringComparer.Ordinal)
                    .SequenceEqual(range.Select(i => Token(b.DiscretionaryAcl[i])).OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal)) return false;
                first = endA;
            }
            return true;
        }

        private static DirectorySecurity FromDacl(string sddl)
        {
            var acl = new DirectorySecurity();
            acl.SetSecurityDescriptorSddlForm(sddl, Dacl);
            return acl;
        }

        private static void SetIfExpected(string directory, string expected, string next)
        {
            if (!DaclMatches(ReadDacl(directory), expected))
                throw new YamiraOperationException("y_error_permission_conflict");
            if (next != expected)
                Directory.SetAccessControl(directory, FromDacl(next));
            if (!DaclMatches(ReadDacl(directory), next))
                throw new YamiraOperationException("y_error_permission_unverified");
        }

        private static Receipt ReadReceipt(string path, uint serial, string folder)
        {
            FileAttributes? attrs = AttributesOrMissing(path);
            if (attrs == null) throw new YamiraOperationException("y_error_protection_record");
            if ((attrs.Value & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                throw new YamiraOperationException("y_error_unsafe_path");

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var security = File.GetAccessControl(path, AccessControlSections.Access | AccessControlSections.Owner);
                var owner = security.GetOwner(typeof(SecurityIdentifier));
                var rules = security.GetAccessRules(true, true, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().ToArray();
                if (!security.AreAccessRulesProtected || !(Administrators.Equals(owner) || SystemAccount.Equals(owner))
                    || rules.Length != 2 || rules.Any(r => r.IsInherited || r.AccessControlType != AccessControlType.Allow
                        || r.FileSystemRights != FileSystemRights.FullControl || !(r.IdentityReference.Equals(Administrators) || r.IdentityReference.Equals(SystemAccount)))
                    || !rules.Any(r => r.IdentityReference.Equals(Administrators)) || !rules.Any(r => r.IdentityReference.Equals(SystemAccount)))
                    throw new YamiraOperationException("y_error_protection_record");
                if (stream.Length <= 0 || stream.Length > MaximumMarkerSize)
                    throw new YamiraOperationException("y_error_protection_record");

                using (var reader = new BinaryReader(stream, new UTF8Encoding(false, true), true))
                {
                    if (reader.ReadString() != MarkerMagic || reader.ReadUInt32() != serial ||
                        !string.Equals(reader.ReadString(), folder, StringComparison.OrdinalIgnoreCase))
                        throw new YamiraOperationException("y_error_protection_record");
                    var result = new Receipt { Serial = serial, Folder = folder, RootBefore = reader.ReadString(),
                        RootAfter = reader.ReadString(), FolderBefore = reader.ReadString(), FolderAfter = reader.ReadString() };
                    if (stream.Position != stream.Length) throw new YamiraOperationException("y_error_protection_record");

                    // Accept only the exact permission changes this version can make.
                    var expectedRoot = FromDacl(result.RootBefore);
                    AddRootProtection(expectedRoot);
                    var expectedFolder = BuildDataFolderPolicy(result.FolderBefore);
                    if (!DaclMatches(Describe(expectedRoot), result.RootAfter) || !DaclMatches(Describe(expectedFolder), result.FolderAfter))
                        throw new YamiraOperationException("y_error_protection_record");
                    return result;
                }
            }
        }
    }
}
