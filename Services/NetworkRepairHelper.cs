using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace frm_hosts_file_recovery.Services
{
    internal sealed class AppSettingsData
    {
        public bool RememberUi { get; set; } = true;
        public bool DarkMode { get; set; } = false;
        public string Language { get; set; } = "en";
        public int WindowWidth { get; set; } = 1080;
        public int WindowHeight { get; set; } = 650;
    }

    internal static class NetworkRepairHelper
    {
        private static readonly string AppDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HostsFileRecoveryTool");

        private static readonly string LogFilePath = Path.Combine(AppDataDir, "activity.log");
        private static readonly string SettingsFilePath = Path.Combine(AppDataDir, "settings.ini");

        public static void ResetProxy()
        {
            const string internetSettings = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
            using (var key = Registry.CurrentUser.OpenSubKey(internetSettings, writable: true))
            {
                if (key != null)
                {
                    key.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                    key.DeleteValue("ProxyServer", throwOnMissingValue: false);
                    key.DeleteValue("AutoConfigURL", throwOnMissingValue: false);
                }
            }

            RunNetsh("winhttp reset proxy");
        }

        public static string ResetWinsock()
        {
            return RunNetsh("winsock reset");
        }

        public static string ResetTcpIp()
        {
            return RunNetsh("int ip reset");
        }

        private static string RunNetsh(string args)
        {
            using (var p = new Process())
            {
                p.StartInfo = new ProcessStartInfo("netsh", args)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                p.Start();
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit(10000);
                return string.IsNullOrWhiteSpace(output) ? $"netsh {args} (exit {p.ExitCode})" : output.Trim();
            }
        }

        public static void LogActivity(string message)
        {
            try
            {
                if (!Directory.Exists(AppDataDir))
                    Directory.CreateDirectory(AppDataDir);

                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line, new UTF8Encoding(false));
            }
            catch { }
        }

        public static string ReadActivityLog()
        {
            try
            {
                if (!File.Exists(LogFilePath))
                    return "No activity recorded yet.";

                string[] lines = File.ReadAllLines(LogFilePath, Encoding.UTF8);
                int start = Math.Max(0, lines.Length - 150);
                var sb = new StringBuilder();
                for (int i = lines.Length - 1; i >= start; i--)
                    sb.AppendLine(lines[i]);
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "Unable to read log: " + ex.Message;
            }
        }

        public static AppSettingsData LoadSettings()
        {
            var data = new AppSettingsData();
            try
            {
                if (!File.Exists(SettingsFilePath)) return data;
                foreach (string raw in File.ReadAllLines(SettingsFilePath, Encoding.UTF8))
                {
                    int eq = raw.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = raw.Substring(0, eq).Trim();
                    string v = raw.Substring(eq + 1).Trim();
                    if (k == "RememberUi" && bool.TryParse(v, out bool r)) data.RememberUi = r;
                    else if (k == "DarkMode" && bool.TryParse(v, out bool d)) data.DarkMode = d;
                    else if (k == "Language" && (v == "en" || v == "vi")) data.Language = v;
                    else if (k == "WindowWidth" && int.TryParse(v, out int w) && w >= 900 && w <= 3840) data.WindowWidth = w;
                    else if (k == "WindowHeight" && int.TryParse(v, out int h) && h >= 580 && h <= 2160) data.WindowHeight = h;
                }
            }
            catch { }
            return data;
        }

        public static void SaveSettings(AppSettingsData data)
        {
            try
            {
                if (!Directory.Exists(AppDataDir))
                    Directory.CreateDirectory(AppDataDir);

                var lines = new List<string>
                {
                    "RememberUi=" + data.RememberUi,
                    "DarkMode=" + data.DarkMode,
                    "Language=" + (data.Language ?? "en"),
                    "WindowWidth=" + data.WindowWidth,
                    "WindowHeight=" + data.WindowHeight
                };
                File.WriteAllLines(SettingsFilePath, lines, new UTF8Encoding(false));
            }
            catch { }
        }

        public static void RemoveAllAppData()
        {
            try
            {
                if (Directory.Exists(AppDataDir) &&
                    (File.GetAttributes(AppDataDir) & FileAttributes.ReparsePoint) == 0)
                {
                    Directory.Delete(AppDataDir, recursive: true);
                }
            }
            catch { }
        }
    }
}
