using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using frm_hosts_file_recovery.Services;

namespace frm_hosts_file_recovery
{
    internal static class Program
    {
        private const string SingleInstanceMutexName = @"Global\HostsFileRecoveryTool_SingleInstance_v1";
        private static Mutex _singleInstanceMutex;

        [STAThread]
        static int Main(string[] args)
        {
            if (args != null && args.Length > 0 && string.Equals(args[0], "--self-test", StringComparison.OrdinalIgnoreCase))
                return RunUpdateSelfTests();

            if (!IsSupportedWindowsVersion())
            {
                MessageBox.Show(
                    "This application requires Windows 7 SP1 (build 7601) or later.\n" +
                    "Your current version is not supported.",
                    "Unsupported OS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            if (!IsAdmin())
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Application.ExecutablePath,
                        Verb = "runas",
                        UseShellExecute = true
                    });
                }
                catch
                {
                    MessageBox.Show(
                        "This application requires Administrator privileges.\n" +
                        "Please re-run it and click \"Yes\" at the UAC prompt.",
                        "Insufficient Privileges", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return 0;
            }

            UpdateService.CleanupOldExecutable(Application.ExecutablePath);

            bool createdNew;
            _singleInstanceMutex = new Mutex(initiallyOwned: true, name: SingleInstanceMutexName, createdNew: out createdNew);
            if (!createdNew)
            {
                _singleInstanceMutex.Dispose();
                _singleInstanceMutex = null;
                MessageBox.Show(
                    "Hosts File Recovery Tool is already running.",
                    "Already Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
                return 0;
            }
            finally
            {
                ReleaseSingleInstanceMutex();
            }
        }

        public static void ReleaseSingleInstanceMutex()
        {
            var m = _singleInstanceMutex;
            _singleInstanceMutex = null;
            if (m == null) return;
            try { m.ReleaseMutex(); } catch { }
            try { m.Dispose(); } catch { }
        }

        private static bool IsAdmin()
        {
            var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static bool IsSupportedWindowsVersion()
        {
            var ver = Environment.OSVersion.Version;
            return !(ver.Major < 6 || (ver.Major == 6 && ver.Minor == 1 && ver.Build < 7601));
        }

        private static int RunUpdateSelfTests()
        {
            try
            {
                if (UpdateService.ParseVersion("v1.4.3") != new Version(1, 4, 3))
                    throw new Exception("ParseVersion failed");
                if (!UpdateService.IsNewer(new Version(1, 4, 3), new Version(1, 4, 2)))
                    throw new Exception("IsNewer(1.4.3, 1.4.2) failed");
                if (UpdateService.IsNewer(new Version(1, 4, 2), new Version(1, 4, 2)))
                    throw new Exception("IsNewer(1.4.2, 1.4.2) should be false");

                string json = @"{
                    ""tag_name"": ""v1.4.3"",
                    ""draft"": false,
                    ""prerelease"": false,
                    ""assets"": [
                        { ""name"": ""HostsGuard-v1.4.3-win-x64.zip"", ""browser_download_url"": ""https://github.com/ThanhNguyenVN93/Hosts-File-Recovery-Tool/releases/download/v1.4.3/HostsGuard-v1.4.3-win-x64.zip"" },
                        { ""name"": ""SHA256SUMS.txt"", ""browser_download_url"": ""https://github.com/ThanhNguyenVN93/Hosts-File-Recovery-Tool/releases/download/v1.4.3/SHA256SUMS.txt"" }
                    ]
                }";
                var parsed = UpdateService.ParseRelease(json, new Version(1, 4, 2));
                if (parsed == null || parsed.ZipName != "HostsGuard-v1.4.3-win-x64.zip")
                    throw new Exception("ParseRelease failed");

                string shaSample = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa  other.zip\n" +
                                   "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef *HostsGuard-v1.4.3-win-x64.zip\n";
                if (UpdateService.ParseSha256(shaSample, "HostsGuard-v1.4.3-win-x64.zip") != "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef")
                    throw new Exception("ParseSha256 failed");

                string tmpDir = Path.Combine(Path.GetTempPath(), "HG_SelfTest_" + Guid.NewGuid().ToString("N").Substring(0, 6));
                Directory.CreateDirectory(tmpDir);
                try
                {
                    string zipPath = Path.Combine(tmpDir, "ok.zip");
                    using (var fs = File.Create(zipPath))
                    using (var za = new ZipArchive(fs, ZipArchiveMode.Create))
                    {
                        var entry = za.CreateEntry(UpdateService.TargetExeName);
                        using (var es = entry.Open())
                        {
                            byte[] payload = Encoding.UTF8.GetBytes("TEST_EXE_PAYLOAD");
                            es.Write(payload, 0, payload.Length);
                        }
                    }

                    string expectedHash;
                    using (var sha = SHA256.Create())
                    using (var fs = File.OpenRead(zipPath))
                        expectedHash = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();

                    if (!UpdateService.VerifySha256(zipPath, expectedHash))
                        throw new Exception("VerifySha256 failed");

                    string extracted = UpdateService.ExtractExeFromZip(zipPath, UpdateService.TargetExeName, Path.Combine(tmpDir, "stage"));
                    if (!File.Exists(extracted))
                        throw new Exception("ExtractExeFromZip failed");

                    string evilZip = Path.Combine(tmpDir, "evil.zip");
                    using (var fs = File.Create(evilZip))
                    using (var za = new ZipArchive(fs, ZipArchiveMode.Create))
                        za.CreateEntry("../evil.exe");

                    bool blocked = false;
                    try { UpdateService.ExtractExeFromZip(evilZip, UpdateService.TargetExeName, Path.Combine(tmpDir, "stage2")); }
                    catch (InvalidDataException) { blocked = true; }
                    if (!blocked) throw new Exception("Zip-Slip was not blocked");
                }
                finally
                {
                    try { Directory.Delete(tmpDir, recursive: true); } catch { }
                }

                Console.WriteLine("SELF_TEST_PASS");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("SELF_TEST_FAIL: " + ex.Message);
                return 1;
            }
        }
    }
}
