using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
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

        public static string AddBlockedDomains(string hostsContent, IEnumerable<string> domains, out int addedCount)
        {
            addedCount = 0;
            var existing = new HashSet<string>(ExtractBlockedDomains(hostsContent), StringComparer.OrdinalIgnoreCase);
            var sb = new StringBuilder(hostsContent ?? string.Empty);

            if (sb.Length > 0 && !hostsContent.EndsWith("\n", StringComparison.Ordinal))
                sb.Append(Environment.NewLine);

            foreach (string domain in domains)
            {
                if (string.IsNullOrWhiteSpace(domain)) continue;
                string normalized = domain.Trim().ToLowerInvariant();
                if (existing.Add(normalized))
                {
                    sb.Append("0.0.0.0\t").Append(normalized).Append(Environment.NewLine);
                    addedCount++;
                }
            }

            return sb.ToString();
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
            domain = null;
            if (string.IsNullOrWhiteSpace(line)) return false;

            string trimmed = line.Trim();
            if (trimmed.StartsWith("#", StringComparison.Ordinal)) return false;

            int commentIdx = trimmed.IndexOf('#');
            if (commentIdx >= 0)
                trimmed = trimmed.Substring(0, commentIdx).Trim();

            string[] tokens = trimmed.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 2) return false;

            if (tokens[0] != "0.0.0.0" && tokens[0] != "127.0.0.1") return false;

            string host = tokens[1].Trim().ToLowerInvariant();
            if (host == "localhost" || host == "localhost.localdomain") return false;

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
    }
}
