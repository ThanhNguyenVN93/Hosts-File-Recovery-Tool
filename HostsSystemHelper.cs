using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace frm_hosts_file_recovery
{
    internal static class HostsSystemHelper
    {
        [DllImport("dnsapi.dll", EntryPoint = "DnsFlushResolverCache")]
        private static extern bool DnsFlushResolverCacheNative();

        /// <summary>
        /// Flushes the Windows DNS resolver cache directly via dnsapi.dll,
        /// falling back to ipconfig /flushdns if the native call fails.
        /// </summary>
        public static bool FlushDnsCache()
        {
            try
            {
                if (DnsFlushResolverCacheNative())
                    return true;
            }
            catch
            {
                // Fall back to ipconfig below.
            }

            try
            {
                using (var p = new Process())
                {
                    p.StartInfo = new ProcessStartInfo("ipconfig", "/flushdns")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    p.Start();
                    p.WaitForExit(5000);
                    return p.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Reads a text file supporting UTF-8 (with or without BOM) and ANSI (system default).
        /// </summary>
        public static string ReadTextSmart(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            try
            {
                var strictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
                string text = strictUtf8.GetString(bytes);
                if (text.Length > 0 && text[0] == '\uFEFF')
                    text = text.Substring(1);
                return text;
            }
            catch (DecoderFallbackException)
            {
                return Encoding.Default.GetString(bytes);
            }
        }

        /// <summary>
        /// Normalizes a user-supplied domain or URL into a clean lowercase hostname.
        /// Returns null if the input is empty, a comment, or not a valid domain.
        /// </summary>
        public static string NormalizeDomain(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            string s = raw.Trim();
            if (s.StartsWith("#", StringComparison.Ordinal)) return null;

            int hashIdx = s.IndexOf('#');
            if (hashIdx >= 0)
                s = s.Substring(0, hashIdx).Trim();

            if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(7);
            else if (s.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(8);

            int slashIdx = s.IndexOf('/');
            if (slashIdx >= 0)
                s = s.Substring(0, slashIdx);

            int colonIdx = s.IndexOf(':');
            if (colonIdx >= 0)
                s = s.Substring(0, colonIdx);

            s = s.Trim().TrimEnd('.').ToLowerInvariant();

            if (string.IsNullOrEmpty(s) || !s.Contains(".") || s.Contains(" ") || s.Contains("\t"))
                return null;

            if (s == "localhost" || s == "0.0.0.0" || s == "127.0.0.1")
                return null;

            return s;
        }

        /// <summary>
        /// Expands a root domain (e.g., facebook.com) to also include www.facebook.com.
        /// </summary>
        public static IEnumerable<string> ExpandDomainWithWww(string normalizedDomain)
        {
            if (string.IsNullOrEmpty(normalizedDomain)) yield break;

            yield return normalizedDomain;

            if (!normalizedDomain.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
            {
                // Add www. for 2-label domains (e.g. facebook.com) or common second-level TLDs (e.g. game.com.vn)
                string[] parts = normalizedDomain.Split('.');
                if (parts.Length == 2 || (parts.Length == 3 && parts[1].Length <= 3 && parts[2].Length == 2))
                    yield return "www." + normalizedDomain;
            }
        }

        /// <summary>
        /// Parses a list of raw lines (from .txt import or textbox) into deduplicated normalized domains.
        /// </summary>
        public static List<string> ParseDomainsFromLines(IEnumerable<string> lines, bool expandWww = true)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<string>();

            foreach (string line in lines)
            {
                string domain = NormalizeDomain(line);
                if (domain == null) continue;

                IEnumerable<string> variants = expandWww
                    ? ExpandDomainWithWww(domain)
                    : new[] { domain };

                foreach (string d in variants)
                {
                    if (seen.Add(d))
                        result.Add(d);
                }
            }

            return result;
        }

        /// <summary>
        /// Extracts blocked hostnames (0.0.0.0 or 127.0.0.1, excluding localhost) from hosts file text.
        /// </summary>
        public static List<string> ExtractBlockedDomains(string hostsContent)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var list = new List<string>();
            if (string.IsNullOrEmpty(hostsContent)) return list;

            using (var reader = new StringReader(hostsContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (TryParseBlockEntry(line, out string domain) && seen.Add(domain))
                        list.Add(domain);
                }
            }

            return list;
        }

        public static string AddBlockedDomains(string hostsContent, IEnumerable<string> domains, out int addedCount, bool includeIpv6 = false, string categoryTag = null)
        {
            addedCount = 0;
            var existingPairs = ExtractIpDomainPairs(hostsContent);
            var sb = new StringBuilder(hostsContent ?? string.Empty);

            if (sb.Length > 0 && !hostsContent.EndsWith("\n", StringComparison.Ordinal))
                sb.Append(Environment.NewLine);

            string tagSuffix = string.IsNullOrWhiteSpace(categoryTag) ? string.Empty : $" # [{categoryTag.Trim()}]";

            foreach (string domain in domains)
            {
                if (string.IsNullOrWhiteSpace(domain)) continue;
                string normalized = domain.Trim().ToLowerInvariant();
                bool addedAnyForDomain = false;

                if (existingPairs.Add("0.0.0.0|" + normalized))
                {
                    sb.Append("0.0.0.0\t").Append(normalized).Append(tagSuffix).Append(Environment.NewLine);
                    addedAnyForDomain = true;
                }

                if (includeIpv6 && existingPairs.Add("::|" + normalized))
                {
                    sb.Append("::\t").Append(normalized).Append(tagSuffix).Append(Environment.NewLine);
                    addedAnyForDomain = true;
                }

                if (addedAnyForDomain)
                    addedCount++;
            }

            return sb.ToString();
        }

        private static HashSet<string> ExtractIpDomainPairs(string hostsContent)
        {
            var pairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(hostsContent)) return pairs;

            using (var reader = new StringReader(hostsContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (TryParseBlockEntryWithIp(line, out string ip, out string domain))
                        pairs.Add(ip + "|" + domain);
                }
            }
            return pairs;
        }

        public static string RemoveBlockedDomains(string hostsContent, IEnumerable<string> domainsToRemove, out int removedCount)
        {
            removedCount = 0;
            var removeSet = new HashSet<string>(domainsToRemove, StringComparer.OrdinalIgnoreCase);
            if (removeSet.Count == 0 || string.IsNullOrEmpty(hostsContent))
                return hostsContent ?? string.Empty;

            var keptLines = new List<string>();
            using (var reader = new StringReader(hostsContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (TryParseBlockEntry(line, out string domain) && removeSet.Contains(domain))
                    {
                        removedCount++;
                        continue;
                    }
                    keptLines.Add(line);
                }
            }

            return string.Join(Environment.NewLine, keptLines) + (keptLines.Count > 0 ? Environment.NewLine : string.Empty);
        }

        private static bool TryParseBlockEntry(string line, out string domain)
        {
            return TryParseBlockEntryWithIp(line, out _, out domain);
        }

        private static bool TryParseBlockEntryWithIp(string line, out string ip, out string domain)
        {
            ip = null;
            domain = null;
            if (string.IsNullOrWhiteSpace(line)) return false;

            string trimmed = line.Trim();
            if (trimmed.StartsWith("#", StringComparison.Ordinal)) return false;

            int commentIdx = trimmed.IndexOf('#');
            if (commentIdx >= 0)
                trimmed = trimmed.Substring(0, commentIdx).Trim();

            string[] tokens = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 2) return false;

            if (tokens[0] != "0.0.0.0" && tokens[0] != "127.0.0.1" && tokens[0] != "::") return false;

            string host = tokens[1].Trim().ToLowerInvariant();
            if (host == "localhost" || host == "localhost.localdomain") return false;

            ip = tokens[0];
            domain = host;
            return true;
        }

        // ─────────────────────────────────────────────────────────────
        // Browser DNS-over-HTTPS (DoH) Policy Helpers
        // ─────────────────────────────────────────────────────────────

        private static readonly string[] ChromiumPolicyPaths =
        {
            @"SOFTWARE\Policies\Google\Chrome",
            @"SOFTWARE\Policies\Microsoft\Edge",
            @"SOFTWARE\Policies\CocCoc\Browser",
            @"SOFTWARE\Policies\BraveSoftware\Brave"
        };

        private const string FirefoxDohPolicyPath = @"SOFTWARE\Policies\Mozilla\Firefox\DNSOverHTTPS";

        /// <summary>
        /// Returns how many browser policy hives currently disable DNS-over-HTTPS (0..5).
        /// </summary>
        public static int GetDisabledDohPolicyCount()
        {
            int count = 0;

            foreach (string subKey in ChromiumPolicyPaths)
            {
                try
                {
                    using (var key = Registry.LocalMachine.OpenSubKey(subKey, writable: false))
                    {
                        if (key == null) continue;
                        var mode = key.GetValue("DnsOverHttpsMode") as string;
                        var builtIn = key.GetValue("BuiltInDnsClientEnabled");
                        if (string.Equals(mode, "off", StringComparison.OrdinalIgnoreCase) ||
                            (builtIn is int intVal && intVal == 0))
                        {
                            count++;
                        }
                    }
                }
                catch { }
            }

            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(FirefoxDohPolicyPath, writable: false))
                {
                    if (key != null && key.GetValue("Enabled") is int ffVal && ffVal == 0)
                        count++;
                }
            }
            catch { }

            return count;
        }

        /// <summary>
        /// Enforces or clears browser DoH-off policies so the system hosts file is respected.
        /// </summary>
        public static void SetBrowserDohDisabled(bool disableDoh)
        {
            foreach (string subKey in ChromiumPolicyPaths)
            {
                if (disableDoh)
                {
                    using (var key = Registry.LocalMachine.CreateSubKey(subKey))
                    {
                        key?.SetValue("DnsOverHttpsMode", "off", RegistryValueKind.String);
                        key?.SetValue("BuiltInDnsClientEnabled", 0, RegistryValueKind.DWord);
                    }
                }
                else
                {
                    using (var key = Registry.LocalMachine.OpenSubKey(subKey, writable: true))
                    {
                        if (key == null) continue;
                        key.DeleteValue("DnsOverHttpsMode", throwOnMissingValue: false);
                        key.DeleteValue("BuiltInDnsClientEnabled", throwOnMissingValue: false);
                    }
                }
            }

            if (disableDoh)
            {
                using (var key = Registry.LocalMachine.CreateSubKey(FirefoxDohPolicyPath))
                {
                    key?.SetValue("Enabled", 0, RegistryValueKind.DWord);
                }
            }
            else
            {
                using (var key = Registry.LocalMachine.OpenSubKey(FirefoxDohPolicyPath, writable: true))
                {
                    key?.DeleteValue("Enabled", throwOnMissingValue: false);
                }
            }
        }

        /// <summary>
        /// Returns how many Chromium-family browsers currently have a URLBlocklist policy set.
        /// </summary>
        public static int GetUrlBlocklistPolicyCount()
        {
            int count = 0;
            foreach (string subKey in ChromiumPolicyPaths)
            {
                try
                {
                    using (var key = Registry.LocalMachine.OpenSubKey(subKey + @"\URLBlocklist", writable: false))
                    {
                        if (key != null && key.ValueCount > 0)
                            count++;
                    }
                }
                catch { }
            }
            return count;
        }

        /// <summary>
        /// Clears both DoH overrides and URLBlocklist policies from supported browsers.
        /// </summary>
        public static void ResetAllBrowserPolicies()
        {
            SetBrowserDohDisabled(false);

            foreach (string subKey in ChromiumPolicyPaths)
            {
                try
                {
                    Registry.LocalMachine.DeleteSubKeyTree(subKey + @"\URLBlocklist", throwOnMissingSubKey: false);
                }
                catch { }
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Elevated Drag & Drop (WM_DROPFILES + UIPI message filter)
        // ─────────────────────────────────────────────────────────────

        public const int WM_DROPFILES = 0x0233;
        private const int WM_COPYGLOBALDATA = 0x0049;
        private const uint MSGFLT_ALLOW = 1;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern void DragAcceptFiles(IntPtr hWnd, bool fAccept);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint DragQueryFile(IntPtr hDrop, uint iFile, StringBuilder lpszFile, uint cch);

        [DllImport("shell32.dll")]
        private static extern void DragFinish(IntPtr hDrop);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeWindowMessageFilterEx(IntPtr hWnd, uint msg, uint action, IntPtr pChangeFilterStruct);

        public static void EnableElevatedFileDrop(IntPtr hWnd)
        {
            try
            {
                ChangeWindowMessageFilterEx(hWnd, WM_DROPFILES, MSGFLT_ALLOW, IntPtr.Zero);
                ChangeWindowMessageFilterEx(hWnd, WM_COPYGLOBALDATA, MSGFLT_ALLOW, IntPtr.Zero);
                DragAcceptFiles(hWnd, true);
            }
            catch { }
        }

        public static string[] ExtractDroppedFiles(IntPtr hDrop)
        {
            try
            {
                uint count = DragQueryFile(hDrop, 0xFFFFFFFF, null, 0);
                var files = new List<string>((int)count);
                for (uint i = 0; i < count; i++)
                {
                    uint len = DragQueryFile(hDrop, i, null, 0);
                    var sb = new StringBuilder((int)len + 1);
                    DragQueryFile(hDrop, i, sb, (uint)sb.Capacity);
                    files.Add(sb.ToString());
                }
                return files.ToArray();
            }
            finally
            {
                DragFinish(hDrop);
            }
        }

        // ─────────────────────────────────────────────────────────────
        // DNS Resolution Test
        // ─────────────────────────────────────────────────────────────

        public static string TestDomainResolution(string rawInput)
        {
            string domain = NormalizeDomain(rawInput);
            if (domain == null)
                return "Invalid domain name.";

            try
            {
                IPAddress[] addrs = Dns.GetHostAddresses(domain);
                if (addrs == null || addrs.Length == 0)
                    return $"{domain} -> No IP addresses returned.";

                var ipList = new List<string>(addrs.Length);
                bool allSinkholed = true;
                foreach (IPAddress ip in addrs)
                {
                    string s = ip.ToString();
                    ipList.Add(s);
                    if (s != "0.0.0.0" && s != "127.0.0.1" && s != "::1" && s != "::")
                        allSinkholed = false;
                }

                string joined = string.Join(", ", ipList);
                return allSinkholed
                    ? $"BLOCKED: {domain} -> {joined}"
                    : $"ALLOWED (not blocked by Windows DNS): {domain} -> {joined}";
            }
            catch (SocketException ex)
            {
                return $"UNRESOLVED ({ex.SocketErrorCode}): {domain}";
            }
            catch (Exception ex)
            {
                return $"Error testing {domain}: {ex.Message}";
            }
        }

        // ─────────────────────────────────────────────────────────────
        // SafeSearch (Google & Bing) & Hosts Diff Helpers
        // ─────────────────────────────────────────────────────────────

        private const string SafeSearchMarker = "# HostsGuard SafeSearch";
        private static readonly string[] SafeSearchGoogleHosts = { "www.google.com", "google.com", "www.google.com.vn", "google.com.vn" };
        private static readonly string[] SafeSearchBingHosts = { "www.bing.com", "bing.com" };

        public static bool IsSafeSearchEnabled(string hostsContent)
        {
            if (string.IsNullOrEmpty(hostsContent)) return false;
            return hostsContent.IndexOf(SafeSearchMarker, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string ResolveFirstIpv4OrFallback(string host, string fallbackIp)
        {
            try
            {
                foreach (IPAddress ip in Dns.GetHostAddresses(host))
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                        return ip.ToString();
                }
            }
            catch { }
            return fallbackIp;
        }

        public static string SetSafeSearchEnabled(string hostsContent, bool enable)
        {
            var keptLines = new List<string>();
            if (!string.IsNullOrEmpty(hostsContent))
            {
                using (var reader = new StringReader(hostsContent))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string trimmed = line.Trim();
                        if (trimmed.StartsWith(SafeSearchMarker, StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (trimmed.IndexOf("# safe-search", StringComparison.OrdinalIgnoreCase) >= 0)
                            continue;
                        keptLines.Add(line);
                    }
                }
            }

            while (keptLines.Count > 0 && string.IsNullOrWhiteSpace(keptLines[keptLines.Count - 1]))
                keptLines.RemoveAt(keptLines.Count - 1);

            var sb = new StringBuilder();
            if (keptLines.Count > 0)
                sb.Append(string.Join(Environment.NewLine, keptLines)).Append(Environment.NewLine);

            if (enable)
            {
                string googleIp = ResolveFirstIpv4OrFallback("forcesafesearch.google.com", "216.239.38.120");
                string bingIp = ResolveFirstIpv4OrFallback("strict.bing.com", "204.79.197.220");

                if (sb.Length > 0)
                    sb.Append(Environment.NewLine);

                sb.Append(SafeSearchMarker).Append(" (Google & Bing)").Append(Environment.NewLine);
                foreach (string h in SafeSearchGoogleHosts)
                    sb.Append(googleIp).Append('\t').Append(h).Append(" # safe-search").Append(Environment.NewLine);
                foreach (string h in SafeSearchBingHosts)
                    sb.Append(bingIp).Append('\t').Append(h).Append(" # safe-search").Append(Environment.NewLine);
            }

            return sb.ToString();
        }

        public static string BuildHostsDiffSummary(string currentContent, string backupContent)
        {
            var currentLines = SplitNonEmptyLines(currentContent);
            var backupLines = SplitNonEmptyLines(backupContent);

            var currentSet = new HashSet<string>(currentLines, StringComparer.OrdinalIgnoreCase);
            var backupSet = new HashSet<string>(backupLines, StringComparer.OrdinalIgnoreCase);

            var onlyInBackup = new List<string>();
            foreach (string line in backupLines)
            {
                if (!currentSet.Contains(line))
                    onlyInBackup.Add("+ " + line);
            }

            var onlyInCurrent = new List<string>();
            foreach (string line in currentLines)
            {
                if (!backupSet.Contains(line))
                    onlyInCurrent.Add("- " + line);
            }

            if (onlyInBackup.Count == 0 && onlyInCurrent.Count == 0)
                return "No differences — this backup matches the current hosts file.";

            var sb = new StringBuilder();
            sb.AppendLine($"Comparison vs. current hosts (+{onlyInBackup.Count} added if restored, -{onlyInCurrent.Count} removed if restored):");
            sb.AppendLine();
            foreach (string l in onlyInBackup) sb.AppendLine(l);
            foreach (string l in onlyInCurrent) sb.AppendLine(l);
            return sb.ToString();
        }

        private static List<string> SplitNonEmptyLines(string text)
        {
            var list = new List<string>();
            if (string.IsNullOrEmpty(text)) return list;
            using (var reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string t = line.Trim();
                    if (t.Length > 0)
                        list.Add(t);
                }
            }
            return list;
        }

        // ─────────────────────────────────────────────────────────────
        // Hosts Health Check, Duplicate Cleaner & Community Blocklists
        // ─────────────────────────────────────────────────────────────

        public static string AnalyzeHostsHealth(string hostsContent, out int suspiciousCount, out int duplicateCount)
        {
            suspiciousCount = 0;
            duplicateCount = 0;

            var seenPairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var suspiciousLines = new List<string>();
            var duplicateLines = new List<string>();
            int malformedCount = 0;
            int totalEntries = 0;

            if (!string.IsNullOrEmpty(hostsContent))
            {
                using (var reader = new StringReader(hostsContent))
                {
                    string line;
                    int lineNum = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNum++;
                        string trimmed = line.Trim();
                        if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                            continue;

                        int commentIdx = trimmed.IndexOf('#');
                        string body = commentIdx >= 0 ? trimmed.Substring(0, commentIdx).Trim() : trimmed;
                        if (body.Length == 0) continue;

                        string[] tokens = body.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (tokens.Length < 2 || !IPAddress.TryParse(tokens[0], out _))
                        {
                            malformedCount++;
                            continue;
                        }

                        totalEntries++;
                        string ip = tokens[0];
                        string host = tokens[1].ToLowerInvariant();

                        if (!seenPairs.Add(ip + "|" + host))
                        {
                            duplicateCount++;
                            if (duplicateLines.Count < 15)
                                duplicateLines.Add($"Line {lineNum}: {ip} {host}");
                        }

                        bool isSafeIp = ip == "0.0.0.0" || ip == "127.0.0.1" || ip == "::1" || ip == "::";
                        bool isSafeSearch = trimmed.IndexOf("# safe-search", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!isSafeIp && !isSafeSearch)
                        {
                            suspiciousCount++;
                            if (suspiciousLines.Count < 15)
                                suspiciousLines.Add($"Line {lineNum}: {ip} -> {host}");
                        }
                    }
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Hosts Health Report ({totalEntries} active entries):");
            sb.AppendLine($"• Non-sinkhole / custom IP redirects: {suspiciousCount}");
            sb.AppendLine($"• Duplicate entries: {duplicateCount}");
            sb.AppendLine($"• Malformed lines: {malformedCount}");

            if (suspiciousLines.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Custom / Suspicious Redirects (verify these are intentional):");
                foreach (string s in suspiciousLines) sb.AppendLine("  ! " + s);
            }
            if (duplicateLines.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Sample Duplicates (click 'Clean Dupes' to remove):");
                foreach (string d in duplicateLines) sb.AppendLine("  - " + d);
            }
            if (suspiciousCount == 0 && duplicateCount == 0 && malformedCount == 0)
            {
                sb.AppendLine();
                sb.AppendLine("All entries look clean!");
            }

            return sb.ToString();
        }

        public static string CleanDuplicateEntries(string hostsContent, out int removedCount)
        {
            removedCount = 0;
            if (string.IsNullOrEmpty(hostsContent)) return string.Empty;

            var seenPairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var kept = new List<string>();

            using (var reader = new StringReader(hostsContent))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                    {
                        kept.Add(line);
                        continue;
                    }

                    int commentIdx = trimmed.IndexOf('#');
                    string body = commentIdx >= 0 ? trimmed.Substring(0, commentIdx).Trim() : trimmed;
                    string[] tokens = body.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length >= 2 && IPAddress.TryParse(tokens[0], out _))
                    {
                        string key = tokens[0] + "|" + tokens[1].ToLowerInvariant();
                        if (!seenPairs.Add(key))
                        {
                            removedCount++;
                            continue;
                        }
                    }

                    kept.Add(line);
                }
            }

            return string.Join(Environment.NewLine, kept) + (kept.Count > 0 ? Environment.NewLine : string.Empty);
        }

        public static async Task<List<string>> DownloadCommunityBlocklistAsync(string url, bool expandWww)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(15);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("HostsGuard/1.3");
                string text = await client.GetStringAsync(url).ConfigureAwait(false);
                var domains = new List<string>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using (var reader = new StringReader(text))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (TryParseBlockEntry(line, out string domain))
                        {
                            foreach (string v in expandWww ? ExpandDomainWithWww(domain) : new[] { domain })
                            {
                                if (seen.Add(v))
                                    domains.Add(v);
                            }
                        }
                    }
                }
                return domains;
            }
        }

        // ─────────────────────────────────────────────────────────────
        // Global Hotkey (Ctrl + Alt + Shift + H)
        // ─────────────────────────────────────────────────────────────

        public const int WM_HOTKEY = 0x0312;
        public const int HOTKEY_TOGGLE_ID = 0x4847;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public static void RegisterToggleHotkey(IntPtr hWnd)
        {
            try { RegisterHotKey(hWnd, HOTKEY_TOGGLE_ID, MOD_CONTROL | MOD_ALT | MOD_SHIFT, (uint)'H'); }
            catch { }
        }

        public static void UnregisterToggleHotkey(IntPtr hWnd)
        {
            try { UnregisterHotKey(hWnd, HOTKEY_TOGGLE_ID); }
            catch { }
        }
    }
}
