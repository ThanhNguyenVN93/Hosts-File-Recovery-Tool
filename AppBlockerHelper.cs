using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace frm_hosts_file_recovery
{
    internal static class AppBlockerHelper
    {
        private const string IfeoRoot = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options";
        private const string MarkerValueName = "HostsGuardBlocked";
        private static readonly string SystrayStub = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.System), "systray.exe");

        private static readonly string BlockedFoldersFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HostsFileRecoveryTool", "blocked_folders.txt");

        private static readonly HashSet<string> ProtectedSystemExes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "explorer.exe", "svchost.exe", "winlogon.exe", "csrss.exe", "smss.exe",
            "services.exe", "lsass.exe", "dwm.exe", "taskmgr.exe", "regedit.exe",
            "cmd.exe", "powershell.exe", "pwsh.exe", "conhost.exe", "rundll32.exe",
            "msiexec.exe", "systray.exe", "wininit.exe", "spoolsv.exe", "sihost.exe",
            "ctfmon.exe", "RuntimeBroker.exe", "SearchHost.exe", "StartMenuExperienceHost.exe",
            "Hosts File Recovery Tool.exe"
        };

        public static string NormalizeExeName(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            string name = Path.GetFileName(input.Trim().Trim('"'));
            if (string.IsNullOrWhiteSpace(name)) return null;
            if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                name += ".exe";
            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
            return name;
        }

        public static bool IsProtectedSystemExe(string exeName)
        {
            return string.IsNullOrEmpty(exeName) || ProtectedSystemExes.Contains(exeName);
        }

        public static List<string> GetBlockedExesIfeo()
        {
            var list = new List<string>();
            try
            {
                using (var root = Registry.LocalMachine.OpenSubKey(IfeoRoot, writable: false))
                {
                    if (root == null) return list;
                    foreach (string subName in root.GetSubKeyNames())
                    {
                        try
                        {
                            using (var sub = root.OpenSubKey(subName, writable: false))
                            {
                                if (sub != null && sub.GetValue(MarkerValueName) is int val && val == 1)
                                    list.Add(subName);
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }

            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        public static void BlockExeIfeo(string exeName)
        {
            string normalized = NormalizeExeName(exeName);
            if (normalized == null)
                throw new ArgumentException("Invalid executable name.");
            if (IsProtectedSystemExe(normalized))
                throw new InvalidOperationException($"Cannot block protected system process \"{normalized}\".");

            using (var key = Registry.LocalMachine.CreateSubKey(IfeoRoot + @"\" + normalized))
            {
                key?.SetValue("Debugger", SystrayStub, RegistryValueKind.String);
                key?.SetValue(MarkerValueName, 1, RegistryValueKind.DWord);
            }
        }

        public static void UnblockExeIfeo(string exeName)
        {
            string normalized = NormalizeExeName(exeName);
            if (normalized == null) return;

            string subPath = IfeoRoot + @"\" + normalized;
            using (var key = Registry.LocalMachine.OpenSubKey(subPath, writable: true))
            {
                if (key == null) return;
                key.DeleteValue("Debugger", throwOnMissingValue: false);
                key.DeleteValue(MarkerValueName, throwOnMissingValue: false);
            }

            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(subPath, writable: false))
                {
                    if (key != null && key.ValueCount == 0 && key.SubKeyCount == 0)
                    {
                        using (var root = Registry.LocalMachine.OpenSubKey(IfeoRoot, writable: true))
                            root?.DeleteSubKey(normalized, throwOnMissingSubKey: false);
                    }
                }
            }
            catch { }
        }

        public static List<string> LoadBlockedFolders()
        {
            try
            {
                if (!File.Exists(BlockedFoldersFile))
                    return new List<string>();

                return File.ReadAllLines(BlockedFoldersFile, Encoding.UTF8)
                    .Select(l => l.Trim())
                    .Where(l => l.Length > 0 && Directory.Exists(l))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public static void SaveBlockedFolders(IEnumerable<string> folders)
        {
            string dir = Path.GetDirectoryName(BlockedFoldersFile);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var clean = folders
                .Select(f => f.Trim().TrimEnd('\\'))
                .Where(f => f.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            File.WriteAllLines(BlockedFoldersFile, clean, new UTF8Encoding(false));
        }

        /// <summary>
        /// Terminates any running non-system processes whose executable resides inside a blocked folder.
        /// Returns the number of terminated processes.
        /// </summary>
        public static int KillProcessesInBlockedFolders(IEnumerable<string> blockedFolders)
        {
            var folders = blockedFolders?
                .Select(f => f.Trim().TrimEnd('\\') + "\\")
                .Where(f => f.Length > 3)
                .ToArray();

            if (folders == null || folders.Length == 0) return 0;

            int killed = 0;
            int currentPid = Process.GetCurrentProcess().Id;

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    if (proc.Id == currentPid || proc.Id <= 4) continue;

                    string exePath = proc.MainModule?.FileName;
                    if (string.IsNullOrEmpty(exePath)) continue;

                    string exeName = Path.GetFileName(exePath);
                    if (IsProtectedSystemExe(exeName)) continue;

                    if (folders.Any(f => exePath.StartsWith(f, StringComparison.OrdinalIgnoreCase)))
                    {
                        proc.Kill();
                        killed++;
                    }
                }
                catch
                {
                    // Protected/elevated/exited processes may throw AccessDenied or InvalidOperationException.
                }
                finally
                {
                    proc.Dispose();
                }
            }

            return killed;
        }
    }
}
