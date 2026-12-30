using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace Yamira
{
    internal static class YamiraPortableProtection
    {
        internal enum ProtectionState { NotManaged, Restricted, Active, Recovery }

        private const string ManagedMarkerName = ".__yamira_protection_v2";
        private const string ManagedMagic = "Yamira NTFS rule ownership v2";
        private const AccessControlSections Dacl = AccessControlSections.Access;
        private const InheritanceFlags Descendants = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
        private static readonly SecurityIdentifier Everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
        private static readonly SecurityIdentifier Administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
        private static readonly SecurityIdentifier SystemAccount = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);

        internal static ProtectionState GetState(YamiraVolumeTarget target, string folderName)
        {
            if (!string.Equals(target.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase))
                return target.IsReadOnly ? ProtectionState.Restricted : ProtectionState.NotManaged;
            return GetStateAt(target.VolumePath, target.Serial, folderName, target.IsReadOnly);
        }

        internal static void Protect(YamiraVolumeTarget target, string folderName)
        {
            target.WithExclusiveOperation(() =>
            {
                YamiraVolumeTarget.RequireCurrent(target, true);
                if (target.IsReadOnly) throw new YamiraOperationException("y_protect_restricted");
                ProtectAt(target.VolumePath, target.Serial, folderName);
            });
        }

        internal static void Remove(YamiraVolumeTarget target, string folderName)
        {
            target.WithExclusiveOperation(() =>
            {
                YamiraVolumeTarget.RequireCurrent(target, true);
                if (target.IsReadOnly) throw new YamiraOperationException("y_protect_restricted");
                RemoveAt(target.VolumePath, target.Serial, folderName);
            });
        }

        internal static ProtectionState GetStateAt(string rootPath, uint serial, string folderName, bool isReadOnly)
        {
            try
            {
                if (isReadOnly) return ProtectionState.Restricted;
                string folder = CombineFolder(rootPath, folderName);
                string owned = Path.Combine(rootPath, ManagedMarkerName);
                if (AttributesOrMissing(owned) != null)
                {
                    using (OpenManagedRecord(owned, serial, folderName, false, out ulong folderId, out bool rootAdmin, out bool dataAdmin))
                    using (var root = new DirectoryHandle(rootPath, false))
                    {
                        if (AttributesOrMissing(folder) == null) return ProtectionState.Recovery;
                        using (var data = new DirectoryHandle(folder, false))
                        {
                            var rootAcl = root.Read();
                            var dataAcl = data.Read();
                            bool valid = root.VolumeSerial == serial && data.VolumeSerial == serial && data.Id == folderId &&
                                (!rootAdmin || HasExactRule(rootAcl, PortableAdminRule())) &&
                                (!dataAdmin || HasExactRule(dataAcl, PortableAdminRule())) &&
                                HasExactRule(rootAcl, ManagedRule(true)) && HasExactRule(dataAcl, ManagedRule(false));
                            return valid ? ProtectionState.Active : ProtectionState.Recovery;
                        }
                    }
                }
                if (HasExactRule(Directory.GetAccessControl(rootPath, Dacl), ManagedRule(true)) ||
                    (AttributesOrMissing(folder) != null && HasManagedDataRule(folder)))
                    return ProtectionState.Recovery;
                // Any unrelated Windows write restriction is not Yamira protection.
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    var rules = Directory.GetAccessControl(rootPath, Dacl).GetAccessRules(true, true, typeof(SecurityIdentifier));
                    bool denied = rules.OfType<FileSystemAccessRule>().Any(r =>
                        r.AccessControlType == AccessControlType.Deny &&
                        (r.PropagationFlags & PropagationFlags.InheritOnly) == 0 &&
                        (r.FileSystemRights & (FileSystemRights.CreateFiles | FileSystemRights.CreateDirectories)) != 0 &&
                        (r.IdentityReference.Equals(Everyone) || r.IdentityReference.Equals(identity.User) ||
                            (identity.Groups != null && identity.Groups.Contains(r.IdentityReference))));
                    return denied ? ProtectionState.Restricted : ProtectionState.NotManaged;
                }
            }
            catch (Win32Exception) { return ProtectionState.Recovery; }
            catch (IOException) { return ProtectionState.Recovery; }
            catch (UnauthorizedAccessException) { return ProtectionState.Recovery; }
            catch (ArgumentException) { return ProtectionState.Recovery; }
            catch (FormatException) { return ProtectionState.Recovery; }
            catch (OverflowException) { return ProtectionState.Recovery; }
            catch (InvalidOperationException) { return ProtectionState.Recovery; }
            catch (SecurityException) { return ProtectionState.Recovery; }
        }

        internal static void ProtectAt(string rootPath, uint serial, string folderName)
        {
            RequireAdministrator();
            string folder = CombineFolder(rootPath, folderName);
            string marker = Path.Combine(rootPath, ManagedMarkerName);
            if (GetStateAt(rootPath, serial, folderName, false) != ProtectionState.NotManaged)
                throw new YamiraOperationException("y_protect_restricted");

            using (var root = new DirectoryHandle(rootPath, true))
            {
                if (root.VolumeSerial != serial) throw new YamiraOperationException("y_usb_target_changed");
                ValidateOutsideTree(rootPath, folder);
                Directory.CreateDirectory(folder);
                using (var data = new DirectoryHandle(folder, true))
                {
                    // A rule must be uniquely owned, not merged with a pre-existing rule.
                    if (data.VolumeSerial != serial) throw new YamiraOperationException("y_usb_target_changed");
                    RequireAvailableRule(root.Read(), ManagedRule(true));
                    RequireAvailableRule(data.Read(), ManagedRule(false));
                    RequireWritableDataPolicy(data.Read());
                    bool rootAdmin = NeedsPortableAdmin(root.Read()), dataAdmin = NeedsPortableAdmin(data.Read());
                    // The record identifies the owned rules and the actual folder. It contains
                    // no old ACL snapshot and no machine-specific identity.
                    WriteManagedRecord(marker, serial, folderName, data.Id, rootAdmin, dataAdmin);
                    bool attemptedRoot = false, attemptedData = false, attemptedRootAdmin = false, attemptedDataAdmin = false;
                    try
                    {
                        if (rootAdmin) ChangeRule(root, PortableAdminRule(), true, () => attemptedRootAdmin = true);
                        if (dataAdmin) ChangeRule(data, PortableAdminRule(), true, () => attemptedDataAdmin = true);
                        ChangeRule(data, ManagedRule(false), true, () => attemptedData = true);
                        ChangeRule(root, ManagedRule(true), true, () => attemptedRoot = true);
                        ValidateOutsideTree(rootPath, folder);
                        if (!HasExactRule(root.Read(), ManagedRule(true)) ||
                            !HasExactRule(data.Read(), ManagedRule(false)))
                            throw new YamiraOperationException("y_error_permission_unverified");
                    }
                    catch (Exception operation)
                    {
                        try
                        {
                            if (attemptedRoot) RemoveIfPresent(root, ManagedRule(true));
                            if (attemptedData) RemoveIfPresent(data, ManagedRule(false));
                            if (attemptedDataAdmin) RemoveIfPresent(data, PortableAdminRule());
                            if (attemptedRootAdmin) RemoveIfPresent(root, PortableAdminRule());
                            using (var receipt = OpenManagedRecord(marker, serial, folderName, true, out ulong id, out _, out _))
                            {
                                if (id != data.Id) throw new YamiraOperationException("y_error_protection_record");
                                DeleteManagedRecord(receipt);
                            }
                        }
                        catch (Exception rollback)
                        {
                            throw new YamiraOperationException("y_error_rollback", new AggregateException(operation, rollback));
                        }
                        throw;
                    }
                }
            }
        }

        internal static void RemoveAt(string rootPath, uint serial, string folderName)
        {
            RequireAdministrator();
            string folder = CombineFolder(rootPath, folderName);
            string marker = Path.Combine(rootPath, ManagedMarkerName);
            if (AttributesOrMissing(marker) != null)
            {
                using (var record = OpenManagedRecord(marker, serial, folderName, true, out ulong folderId, out bool rootAdmin, out bool dataAdmin))
                using (var root = new DirectoryHandle(rootPath, true))
                {
                    if (root.VolumeSerial != serial) throw new YamiraOperationException("y_usb_target_changed");
                    if (rootAdmin) RequireRemovableRule(root.Read(), PortableAdminRule());
                    if (AttributesOrMissing(folder) != null)
                    {
                        using (var data = new DirectoryHandle(folder, true))
                        {
                            if (data.VolumeSerial != serial || data.Id != folderId) throw new YamiraOperationException("y_error_permission_conflict");
                            // Validate both before the first modification; recover safely if
                            // previous interruption already removed either owned rule.
                            RequireRemovableRule(root.Read(), ManagedRule(true));
                            RequireRemovableRule(data.Read(), ManagedRule(false));
                            if (dataAdmin) RequireRemovableRule(data.Read(), PortableAdminRule());
                            RemoveIfPresent(root, ManagedRule(true));
                            RemoveIfPresent(data, ManagedRule(false));
                            if (dataAdmin) RemoveIfPresent(data, PortableAdminRule());
                            if (rootAdmin) RemoveIfPresent(root, PortableAdminRule());
                        }
                    }
                    else
                    {
                        // A missing directory might have been moved rather than deleted.
                        // Keep ownership information; never report full recovery blindly.
                        throw new YamiraOperationException("y_error_permission_conflict");
                    }
                    DeleteManagedRecord(record);
                }
                return;
            }

            // No ownership record means no permission changes. Never remove an
            // unrelated or unrecognized rule on the basis of its appearance.
            if (HasExactRule(Directory.GetAccessControl(rootPath, Dacl), ManagedRule(true)) ||
                (AttributesOrMissing(folder) != null && HasManagedDataRule(folder)))
                throw new YamiraOperationException("y_error_protection_record");
            throw new YamiraOperationException("y_protect_off");
        }

        // Deny both modification and deletion outside the dedicated data directory.
        // The data directory can modify its contents but cannot be deleted by this grant.
        private static FileSystemAccessRule ManagedRule(bool root)
        {
            var rights = FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles;
            if (root) rights |= FileSystemRights.Delete;
            return new FileSystemAccessRule(Everyone, rights, Descendants, PropagationFlags.None,
                root ? AccessControlType.Deny : AccessControlType.Allow);
        }

        private static FileSystemAccessRule PortableAdminRule() =>
            new FileSystemAccessRule(Administrators, FileSystemRights.ReadPermissions | FileSystemRights.ChangePermissions |
                FileSystemRights.ReadAttributes, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow);

        private static bool NeedsPortableAdmin(DirectorySecurity acl)
        {
            var needed = PortableAdminRule();
            var auth = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
            if (acl.GetAccessRules(true, true, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().Any(r =>
                r.AccessControlType == AccessControlType.Deny && (r.PropagationFlags & PropagationFlags.InheritOnly) == 0 &&
                (r.FileSystemRights & needed.FileSystemRights) != 0 &&
                (r.IdentityReference.Equals(Everyone) || r.IdentityReference.Equals(Administrators) || r.IdentityReference.Equals(auth))))
                throw new YamiraOperationException("y_error_permission_conflict");
            var existing = RuleSlot(acl, needed);
            if (existing.Length == 0) return true;
            if (existing.Length == 1 && (existing[0].FileSystemRights & needed.FileSystemRights) == needed.FileSystemRights) return false;
            throw new YamiraOperationException("y_error_permission_conflict");
        }

        private static bool HasManagedDataRule(string folder)
        {
            RequireDirectory(folder);
            return HasExactRule(Directory.GetAccessControl(folder, Dacl), ManagedRule(false));
        }

        private static bool SameRuleSlot(FileSystemAccessRule left, FileSystemAccessRule right) =>
            !left.IsInherited && left.IdentityReference.Equals(right.IdentityReference) &&
            left.AccessControlType == right.AccessControlType &&
            left.InheritanceFlags == right.InheritanceFlags && left.PropagationFlags == right.PropagationFlags;

        private static FileSystemAccessRule[] RuleSlot(DirectorySecurity acl, FileSystemAccessRule rule) =>
            acl.GetAccessRules(true, false, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>()
                .Where(r => SameRuleSlot(r, rule)).ToArray();

        private static bool HasExactRule(DirectorySecurity acl, FileSystemAccessRule rule)
        {
            var entries = RuleSlot(acl, rule);
            return entries.Length == 1 && entries[0].FileSystemRights == rule.FileSystemRights;
        }

        private static void RequireAvailableRule(DirectorySecurity acl, FileSystemAccessRule rule)
        {
            if (!acl.AreAccessRulesCanonical || RuleSlot(acl, rule).Length != 0)
                throw new YamiraOperationException("y_error_permission_conflict");
        }

        private static void RequireRemovableRule(DirectorySecurity acl, FileSystemAccessRule rule)
        {
            if (!acl.AreAccessRulesCanonical || (RuleSlot(acl, rule).Length != 0 && !HasExactRule(acl, rule)))
                throw new YamiraOperationException("y_error_permission_conflict");
        }

        private static void RequireWritableDataPolicy(DirectorySecurity acl)
        {
            // An existing explicit denial takes priority over Yamira's allowance.
            // Do not remove or weaken such a rule.
            if (acl.GetAccessRules(true, false, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().Any(r =>
                r.AccessControlType == AccessControlType.Deny &&
                (r.FileSystemRights & (FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles)) != 0))
                throw new YamiraOperationException("y_error_permission_conflict");
        }

        private static void ChangeRule(DirectoryHandle directory, FileSystemAccessRule rule, bool add, Action beforeWrite = null)
        {
            var acl = directory.Read();
            string before = Describe(acl);
            if (add)
            {
                RequireAvailableRule(acl, rule);
                acl.AddAccessRule(rule);
            }
            else
            {
                if (!HasExactRule(acl, rule)) throw new YamiraOperationException("y_error_permission_conflict");
                acl.RemoveAccessRuleSpecific(rule);
            }
            directory.SetIfExpected(before, Describe(acl), beforeWrite);
            var current = directory.Read();
            if (add ? !HasExactRule(current, rule) : RuleSlot(current, rule).Length != 0)
                throw new YamiraOperationException("y_error_permission_unverified");
        }

        private static void RemoveIfPresent(DirectoryHandle directory, FileSystemAccessRule rule)
        {
            var acl = directory.Read();
            RequireRemovableRule(acl, rule);
            if (HasExactRule(acl, rule)) ChangeRule(directory, rule, false);
        }

        private static void ValidateOutsideTree(string root, string data)
        {
            const int MaximumEntries = 200000;
            int count = 0;
            var pending = new Stack<IEnumerator<string>>();
            pending.Push(Directory.EnumerateFileSystemEntries(root).GetEnumerator());
            try
            {
                while (pending.Count != 0)
                {
                    var iterator = pending.Peek();
                    if (!iterator.MoveNext()) { pending.Pop().Dispose(); continue; }
                    string item = iterator.Current;
                    if (++count > MaximumEntries) throw new YamiraOperationException("y_error_permission_conflict");
                    if (string.Equals(item.TrimEnd('\\'), data.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) continue;
                    if (string.Equals(item, Path.Combine(root, ManagedMarkerName), StringComparison.OrdinalIgnoreCase)) continue;
                    var attributes = File.GetAttributes(item);
                    if ((attributes & FileAttributes.ReparsePoint) != 0)
                        throw new YamiraOperationException("y_error_unsafe_path");
                    bool directory = (attributes & FileAttributes.Directory) != 0;
                    // Windows-managed NTFS metadata is not a user data directory.
                    string name = Path.GetFileName(item);
                    if (directory && string.Equals(Path.GetDirectoryName(item)?.TrimEnd('\\'), root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) &&
                        (attributes & (FileAttributes.System | FileAttributes.Hidden)) == (FileAttributes.System | FileAttributes.Hidden) &&
                        (name.Equals("System Volume Information", StringComparison.OrdinalIgnoreCase) || name.Equals("$RECYCLE.BIN", StringComparison.OrdinalIgnoreCase)))
                        continue;
                    FileSystemSecurity acl = directory ? (FileSystemSecurity)Directory.GetAccessControl(item, Dacl) : File.GetAccessControl(item, Dacl);
                    if (acl.AreAccessRulesProtected || acl.GetAccessRules(true, false, typeof(SecurityIdentifier))
                        .OfType<FileSystemAccessRule>().Any(r => r.AccessControlType == AccessControlType.Allow &&
                            (r.FileSystemRights & (FileSystemRights.Write | FileSystemRights.Delete | FileSystemRights.DeleteSubdirectoriesAndFiles)) != 0))
                        throw new YamiraOperationException("y_error_permission_conflict");
                    if (directory) pending.Push(Directory.EnumerateFileSystemEntries(item).GetEnumerator());
                }
            }
            finally { while (pending.Count != 0) pending.Pop().Dispose(); }
        }

        private static void WriteManagedRecord(string path, uint serial, string folder, ulong id, bool rootAdmin, bool dataAdmin)
        {
            var security = new FileSecurity();
            security.SetAccessRuleProtection(true, false);
            security.SetOwner(Administrators);
            security.AddAccessRule(new FileSystemAccessRule(Administrators, FileSystemRights.FullControl, AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(SystemAccount, FileSystemRights.FullControl, AccessControlType.Allow));
            using (var stream = new FileStream(path, FileMode.CreateNew, FileSystemRights.FullControl, FileShare.Read,
                4096, FileOptions.WriteThrough, security))
            {
                try
                {
                    using (var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true))
                    {
                        writer.Write(ManagedMagic); writer.Write(serial); writer.Write(folder);
                        writer.Write(id); writer.Write(rootAdmin); writer.Write(dataAdmin); writer.Flush();
                    }
                    stream.Flush(true);
                }
                catch
                {
                    // No permission was changed yet. Delete only the file we opened.
                    DeleteManagedRecord(stream);
                    throw;
                }
            }
        }

        private static FileStream OpenManagedRecord(string path, uint serial, string folder, bool remove, out ulong id, out bool rootAdmin, out bool dataAdmin)
        {
            var handle = OpenPath(path, 0x80000000u | 0x00020000u | (remove ? 0x00010000u : 0u), 1, false);
            FileStream stream = null;
            try
            {
                stream = new FileStream(handle, FileAccess.Read);
                var security = stream.GetAccessControl();
                var owner = security.GetOwner(typeof(SecurityIdentifier));
                var rules = security.GetAccessRules(true, true, typeof(SecurityIdentifier)).OfType<FileSystemAccessRule>().ToArray();
                if (stream.Length <= 0 || stream.Length > 4096 || !security.AreAccessRulesProtected ||
                    !(Administrators.Equals(owner) || SystemAccount.Equals(owner)) || rules.Length != 2 ||
                    rules.Any(r => r.IsInherited || r.AccessControlType != AccessControlType.Allow ||
                        r.FileSystemRights != FileSystemRights.FullControl || !(r.IdentityReference.Equals(Administrators) || r.IdentityReference.Equals(SystemAccount))) ||
                    !rules.Any(r => r.IdentityReference.Equals(Administrators)) || !rules.Any(r => r.IdentityReference.Equals(SystemAccount)))
                    throw new YamiraOperationException("y_error_protection_record");
                using (var reader = new BinaryReader(stream, new UTF8Encoding(false, true), true))
                {
                    if (reader.ReadString() != ManagedMagic || reader.ReadUInt32() != serial ||
                        !string.Equals(reader.ReadString(), folder, StringComparison.OrdinalIgnoreCase))
                        throw new YamiraOperationException("y_error_protection_record");
                    id = reader.ReadUInt64();
                    rootAdmin = reader.ReadBoolean(); dataAdmin = reader.ReadBoolean();
                    if (id == 0 || stream.Position != stream.Length) throw new YamiraOperationException("y_error_protection_record");
                }
                return stream;
            }
            catch { if (stream != null) stream.Dispose(); else handle.Dispose(); throw; }
        }

        private static void DeleteManagedRecord(FileStream stream)
        {
            byte delete = 1;
            if (!SetFileInformationByHandle(stream.SafeFileHandle, 4, ref delete, 1))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        // Open with no delete sharing and FILE_FLAG_OPEN_REPARSE_POINT. ACL calls
        // operate on this handle, never on a path that might be exchanged.
        private sealed class DirectoryHandle : IDisposable
        {
            private readonly SafeFileHandle handle;
            internal ulong Id { get; }
            internal uint VolumeSerial { get; }
            internal DirectoryHandle(string path, bool write)
            {
                handle = OpenPath(path, 0x00020080u | (write ? 0x00040000u : 0u), 3, true);
                try
                {
                    if (!GetFileInformationByHandle(handle, out FileInfoNative info))
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    Id = ((ulong)info.IndexHigh << 32) | info.IndexLow;
                    VolumeSerial = info.Serial;
                }
                catch { handle.Dispose(); throw; }
            }
            internal DirectorySecurity Read()
            {
                uint error = GetSecurityInfo(handle, 1, 4, out _, out _, out _, out _, out IntPtr descriptor);
                if (error != 0) throw new Win32Exception((int)error);
                try
                {
                    int length = checked((int)GetSecurityDescriptorLength(descriptor));
                    var bytes = new byte[length]; Marshal.Copy(descriptor, bytes, 0, length);
                    var acl = new DirectorySecurity(); acl.SetSecurityDescriptorBinaryForm(bytes, Dacl); return acl;
                }
                finally { LocalFree(descriptor); }
            }
            internal void SetIfExpected(string before, string after, Action beforeWrite = null)
            {
                if (!DaclMatches(Describe(Read()), before)) throw new YamiraOperationException("y_error_permission_conflict");
                if (DaclMatches(before, after)) return;
                var raw = new RawSecurityDescriptor(after);
                if (raw.DiscretionaryAcl == null) throw new YamiraOperationException("y_error_permission_conflict");
                var bytes = new byte[raw.DiscretionaryAcl.BinaryLength]; raw.DiscretionaryAcl.GetBinaryForm(bytes, 0);
                var pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
                try
                {
                    uint flags = 4;
                    bool wasProtected = (new RawSecurityDescriptor(before).ControlFlags & ControlFlags.DiscretionaryAclProtected) != 0;
                    bool isProtected = (raw.ControlFlags & ControlFlags.DiscretionaryAclProtected) != 0;
                    if (wasProtected != isProtected) throw new YamiraOperationException("y_error_permission_conflict");
                    beforeWrite?.Invoke();
                    uint error = SetSecurityInfo(handle, 1, flags, IntPtr.Zero, IntPtr.Zero, pin.AddrOfPinnedObject(), IntPtr.Zero);
                    if (error != 0) throw new Win32Exception((int)error);
                }
                finally { pin.Free(); }
                if (!DaclMatches(Describe(Read()), after)) throw new YamiraOperationException("y_error_permission_unverified");
            }
            public void Dispose() => handle.Dispose();
        }

        private static SafeFileHandle OpenPath(string path, uint access, uint share, bool directory)
        {
            var handle = CreateFile(path, access, share, IntPtr.Zero, 3, 0x02200000, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                var error = new Win32Exception(Marshal.GetLastWin32Error()); handle.Dispose(); throw error;
            }
            try
            {
                if (!GetFileInformationByHandle(handle, out FileInfoNative info))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                var attrs = (FileAttributes)info.Attributes;
                if ((attrs & FileAttributes.ReparsePoint) != 0 || ((attrs & FileAttributes.Directory) != 0) != directory || (!directory && info.Links != 1))
                    throw new YamiraOperationException("y_error_unsafe_path");
                return handle;
            }
            catch { handle.Dispose(); throw; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FileInfoNative
        {
            internal uint Attributes, CreationLow, CreationHigh, AccessLow, AccessHigh, WriteLow, WriteHigh,
                Serial, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
        }
        [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetFileInformationByHandle(SafeFileHandle handle, out FileInfoNative info);
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetFileInformationByHandle(SafeFileHandle handle, int infoClass, ref byte info, uint size);
        [DllImport("advapi32.dll")]
        private static extern uint GetSecurityInfo(SafeFileHandle handle, int type, uint securityInfo, out IntPtr owner, out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor);
        [DllImport("advapi32.dll")]
        private static extern uint SetSecurityInfo(SafeFileHandle handle, int type, uint securityInfo, IntPtr owner, IntPtr group, IntPtr dacl, IntPtr sacl);
        [DllImport("advapi32.dll")]
        private static extern uint GetSecurityDescriptorLength(IntPtr descriptor);
        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr memory);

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
            if (string.IsNullOrWhiteSpace(name) || name == "." || name == ".." || name.Equals(ManagedMarkerName, StringComparison.OrdinalIgnoreCase)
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
    }
}
