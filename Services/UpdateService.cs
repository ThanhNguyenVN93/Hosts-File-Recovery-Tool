using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace frm_hosts_file_recovery.Services
{
    internal sealed class ReleaseAssetInfo
    {
        public Version Version { get; set; }
        public string TagName { get; set; }
        public string ZipName { get; set; }
        public string ZipUrl { get; set; }
        public string Sha256Url { get; set; }
    }

    internal static class UpdateService
    {
        public const string RepoOwner = "ThanhNguyenVN93";
        public const string RepoName = "Hosts-File-Recovery-Tool";
        public const string TargetExeName = "Hosts File Recovery Tool.exe";
        public const string AllowedAssetPrefix = "https://github.com/" + RepoOwner + "/" + RepoName + "/releases/download/";
        private const string LatestReleaseApiUrl = "https://api.github.com/repos/" + RepoOwner + "/" + RepoName + "/releases/latest";
        private const string LatestReleaseWebUrl = "https://github.com/" + RepoOwner + "/" + RepoName + "/releases/latest";

        private const int MaxRedirects = 5;
        private const int MaxZipEntries = 50;
        private const long MaxZipUncompressedBytes = 50L * 1024 * 1024; // 50 MB
        private const long MaxMetadataBytes = 1L * 1024 * 1024; // 1 MB

        private static readonly string ProgramDataAppDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HostsFileRecoveryTool");

        [DataContract]
        private sealed class GitHubReleaseDto
        {
            [DataMember(Name = "tag_name")] public string TagName { get; set; }
            [DataMember(Name = "draft")] public bool Draft { get; set; }
            [DataMember(Name = "prerelease")] public bool Prerelease { get; set; }
            [DataMember(Name = "assets")] public List<GitHubAssetDto> Assets { get; set; }
        }

        [DataContract]
        private sealed class GitHubAssetDto
        {
            [DataMember(Name = "name")] public string Name { get; set; }
            [DataMember(Name = "browser_download_url")] public string DownloadUrl { get; set; }
        }

        public static Version ParseVersion(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            string s = raw.Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(1);
            int dash = s.IndexOf('-');
            if (dash >= 0) s = s.Substring(0, dash);
            return Version.TryParse(s, out Version v) ? v : null;
        }

        public static bool IsNewer(Version latest, Version current)
        {
            if (latest == null || current == null) return false;
            var normLatest = new Version(latest.Major, Math.Max(0, latest.Minor), Math.Max(0, latest.Build));
            var normCurrent = new Version(current.Major, Math.Max(0, current.Minor), Math.Max(0, current.Build));
            return normLatest > normCurrent;
        }

        public static ReleaseAssetInfo ParseRelease(string json, Version currentVersion)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;

            GitHubReleaseDto dto;
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var serializer = new DataContractJsonSerializer(typeof(GitHubReleaseDto));
                dto = serializer.ReadObject(ms) as GitHubReleaseDto;
            }

            if (dto == null || dto.Draft || dto.Prerelease || dto.Assets == null)
                return null;

            Version latestVer = ParseVersion(dto.TagName);
            if (!IsNewer(latestVer, currentVersion))
                return null;

            string expectedZip = $"HostsGuard-v{latestVer.Major}.{latestVer.Minor}.{latestVer.Build}-win-x64.zip";
            string zipUrl = null;
            string shaUrl = null;

            foreach (var asset in dto.Assets)
            {
                if (asset == null || string.IsNullOrEmpty(asset.Name) || string.IsNullOrEmpty(asset.DownloadUrl))
                    continue;

                if (string.Equals(asset.Name, expectedZip, StringComparison.OrdinalIgnoreCase))
                    zipUrl = asset.DownloadUrl;
                else if (string.Equals(asset.Name, "SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))
                    shaUrl = asset.DownloadUrl;
            }

            if (string.IsNullOrEmpty(zipUrl) || string.IsNullOrEmpty(shaUrl))
                return null;

            if (!zipUrl.StartsWith(AllowedAssetPrefix, StringComparison.OrdinalIgnoreCase) ||
                !shaUrl.StartsWith(AllowedAssetPrefix, StringComparison.OrdinalIgnoreCase))
                return null;

            return new ReleaseAssetInfo
            {
                Version = latestVer,
                TagName = dto.TagName,
                ZipName = expectedZip,
                ZipUrl = zipUrl,
                Sha256Url = shaUrl
            };
        }

        public static string ParseSha256(string shaSumsContent, string targetFileName)
        {
            if (string.IsNullOrWhiteSpace(shaSumsContent) || string.IsNullOrWhiteSpace(targetFileName))
                return null;

            using (var reader = new StringReader(shaSumsContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0) continue;

                    string[] parts = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 2) continue;

                    string hash = parts[0].Trim();
                    string file = Path.GetFileName(parts[parts.Length - 1].Trim().TrimStart('*'));
                    if (string.Equals(file, targetFileName, StringComparison.OrdinalIgnoreCase) &&
                        hash.Length == 64 && IsHex(hash))
                    {
                        return hash.ToLowerInvariant();
                    }
                }
            }

            return null;
        }

        private static bool IsHex(string s)
        {
            foreach (char c in s)
            {
                bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!ok) return false;
            }
            return true;
        }

        public static bool VerifySha256(string filePath, string expectedHex)
        {
            if (!File.Exists(filePath) || string.IsNullOrWhiteSpace(expectedHex))
                return false;

            using (var sha = SHA256.Create())
            using (var fs = File.OpenRead(filePath))
            {
                byte[] hash = sha.ComputeHash(fs);
                var sb = new StringBuilder(64);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return string.Equals(sb.ToString(), expectedHex.Trim(), StringComparison.OrdinalIgnoreCase);
            }
        }

        public static string ExtractExeFromZip(string zipPath, string targetExeName, string stagingDir)
        {
            if (!Directory.Exists(stagingDir))
                Directory.CreateDirectory(stagingDir);

            string fullStagingRoot = Path.GetFullPath(stagingDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string extractedPath = null;

            using (var archive = ZipFile.OpenRead(zipPath))
            {
                if (archive.Entries.Count > MaxZipEntries)
                    throw new InvalidDataException("Update archive exceeds maximum allowed entry count.");

                long declaredTotal = 0;
                long actualTotal = 0;
                byte[] buffer = new byte[81920];

                foreach (var entry in archive.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name))
                        continue;

                    if (entry.FullName.Contains("..") || Path.IsPathRooted(entry.FullName))
                        throw new InvalidDataException("Blocked unsafe path traversal entry in update archive: " + entry.FullName);

                    if (entry.Length < 0)
                        throw new InvalidDataException("Invalid negative entry length in update archive.");

                    checked { declaredTotal += entry.Length; }
                    if (declaredTotal > MaxZipUncompressedBytes)
                        throw new InvalidDataException("Update archive exceeds maximum uncompressed size limit.");

                    if (string.Equals(entry.Name, targetExeName, StringComparison.OrdinalIgnoreCase))
                    {
                        string destPath = Path.GetFullPath(Path.Combine(stagingDir, entry.Name));
                        if (!destPath.StartsWith(fullStagingRoot, StringComparison.OrdinalIgnoreCase))
                            throw new InvalidDataException("Blocked Zip-Slip destination path.");

                        using (var inStream = entry.Open())
                        using (var outStream = File.Create(destPath))
                        {
                            int read;
                            while ((read = inStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                checked { actualTotal += read; }
                                if (actualTotal > MaxZipUncompressedBytes)
                                    throw new InvalidDataException("Update archive decompressed size exceeds safety limit.");
                                outStream.Write(buffer, 0, read);
                            }
                        }

                        extractedPath = destPath;
                    }
                }
            }

            if (string.IsNullOrEmpty(extractedPath) || !File.Exists(extractedPath))
                throw new FileNotFoundException("Target executable was not found in update archive.", targetExeName);

            return extractedPath;
        }

        private static DirectorySecurity BuildAdminSystemSecurity()
        {
            var security = new DirectorySecurity();
            security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
            var inherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
            var admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
            var system = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
            security.SetOwner(admins);
            security.AddAccessRule(new FileSystemAccessRule(admins, FileSystemRights.FullControl, inherit, PropagationFlags.None, AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(system, FileSystemRights.FullControl, inherit, PropagationFlags.None, AccessControlType.Allow));
            return security;
        }

        private static void EnsureSecuredProgramDataDir()
        {
            var security = BuildAdminSystemSecurity();
            if (Directory.Exists(ProgramDataAppDir))
            {
                if ((File.GetAttributes(ProgramDataAppDir) & FileAttributes.ReparsePoint) != 0)
                    throw new UnauthorizedAccessException("Blocked unsafe reparse point at " + ProgramDataAppDir);

                var di = new DirectoryInfo(ProgramDataAppDir);
                di.SetAccessControl(security);
            }
            else
            {
                Directory.CreateDirectory(ProgramDataAppDir, security);
            }
        }

        private static string CreateSecuredStagingDir()
        {
            EnsureSecuredProgramDataDir();
            string stagingDir = Path.Combine(ProgramDataAppDir, "UpdateStaging_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(stagingDir, BuildAdminSystemSecurity());
            return stagingDir;
        }

        public static async Task<ReleaseAssetInfo> CheckForUpdateAsync(Version currentVersion)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            try
            {
                string json = await GetStringSafeAsync(LatestReleaseApiUrl, allowGitHubApi: true).ConfigureAwait(false);
                return ParseRelease(json, currentVersion);
            }
            catch (HttpRequestException)
            {
                // Fallback when api.github.com hits the unauthenticated 60 req/hr IP rate limit (403/429).
                return await CheckViaWebRedirectAsync(currentVersion).ConfigureAwait(false);
            }
        }

        private static async Task<ReleaseAssetInfo> CheckViaWebRedirectAsync(Version currentVersion)
        {
            using (var handler = new HttpClientHandler { AllowAutoRedirect = false })
            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromSeconds(15);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("HostsGuard-Updater/1.4");

                using (var resp = await client.GetAsync(LatestReleaseWebUrl, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                {
                    int code = (int)resp.StatusCode;
                    if (code < 300 || code >= 400 || resp.Headers.Location == null)
                        return null;

                    Uri loc = resp.Headers.Location.IsAbsoluteUri
                        ? resp.Headers.Location
                        : new Uri(new Uri(LatestReleaseWebUrl), resp.Headers.Location);

                    if (!string.Equals(loc.Scheme, "https", StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(loc.Host, "github.com", StringComparison.OrdinalIgnoreCase))
                        return null;

                    const string tagPrefix = "/" + RepoOwner + "/" + RepoName + "/releases/tag/";
                    if (!loc.AbsolutePath.StartsWith(tagPrefix, StringComparison.OrdinalIgnoreCase))
                        return null;

                    string tag = loc.AbsolutePath.Substring(tagPrefix.Length).Trim('/');
                    Version latestVer = ParseVersion(tag);
                    if (!IsNewer(latestVer, currentVersion))
                        return null;

                    string zipName = $"HostsGuard-v{latestVer.Major}.{latestVer.Minor}.{latestVer.Build}-win-x64.zip";
                    string baseDownload = AllowedAssetPrefix + tag + "/";
                    return new ReleaseAssetInfo
                    {
                        Version = latestVer,
                        TagName = tag,
                        ZipName = zipName,
                        ZipUrl = baseDownload + zipName,
                        Sha256Url = baseDownload + "SHA256SUMS.txt"
                    };
                }
            }
        }

        public static async Task<string> DownloadAndStageUpdateAsync(ReleaseAssetInfo release)
        {
            if (release == null) throw new ArgumentNullException(nameof(release));
            if (string.IsNullOrEmpty(release.ZipUrl) || !release.ZipUrl.StartsWith(AllowedAssetPrefix, StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrEmpty(release.Sha256Url) || !release.Sha256Url.StartsWith(AllowedAssetPrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Blocked untrusted release asset URL prefix.");
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string stagingDir = CreateSecuredStagingDir();
            try
            {
                string shaText = await GetStringSafeAsync(release.Sha256Url, allowGitHubApi: false).ConfigureAwait(false);
                string expectedHash = ParseSha256(shaText, release.ZipName);
                if (string.IsNullOrEmpty(expectedHash))
                    throw new InvalidDataException("SHA256SUMS.txt does not contain a valid checksum for " + release.ZipName);

                string zipPath = Path.Combine(stagingDir, release.ZipName);
                await DownloadFileSafeAsync(release.ZipUrl, zipPath, MaxZipUncompressedBytes).ConfigureAwait(false);

                if (!VerifySha256(zipPath, expectedHash))
                    throw new InvalidDataException("SHA-256 verification failed for downloaded update package.");

                return ExtractExeFromZip(zipPath, TargetExeName, stagingDir);
            }
            catch
            {
                try { if (Directory.Exists(stagingDir)) Directory.Delete(stagingDir, recursive: true); } catch { }
                throw;
            }
        }

        public static void ApplyStagedUpdateAndRestart(string stagedExePath, string currentExePath, Action releaseMutexAction)
        {
            if (string.IsNullOrEmpty(stagedExePath) || !File.Exists(stagedExePath))
                throw new FileNotFoundException("Staged update executable not found.", stagedExePath);

            string stagingDir = Path.GetDirectoryName(stagedExePath);
            string oldPath = currentExePath + ".old";
            if (File.Exists(oldPath))
            {
                try { File.Delete(oldPath); } catch { }
            }

            File.Move(currentExePath, oldPath);
            try
            {
                File.Copy(stagedExePath, currentExePath, overwrite: true);
            }
            catch
            {
                try { if (!File.Exists(currentExePath) && File.Exists(oldPath)) File.Move(oldPath, currentExePath); } catch { }
                throw;
            }

            try { if (!string.IsNullOrEmpty(stagingDir) && Directory.Exists(stagingDir)) Directory.Delete(stagingDir, recursive: true); } catch { }

            releaseMutexAction?.Invoke();

            Process.Start(new ProcessStartInfo
            {
                FileName = currentExePath,
                UseShellExecute = false
            });
        }

        public static void CleanupOldExecutable(string currentExePath)
        {
            try
            {
                string oldPath = currentExePath + ".old";
                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }
            catch { }

            try
            {
                if (Directory.Exists(ProgramDataAppDir) &&
                    (File.GetAttributes(ProgramDataAppDir) & FileAttributes.ReparsePoint) == 0)
                {
                    foreach (string dir in Directory.GetDirectories(ProgramDataAppDir, "UpdateStaging_*"))
                    {
                        try
                        {
                            if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) == 0)
                                Directory.Delete(dir, recursive: true);
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        private static bool IsTrustedGitHubHost(string host, bool allowGitHubApi)
        {
            if (string.IsNullOrEmpty(host)) return false;
            if (allowGitHubApi && string.Equals(host, "api.github.com", StringComparison.OrdinalIgnoreCase))
                return true;
            return string.Equals(host, "github.com", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(host, "objects.githubusercontent.com", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(host, "release-assets.githubusercontent.com", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(host, "github-releases.githubusercontent.com", StringComparison.OrdinalIgnoreCase);
        }

        private static async Task<T> FetchWithSafeRedirectsAsync<T>(string url, bool allowGitHubApi, Func<HttpResponseMessage, Task<T>> reader)
        {
            using (var handler = new HttpClientHandler { AllowAutoRedirect = false })
            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("HostsGuard-Updater/1.4");

                Uri currentUri = new Uri(url);
                for (int hop = 0; hop <= MaxRedirects; hop++)
                {
                    if (!string.Equals(currentUri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Blocked non-HTTPS update URL: " + currentUri);
                    if (!IsTrustedGitHubHost(currentUri.Host, allowGitHubApi))
                        throw new InvalidOperationException("Blocked untrusted update host: " + currentUri.Host);

                    using (var response = await client.GetAsync(currentUri, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                    {
                        int code = (int)response.StatusCode;
                        if (code >= 300 && code < 400 && response.Headers.Location != null)
                        {
                            Uri nextUri = response.Headers.Location.IsAbsoluteUri
                                ? response.Headers.Location
                                : new Uri(currentUri, response.Headers.Location);
                            currentUri = nextUri;
                            continue;
                        }

                        response.EnsureSuccessStatusCode();
                        return await reader(response).ConfigureAwait(false);
                    }
                }

                throw new InvalidOperationException("Too many redirects while fetching update.");
            }
        }

        private static Task<string> GetStringSafeAsync(string url, bool allowGitHubApi)
        {
            return FetchWithSafeRedirectsAsync(url, allowGitHubApi, async resp =>
            {
                using (var stream = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var ms = new MemoryStream())
                {
                    await CopyBoundedAsync(stream, ms, MaxMetadataBytes).ConfigureAwait(false);
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            });
        }

        private static Task<bool> DownloadFileSafeAsync(string url, string destPath, long maxBytes)
        {
            return FetchWithSafeRedirectsAsync(url, allowGitHubApi: false, async resp =>
            {
                using (var stream = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using (var fs = File.Create(destPath))
                {
                    await CopyBoundedAsync(stream, fs, maxBytes).ConfigureAwait(false);
                    return true;
                }
            });
        }

        private static async Task CopyBoundedAsync(Stream input, Stream output, long maxBytes)
        {
            byte[] buffer = new byte[81920];
            long total = 0;
            int read;
            while ((read = await input.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
            {
                checked { total += read; }
                if (total > maxBytes)
                    throw new InvalidDataException("Download exceeded maximum allowed byte limit.");
                await output.WriteAsync(buffer, 0, read).ConfigureAwait(false);
            }
        }
    }
}
