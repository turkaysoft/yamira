using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace Yamira
{
    internal sealed class YamiraOperationException : IOException
    {
        internal string LanguageKey { get; }
        internal object[] FormatArguments { get; }

        internal YamiraOperationException(string key, Exception inner = null, params object[] args) : base(key, inner)
        {
            LanguageKey = key;
            FormatArguments = args ?? new object[0];
        }

        internal static string Localize(Exception error, TSModules.TSGetLangs language)
        {
            if (error is YamiraOperationException operation)
            {
                string message = language.TSReadLangs("Yamira", operation.LanguageKey);
                if (!string.IsNullOrWhiteSpace(message) && message != "N/A Langs")
                    return string.Format(CultureInfo.CurrentCulture, message, operation.FormatArguments);
            }
            if (error is UnauthorizedAccessException || error is SecurityException)
                return language.TSReadLangs("Yamira", "y_error_permission_denied");
            if (error is DirectoryNotFoundException)
                return language.TSReadLangs("Yamira", "y_root_directory_not_null");

            string code = error is Win32Exception native
                ? native.NativeErrorCode.ToString(CultureInfo.InvariantCulture)
                : "0x" + unchecked((uint)error.HResult).ToString("X8", CultureInfo.InvariantCulture);
            return string.Format(CultureInfo.CurrentCulture, language.TSReadLangs("Yamira", "y_error_code"), code);
        }
    }

    internal sealed class YamiraVolumeTarget
    {
        private const uint GetVolumeDiskExtents = 0x00560000;
        private const uint QueryStorageProperty = 0x002D1400;
        private const uint QueryStorageDeviceNumber = 0x002D1080;
        private const int BusTypeUsb = 7;
        private const uint FileReadOnlyVolume = 0x00080000;

        internal string RootPath { get; private set; }
        internal string VolumePath { get; private set; }
        internal uint Serial { get; private set; }
        internal string Label { get; private set; }
        internal string FileSystem { get; private set; }
        internal bool IsReadOnly { get; private set; }
        internal long TotalSize { get; private set; }
        internal long AvailableFreeSpace { get; private set; }

        private byte[] extent;

        internal static List<YamiraVolumeTarget> List()
        {
            var targets = new List<YamiraVolumeTarget>();
            IOException firstFailure = null;
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType != DriveType.Fixed && drive.DriveType != DriveType.Removable)
                    continue;

                try
                {
                    if (!drive.IsReady)
                        continue;
                    YamiraVolumeTarget target = Read(drive.Name, null);
                    if (target != null)
                        targets.Add(target);
                }
                catch (IOException ex)
                {
                    if (firstFailure == null)
                        firstFailure = ex;
                }
            }
            if (targets.Count == 0 && firstFailure != null)
                throw new YamiraOperationException("y_error_usb_verify", firstFailure);
            targets.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.RootPath, right.RootPath));
            return targets;
        }

        internal bool SameIdentity(YamiraVolumeTarget other) => other != null &&
            PathEquals(VolumePath, other.VolumePath) && Serial == other.Serial && EqualBytes(extent, other.extent);

        internal void WithExclusiveOperation(Action action)
        {
            // A named mutex serializes changes to the same volume across all
            // Yamira instances, even in different Windows logon sessions.
            string name = @"Global\Turkaysoft.Yamira." + VolumePath.TrimEnd('\\').ToUpperInvariant()
                .Replace(@"\", "").Replace("?", "");
            var security = new MutexSecurity();
            foreach (var sid in new[] { new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null),
                                        new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null) })
                security.AddAccessRule(new MutexAccessRule(sid, MutexRights.FullControl, AccessControlType.Allow));
            using (var mutex = new Mutex(false, name, out _, security))
            {
                bool acquired = false;
                try
                {
                    try { acquired = mutex.WaitOne(0); }
                    catch (AbandonedMutexException) { acquired = true; }
                    if (!acquired) throw new YamiraOperationException("y_usb_operations_busy");
                    action();
                }
                finally { if (acquired) mutex.ReleaseMutex(); }
            }
        }

        internal static void RequireCurrent(YamiraVolumeTarget selected, bool requireNtfs = false)
        {
            Revalidate(selected, requireNtfs, allowNewSerial: false);
        }

        // Formatting may replace the filesystem serial, but must not switch USB volumes.
        internal static YamiraVolumeTarget RefreshAfterFormat(YamiraVolumeTarget selected)
        {
            return Revalidate(selected, requireNtfs: true, allowNewSerial: true);
        }

        private static YamiraVolumeTarget Revalidate(YamiraVolumeTarget selected, bool requireNtfs, bool allowNewSerial)
        {
            if (selected == null)
                throw new ArgumentNullException("selected");

            YamiraVolumeTarget current = Read(selected.RootPath, selected.VolumePath);
            if (current == null || (!allowNewSerial && current.Serial != selected.Serial) ||
                !EqualBytes(current.extent, selected.extent) || (!allowNewSerial && (current.IsReadOnly != selected.IsReadOnly ||
                    !string.Equals(current.FileSystem, selected.FileSystem, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(current.Label, selected.Label, StringComparison.Ordinal))))
                throw Changed();
            if (requireNtfs && !string.Equals(current.FileSystem, "NTFS", StringComparison.OrdinalIgnoreCase))
                throw new YamiraOperationException("y_not_ntfs_file_system");
            return current;
        }

        private static YamiraVolumeTarget Read(string root, string expectedVolumePath)
        {
            string volumePath = GetVolumePath(root);
            if (expectedVolumePath != null && !PathEquals(volumePath, expectedVolumePath))
                throw Changed();

            // Never offer the active Windows volume, including Windows booted from USB.
            if (PathEquals(volumePath, GetVolumePath(Path.GetPathRoot(Environment.SystemDirectory))))
                return null;

            using (SafeFileHandle volume = OpenDevice(volumePath.TrimEnd('\\')))
            {
                byte[] firstExtent = ReadSingleExtent(volume);
                uint diskNumber = BitConverter.ToUInt32(firstExtent, 8);
                string diskPath = @"\\.\PhysicalDrive" + diskNumber.ToString(CultureInfo.InvariantCulture);
                using (SafeFileHandle disk = OpenDevice(diskPath))
                {
                    var deviceNumber = new byte[12];
                    if (Query(disk, QueryStorageDeviceNumber, null, deviceNumber) < deviceNumber.Length ||
                        BitConverter.ToUInt32(deviceNumber, 0) != 7 || // FILE_DEVICE_DISK
                        BitConverter.ToUInt32(deviceNumber, 4) != diskNumber)
                        throw Changed();

                    // STORAGE_PROPERTY_QUERY: StorageDeviceProperty and PropertyStandardQuery are both zero.
                    var query = new byte[12];
                    var header = new byte[8];
                    if (Query(disk, QueryStorageProperty, query, header) < header.Length)
                        throw Changed();
                    uint descriptorSize = BitConverter.ToUInt32(header, 4);
                    if (descriptorSize < 36 || descriptorSize > 65536)
                        throw new YamiraOperationException("y_error_usb_verify");
                    var descriptor = new byte[descriptorSize];
                    if (Query(disk, QueryStorageProperty, query, descriptor) < 36)
                        throw Changed();
                    if (BitConverter.ToInt32(descriptor, 28) != BusTypeUsb)
                        return null;

                    var label = new StringBuilder(261);
                    var fileSystem = new StringBuilder(261);
                    if (!GetVolumeInformation(volumePath, label, label.Capacity, out uint serial, out _,
                        out uint flags, fileSystem, fileSystem.Capacity))
                        throw LastError();

                    if (!GetDiskFreeSpaceEx(volumePath, out long available, out long total, out _))
                        throw LastError();

                    // Re-check the original open device as well as the drive-letter mapping; the
                    // selected volume can be removed or relabeled while Windows answers the queries.
                    if (!EqualBytes(firstExtent, ReadSingleExtent(volume)) ||
                        !PathEquals(volumePath, GetVolumePath(root)))
                        throw Changed();

                    return new YamiraVolumeTarget
                    {
                        RootPath = root,
                        VolumePath = volumePath,
                        Serial = serial,
                        Label = label.ToString(),
                        FileSystem = fileSystem.ToString(),
                        IsReadOnly = (flags & FileReadOnlyVolume) != 0,
                        TotalSize = total,
                        AvailableFreeSpace = available,
                        extent = firstExtent
                    };
                }
            }
        }

        private static byte[] ReadSingleExtent(SafeFileHandle volume)
        {
            // VOLUME_DISK_EXTENTS: first DISK_EXTENT begins at byte 8 owing to LARGE_INTEGER
            // alignment. Only volumes backed by one physical extent are accepted.
            var buffer = new byte[32];
            if (Query(volume, GetVolumeDiskExtents, null, buffer) < buffer.Length ||
                BitConverter.ToUInt32(buffer, 0) != 1)
                throw new YamiraOperationException("y_error_usb_verify");
            // Drivers need not initialize structure padding.
            Array.Clear(buffer, 4, 4);
            Array.Clear(buffer, 12, 4);
            return buffer;
        }

        private static string GetVolumePath(string root)
        {
            var volumeName = new StringBuilder(261);
            if (string.IsNullOrEmpty(root) || !GetVolumeNameForVolumeMountPoint(root, volumeName, volumeName.Capacity))
                throw LastError();
            return volumeName.ToString();
        }

        private static SafeFileHandle OpenDevice(string path)
        {
            // Zero desired access: metadata-only requests; never request volume or disk write access.
            SafeFileHandle handle = CreateFile(path, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                IOException error = LastError();
                handle.Dispose();
                throw error;
            }
            return handle;
        }

        private static int Query(SafeFileHandle handle, uint code, byte[] input, byte[] output)
        {
            if (!DeviceIoControl(handle, code, input, input == null ? 0 : input.Length,
                output, output.Length, out int written, IntPtr.Zero))
                throw LastError();
            return written;
        }

        private static bool EqualBytes(byte[] left, byte[] right)
        {
            if (left.Length != right.Length) return false;
            for (int i = 0; i < left.Length; i++)
                if (left[i] != right[i]) return false;
            return true;
        }

        private static bool PathEquals(string left, string right)
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

        private static IOException Changed()
        {
            return new YamiraOperationException("y_usb_target_changed");
        }

        private static IOException LastError()
        {
            var error = new Win32Exception(Marshal.GetLastWin32Error());
            return new YamiraOperationException("y_error_code", error, error.NativeErrorCode);
        }

        [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security,
            uint creationDisposition, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeviceIoControl(SafeFileHandle device, uint controlCode,
            [In] byte[] inBuffer, int inLength, [Out] byte[] outBuffer, int outLength,
            out int bytesReturned, IntPtr overlapped);

        [DllImport("kernel32.dll", EntryPoint = "GetVolumeNameForVolumeMountPointW", CharSet = CharSet.Unicode,
            SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumeNameForVolumeMountPoint(string root, StringBuilder volumeName, int volumeNameSize);

        [DllImport("kernel32.dll", EntryPoint = "GetVolumeInformationW", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumeInformation(string root, StringBuilder volumeName, int volumeNameSize,
            out uint serial, out uint componentLength, out uint flags, StringBuilder fileSystem, int fileSystemSize);

        [DllImport("kernel32.dll", EntryPoint = "GetDiskFreeSpaceExW", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetDiskFreeSpaceEx(string root, out long available, out long total, out long totalFree);
    }
}

