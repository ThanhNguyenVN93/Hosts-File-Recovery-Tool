using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using frm_hosts_file_recovery.Services;

namespace frm_hosts_file_recovery
{
    public partial class Form1 : Form
    {
        private static readonly string HostsPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                         @"drivers\etc\hosts");

        // Backups chứa nội dung sẽ được ghi thẳng vào hosts file hệ thống (với quyền admin).
        // Dùng %ProgramData% + ACL chỉ cho phép Administrators/SYSTEM ghi, chặn tiến trình
        // không-elevate (kể cả chạy bởi cùng tài khoản admin) cấy file vào đây.
        private static readonly string BackupsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "HostsFileRecoveryTool", "Backups");

        private static readonly Encoding Utf8NoBom =
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        private List<string> _allBlockedDomains = new List<string>();
        private bool _isDarkMode = false;
        private int _hostsSearchIndex = 0;
        private bool _skipSaveSettingsOnClose = false;
        private int _currentPageIndex = 0;
        private string _currentLang = "en";

        /// <summary>Tạo BackupsDir (nếu chưa có) với ACL chỉ cho phép Administrators/SYSTEM.</summary>
        private static void EnsureBackupsDirSecured()
        {
            bool exists = Directory.Exists(BackupsDir);

            try
            {
                var security = new DirectorySecurity();
                security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);

                var inherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
                var admins = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
                var system = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
                var users = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);

                security.AddAccessRule(new FileSystemAccessRule(
                    admins, FileSystemRights.FullControl, inherit, PropagationFlags.None, AccessControlType.Allow));
                security.AddAccessRule(new FileSystemAccessRule(
                    system, FileSystemRights.FullControl, inherit, PropagationFlags.None, AccessControlType.Allow));
                // Allow non-elevated Explorer ("Open Folder") to view/copy backups, while blocking all writes.
                security.AddAccessRule(new FileSystemAccessRule(
                    users, FileSystemRights.ReadAndExecute, inherit, PropagationFlags.None, AccessControlType.Allow));

                if (exists)
                    // Thư mục có sẵn (có thể do tiến trình khác tạo trước với ACL lỏng) → siết lại ACL.
                    new DirectoryInfo(BackupsDir).SetAccessControl(security);
                else
                    Directory.CreateDirectory(BackupsDir, security);
            }
            catch
            {
                if (exists) return;
                // App luôn chạy với quyền Administrator (ép bởi app.manifest) nên nhánh này
                // hiếm khi xảy ra; vẫn tạo thư mục bình thường để tính năng backup không bị hỏng hẳn.
                Directory.CreateDirectory(BackupsDir);
            }
        }

        /// <summary>
        /// Ghi file theo kiểu atomic (ghi ra file tạm cùng thư mục rồi swap vào đích) để tránh
        /// hosts file bị cắt cụt/hỏng nếu tiến trình bị kill hoặc máy mất điện giữa chừng khi ghi.
        /// </summary>
        private static void AtomicWriteAllText(string path, string content, Encoding encoding)
        {
            string dir = Path.GetDirectoryName(path);
            string tempPath = Path.Combine(dir, Path.GetFileName(path) + ".tmp_" + Guid.NewGuid().ToString("N").Substring(0, 8));

            File.WriteAllText(tempPath, content, encoding);
            try
            {
                if (File.Exists(path))
                    File.Replace(tempPath, path, destinationBackupFileName: null);
                else
                    File.Move(tempPath, path);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }

        // ─────────────────────────────────────────────
        // PHASE 1 – App Startup & Reloading
        // ─────────────────────────────────────────────

        public Form1()
        {
            InitializeComponent();
            var ver = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            lblBrandSub.Text = $"v{ver.Major}.{ver.Minor}.{ver.Build}  •  Administrator";
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? this.Icon; } catch { }
            trayIcon.Icon = this.Icon ?? SystemIcons.Shield;

            var uiSettings = NetworkRepairHelper.LoadSettings();
            chkRememberUi.Checked = uiSettings.RememberUi;
            if (uiSettings.RememberUi)
            {
                this.ClientSize = new Size(uiSettings.WindowWidth, uiSettings.WindowHeight);
                _isDarkMode = uiSettings.DarkMode;
                if (_isDarkMode) ApplyTheme(true);
                _currentLang = uiSettings.Language ?? "en";
                if (_currentLang != "en") ApplyLanguage(_currentLang);
            }

            this.FormClosing += (s, e) =>
            {
                if (!_skipSaveSettingsOnClose)
                {
                    NetworkRepairHelper.SaveSettings(new AppSettingsData
                    {
                        RememberUi = chkRememberUi.Checked,
                        DarkMode = _isDarkMode,
                        Language = _currentLang,
                        WindowWidth = this.WindowState == FormWindowState.Normal ? this.ClientSize.Width : 1080,
                        WindowHeight = this.WindowState == FormWindowState.Normal ? this.ClientSize.Height : 650
                    });
                }
            };
            this.FormClosed += (s, e) => { trayIcon.Visible = false; };
            SwitchPage(0);
            ReloadBackupList();
            LoadHostsFile();
            RefreshDohStatus();
            ReloadAppBlockerLists();
            RefreshActivityLog();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            HostsSystemHelper.EnableElevatedFileDrop(this.Handle);
            HostsSystemHelper.RegisterToggleHotkey(this.Handle);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            HostsSystemHelper.UnregisterToggleHotkey(this.Handle);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == HostsSystemHelper.WM_DROPFILES)
            {
                string[] files = HostsSystemHelper.ExtractDroppedFiles(m.WParam);
                HandleDroppedTxtFiles(files);
                return;
            }
            if (m.Msg == HostsSystemHelper.WM_HOTKEY && m.WParam.ToInt32() == HostsSystemHelper.HOTKEY_TOGGLE_ID)
            {
                if (this.Visible)
                    tsbHideToTray_Click(this, EventArgs.Empty);
                else
                    mnuTrayOpen_Click(this, EventArgs.Empty);
                return;
            }
            base.WndProc(ref m);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                btnRefresh.PerformClick();
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                e.Handled = true;
                if (pageHosts.Visible)
                {
                    txtHostsSearch.Focus();
                    txtHostsSearch.SelectAll();
                }
                else if (pageBlocker.Visible)
                {
                    txtBlockFilter.Focus();
                    txtBlockFilter.SelectAll();
                }
            }
            else if (e.Control && e.KeyCode == Keys.S && pageHosts.Visible && chkEditMode.Checked)
            {
                e.Handled = true;
                btnSaveHosts.PerformClick();
            }
        }

        private void SwitchPage(int index)
        {
            _currentPageIndex = index;
            pageHosts.Visible = index == 0;
            pageBlocker.Visible = index == 1;
            pageBackups.Visible = index == 2;
            pageApps.Visible = index == 3;
            pageRepair.Visible = index == 4;

            Button[] navs = { btnNavHosts, btnNavBlocker, btnNavBackups, btnNavApps, btnNavRepair };
            for (int i = 0; i < navs.Length; i++)
            {
                bool active = i == index;
                navs[i].BackColor = active ? Color.FromArgb(33, 40, 48) : Color.FromArgb(22, 27, 34);
                navs[i].ForeColor = active ? Color.White : Color.FromArgb(177, 186, 196);
                navs[i].Font = new Font("Segoe UI", 9.5F, active ? FontStyle.Bold : FontStyle.Regular);
            }

            pnlNavIndicator.Top = navs[index].Top;
            pnlNavIndicator.BringToFront();

            bool vi = _currentLang == "vi";
            switch (index)
            {
                case 0:
                    lblPageTitle.Text = vi ? "Hosts & Khôi phục" : "Hosts & Recovery";
                    lblPageDesc.Text = vi ? "Xem, chỉnh sửa, sao lưu và khôi phục an toàn file hosts Windows" : "Inspect, edit, back up, and atomically restore your Windows hosts file";
                    break;
                case 1:
                    lblPageTitle.Text = vi ? "Chặn Tên Miền & DoH" : "Domain Blocker & DoH Policy";
                    lblPageDesc.Text = vi ? "Chặn web qua hosts, nhập/xuất file .txt và khóa DoH trình duyệt" : "Block domains via hosts, import/export .txt lists, and control browser DoH overrides";
                    break;
                case 2:
                    lblPageTitle.Text = vi ? "Quản lý Bản sao lưu" : "Backup Manager";
                    lblPageDesc.Text = vi ? "Xem các bản sao lưu trong %ProgramData%, so sánh, khôi phục hoặc xóa" : "Browse secured %ProgramData% snapshots, preview contents, restore, or delete";
                    break;
                case 3:
                    lblPageTitle.Text = vi ? "Chặn Game / Ứng dụng" : "App / Game Blocker";
                    lblPageDesc.Text = vi ? "Chặn game offline và file .exe qua IFEO hoặc giám sát thư mục" : "Block offline games and executables via Windows IFEO or folder process watcher";
                    break;
                case 4:
                    lblPageTitle.Text = vi ? "Sửa Mạng & Cài đặt" : "Network Repair & Settings";
                    lblPageDesc.Text = vi ? "Reset Proxy, Winsock, TCP/IP, xem nhật ký hoặc gỡ sạch Hosts Guard" : "Reset Proxy, Winsock, TCP/IP, review activity logs, or clean uninstall Hosts Guard";
                    RefreshActivityLog();
                    break;
            }
        }

        private void LoadHostsFile()
        {
            chkEditMode.Checked = false;

            if (!File.Exists(HostsPath))
            {
                txtHostsContent.Text = string.Empty;
                SetStatus("Hosts Missing — Click \"Restore Default\"", false);
                SetFooter("Hosts file not found at " + HostsPath);
                btnBackup.Enabled = false;
                btnToggleReadOnly.Enabled = false;
                btnRestoreDefault.Enabled = true;
                btnRestoreSelected.Enabled = cboBackups.Items.Count > 0;
                RefreshBlockedDomainsList(string.Empty);
                return;
            }

            try
            {
                string content = File.ReadAllText(HostsPath, Utf8NoBom);
                txtHostsContent.Text = content;

                bool isReadOnly = (File.GetAttributes(HostsPath) & FileAttributes.ReadOnly) != 0;
                btnToggleReadOnly.Text = isReadOnly ? "Unlock Hosts" : "Lock Hosts";

                var blocked = HostsSystemHelper.ExtractBlockedDomains(content);
                RefreshBlockedDomainsList(content);
                RefreshSafeSearchButton(content);

                string lockLabel = isReadOnly ? "Read-Only" : "Writable";
                SetStatus($"● Hosts OK\nProtection: {lockLabel}\nBlocked: {blocked.Count} domains", true);
                SetFooter($"Loaded {HostsPath} ({new FileInfo(HostsPath).Length:N0} bytes)");

                btnBackup.Enabled = true;
                btnToggleReadOnly.Enabled = true;
                btnRestoreDefault.Enabled = true;
                btnRestoreSelected.Enabled = cboBackups.Items.Count > 0;
            }
            catch (UnauthorizedAccessException) { HandleUnauthorized(); }
            catch (IOException ex) { HandleIOError(ex); }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void RefreshBlockedDomainsList(string hostsContent)
        {
            _allBlockedDomains = HostsSystemHelper.ExtractBlockedDomains(hostsContent);
            ApplyBlockedFilter();
        }

        private void ApplyBlockedFilter()
        {
            string filter = txtBlockFilter.Text.Trim();
            IEnumerable<string> filtered = string.IsNullOrEmpty(filter)
                ? _allBlockedDomains
                : _allBlockedDomains.Where(d => d.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);

            var items = filtered.ToList();
            lstBlockedDomains.BeginUpdate();
            lstBlockedDomains.Items.Clear();
            foreach (string domain in items)
                lstBlockedDomains.Items.Add(domain);
            lstBlockedDomains.EndUpdate();

            string filterNote = string.IsNullOrEmpty(filter) ? string.Empty : $" (showing {items.Count})";
            lblBlockedHeader.Text = $"Blocked domains in hosts ({_allBlockedDomains.Count}){filterNote}  —  Drag & drop .txt file anywhere to import:";
            btnUnblockSelected.Enabled = items.Count > 0;
            btnUnblockAll.Enabled = _allBlockedDomains.Count > 0;
            btnSelectAllBlocked.Enabled = items.Count > 0;
            btnExportTxt.Enabled = _allBlockedDomains.Count > 0;
        }

        private void txtBlockFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyBlockedFilter();
        }

        private void ReloadBackupList()
        {
            cboBackups.Items.Clear();
            lvBackups.Items.Clear();
            txtBackupPreview.Text = string.Empty;
            btnMgrRestore.Enabled = false;
            btnMgrCompare.Enabled = false;
            btnMgrDelete.Enabled = false;

            if (!Directory.Exists(BackupsDir))
            {
                btnRestoreSelected.Enabled = false;
                return;
            }

            var files = new DirectoryInfo(BackupsDir).GetFiles("*.bak");
            Array.Sort(files, (a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));

            foreach (var f in files)
            {
                cboBackups.Items.Add(f.Name);

                var item = new ListViewItem(f.Name);
                item.SubItems.Add(f.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
                item.SubItems.Add($"{f.Length:N0} B");
                item.Tag = f.FullName;
                lvBackups.Items.Add(item);
            }

            if (cboBackups.Items.Count > 0)
                cboBackups.SelectedIndex = 0;

            btnRestoreSelected.Enabled = cboBackups.Items.Count > 0;
        }

        private void RefreshDohStatus()
        {
            int dohCount = HostsSystemHelper.GetDisabledDohPolicyCount();
            int urlBlockCount = HostsSystemHelper.GetUrlBlocklistPolicyCount();
            string urlNote = urlBlockCount > 0 ? $" | URLBlocklist: {urlBlockCount} browser(s)" : string.Empty;

            if (dohCount > 0)
            {
                lblDohStatus.Text = $"Browser DoH: Disabled on {dohCount}/5 families (Hosts enforced){urlNote}";
                lblDohStatus.ForeColor = Color.FromArgb(22, 130, 76);
            }
            else
            {
                lblDohStatus.Text = $"Browser DoH: Default (may bypass hosts){urlNote}";
                lblDohStatus.ForeColor = Color.FromArgb(166, 94, 0);
            }
        }

        // ─────────────────────────────────────────────
        // PHASE 2 – Hosts & Recovery Tab Actions
        // ─────────────────────────────────────────────

        private void chkEditMode_CheckedChanged(object sender, EventArgs e)
        {
            bool editing = chkEditMode.Checked;
            txtHostsContent.ReadOnly = !editing;
            Color editorBg = editing
                ? (_isDarkMode ? Color.FromArgb(22, 27, 34) : Color.White)
                : (_isDarkMode ? Color.FromArgb(13, 17, 23) : Color.FromArgb(250, 251, 252));
            txtHostsContent.BackColor = editorBg;
            cardHostsEditor.BackColor = editorBg;
            chkEditMode.BackColor = editing
                ? Color.FromArgb(254, 243, 199)
                : (_isDarkMode ? Color.FromArgb(33, 40, 48) : Color.FromArgb(248, 250, 252));
            btnSaveHosts.Enabled = editing;
            SetFooter(editing ? "Edit Mode enabled — press Ctrl+S or click Save when done." : "Read-only preview mode.");
        }

        private void btnSaveHosts_Click(object sender, EventArgs e)
        {
            string newContent = txtHostsContent.Text;
            if (string.IsNullOrWhiteSpace(newContent))
            {
                var res = MessageBox.Show(
                    "The editor is empty. Are you sure you want to write an empty hosts file?",
                    "Confirm Empty Save", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res != DialogResult.Yes) return;
            }

            WriteHostsWithPipeline(newContent, "manual edits", confirmAction: false, showPopup: true);
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            if (!File.Exists(HostsPath))
            {
                MessageBox.Show("No hosts file to back up.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string content = File.ReadAllText(HostsPath, Utf8NoBom);
                EnsureBackupsDirSecured();

                string fileName = "hosts_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".bak";
                string destPath = Path.Combine(BackupsDir, fileName);
                File.WriteAllText(destPath, content, Utf8NoBom);

                ReloadBackupList();
                SetFooter("Backup saved: " + fileName);
                MessageBox.Show("Backup saved to:\n" + destPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException) { HandleUnauthorized(); }
            catch (IOException ex) { HandleIOError(ex); }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnRestoreDefault_Click(object sender, EventArgs e)
        {
            WriteHostsWithPipeline(DefaultHostsContent(), "Windows default content", confirmAction: true, showPopup: true);
        }

        private void btnRestoreSelected_Click(object sender, EventArgs e)
        {
            if (cboBackups.SelectedItem == null)
            {
                MessageBox.Show("No backup file selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RestoreFromBackupFileName(cboBackups.SelectedItem.ToString());
        }

        private void RestoreFromBackupFileName(string fileName)
        {
            string bakPath = Path.Combine(BackupsDir, fileName);
            if (!File.Exists(bakPath))
            {
                MessageBox.Show("Backup file no longer exists:\n" + bakPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ReloadBackupList();
                return;
            }

            try
            {
                string content = File.ReadAllText(bakPath, Utf8NoBom);
                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show(
                        "The selected backup file is empty or contains only whitespace.\n" +
                        "Restore aborted to prevent overwriting the system hosts file with blank content.",
                        "Invalid Backup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                WriteHostsWithPipeline(content, "backup: " + fileName, confirmAction: true, showPopup: true);
            }
            catch (UnauthorizedAccessException) { HandleUnauthorized(); }
            catch (IOException ex) { HandleIOError(ex); }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnFlushDns_Click(object sender, EventArgs e)
        {
            bool ok = HostsSystemHelper.FlushDnsCache();
            SetFooter(ok ? "DNS resolver cache flushed successfully." : "Failed to flush DNS resolver cache.");
            if (!ok)
                MessageBox.Show("Could not flush DNS resolver cache.", "DNS Flush", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnToggleReadOnly_Click(object sender, EventArgs e)
        {
            if (!File.Exists(HostsPath)) return;

            try
            {
                var attrs = File.GetAttributes(HostsPath);
                bool isReadOnly = (attrs & FileAttributes.ReadOnly) != 0;
                File.SetAttributes(HostsPath, isReadOnly ? (attrs & ~FileAttributes.ReadOnly) : (attrs | FileAttributes.ReadOnly));
                LoadHostsFile();
                SetFooter(isReadOnly ? "Read-Only attribute removed from hosts." : "Read-Only protection enabled on hosts.");
            }
            catch (UnauthorizedAccessException) { HandleUnauthorized(); }
            catch (IOException ex) { HandleIOError(ex); }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnOpenHostsFolder_Click(object sender, EventArgs e)
        {
            string dir = Path.GetDirectoryName(HostsPath);
            if (Directory.Exists(dir))
                Process.Start("explorer.exe", dir);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadBackupList();
            LoadHostsFile();
            RefreshDohStatus();
        }

        private void btnHealthCheck_Click(object sender, EventArgs e)
        {
            string content = File.Exists(HostsPath) ? File.ReadAllText(HostsPath, Utf8NoBom) : string.Empty;
            string report = HostsSystemHelper.AnalyzeHostsHealth(content, out int suspicious, out int dupes);
            SetFooter($"Health Check: {suspicious} custom/suspicious redirect(s), {dupes} duplicate(s).");
            MessageBox.Show(
                report,
                "Hosts Health Check",
                MessageBoxButtons.OK,
                suspicious > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private void btnCleanDupes_Click(object sender, EventArgs e)
        {
            if (!File.Exists(HostsPath)) return;

            string current = File.ReadAllText(HostsPath, Utf8NoBom);
            string cleaned = HostsSystemHelper.CleanDuplicateEntries(current, out int removedCount);
            if (removedCount == 0)
            {
                SetFooter("No duplicate entries found in hosts.");
                MessageBox.Show("No duplicate entries found in the hosts file.", "Clean Duplicates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (WriteHostsWithPipeline(cleaned, $"removing {removedCount} duplicate(s)", confirmAction: false, showPopup: false))
                SetFooter($"Removed {removedCount} duplicate entry(s) and flushed DNS cache.");
        }

        private void txtHostsSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnHostsFindNext.PerformClick();
            }
        }

        private void btnHostsFindNext_Click(object sender, EventArgs e)
        {
            string query = txtHostsSearch.Text;
            if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(txtHostsContent.Text)) return;

            int idx = txtHostsContent.Text.IndexOf(query, _hostsSearchIndex, StringComparison.OrdinalIgnoreCase);
            if (idx < 0 && _hostsSearchIndex > 0)
                idx = txtHostsContent.Text.IndexOf(query, 0, StringComparison.OrdinalIgnoreCase);

            if (idx >= 0)
            {
                txtHostsContent.Focus();
                txtHostsContent.Select(idx, query.Length);
                txtHostsContent.ScrollToCaret();
                _hostsSearchIndex = idx + query.Length;
                SetFooter($"Found \"{query}\" at offset {idx}.");
            }
            else
            {
                _hostsSearchIndex = 0;
                SetFooter($"\"{query}\" not found in hosts.");
            }
        }

        private void cboBackups_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRestoreSelected.Enabled = cboBackups.SelectedItem != null;
        }

        // ─────────────────────────────────────────────
        // PHASE 3 – Domain Blocker & DoH Tab Actions
        // ─────────────────────────────────────────────

        private void txtDomainInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBlockDomain.PerformClick();
            }
        }

        private void btnBlockDomain_Click(object sender, EventArgs e)
        {
            string raw = txtDomainInput.Text;
            if (string.IsNullOrWhiteSpace(raw))
            {
                MessageBox.Show("Enter at least one domain (e.g. facebook.com).", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDomainInput.Focus();
                return;
            }

            var tokens = raw.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var domains = HostsSystemHelper.ParseDomainsFromLines(tokens, chkAutoWww.Checked);
            if (domains.Count == 0)
            {
                MessageBox.Show("No valid domain names found.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApplyDomainAdditions(domains);
            txtDomainInput.Clear();
        }

        private async void btnTestDns_Click(object sender, EventArgs e)
        {
            string target = !string.IsNullOrWhiteSpace(txtDomainInput.Text)
                ? txtDomainInput.Text.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0]
                : (lstBlockedDomains.SelectedItem?.ToString() ?? string.Empty);

            if (string.IsNullOrWhiteSpace(target))
            {
                MessageBox.Show("Enter a domain in the box or select one from the list to test.", "Test DNS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnTestDns.Enabled = false;
            SetFooter("Testing DNS resolution for " + target.Trim() + "...");
            try
            {
                string result = await Task.Run(() => HostsSystemHelper.TestDomainResolution(target));
                SetFooter(result);
                MessageBox.Show(result, "DNS Resolution Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                btnTestDns.Enabled = true;
            }
        }

        private void btnPresets_Click(object sender, EventArgs e)
        {
            presetsMenu.Show(btnPresets, new Point(0, btnPresets.Height));
        }

        private void ApplyPreset(string presetName, string[] rawDomains)
        {
            var confirm = MessageBox.Show(
                $"Block all domains in preset \"{presetName}\"?\n\n" + string.Join(", ", rawDomains),
                "Confirm Preset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var parsed = HostsSystemHelper.ParseDomainsFromLines(rawDomains, chkAutoWww.Checked);
            ApplyDomainAdditions(parsed, presetName);
        }

        private async void mnuPresetCommunity_Click(object sender, EventArgs e)
        {
            const string url = "https://raw.githubusercontent.com/StevenBlack/hosts/master/hosts";
            btnPresets.Enabled = false;
            SetFooter("Downloading StevenBlack community blocklist...");
            try
            {
                var domains = await HostsSystemHelper.DownloadCommunityBlocklistAsync(url, expandWww: false);
                if (domains.Count == 0)
                {
                    MessageBox.Show("No domains were parsed from the community list.", "Community Blocklist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = MessageBox.Show(
                    $"Downloaded {domains.Count:N0} domains from StevenBlack Unified Hosts (Adware + Malware).\n\n" +
                    "Importing a large list may take a few seconds. Proceed?",
                    "Confirm Community Blocklist", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                {
                    SetFooter("Community blocklist import cancelled.");
                    return;
                }

                ApplyDomainAdditions(domains, "StevenBlack");
            }
            catch (Exception ex)
            {
                SetFooter("Failed to download community blocklist.");
                MessageBox.Show("Could not download StevenBlack blocklist:\n\n" + ex.Message, "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnPresets.Enabled = true;
            }
        }

        private void btnImportTxt_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Import Domain List (.txt)";
                dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                dlg.Multiselect = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                ImportTxtFiles(dlg.FileNames);
            }
        }

        private void HandleDroppedTxtFiles(string[] files)
        {
            if (files == null || files.Length == 0) return;

            var txtFiles = files
                .Where(f => File.Exists(f) && string.Equals(Path.GetExtension(f), ".txt", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (txtFiles.Length == 0)
            {
                MessageBox.Show("Please drop one or more .txt domain list files.", "Unsupported File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SwitchPage(1);
            this.Activate();
            ImportTxtFiles(txtFiles);
        }

        private void ImportTxtFiles(IEnumerable<string> filePaths)
        {
            try
            {
                var allDomains = new List<string>();
                foreach (string path in filePaths)
                {
                    string text = HostsSystemHelper.ReadTextSmart(path);
                    string[] lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                    allDomains.AddRange(HostsSystemHelper.ParseDomainsFromLines(lines, chkAutoWww.Checked));
                }

                var uniqueDomains = allDomains.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueDomains.Count == 0)
                {
                    MessageBox.Show("No valid domains found in the selected .txt file(s).", "Import .txt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ApplyDomainAdditions(uniqueDomains);
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnExportTxt_Click(object sender, EventArgs e)
        {
            if (lstBlockedDomains.Items.Count == 0) return;

            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Export Blocked Domains";
                dlg.Filter = "Text files (*.txt)|*.txt";
                dlg.FileName = "blocked_domains.txt";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var lines = new List<string>
                    {
                        "# Exported by Hosts File Recovery & Policy Manager on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    };
                    foreach (var item in lstBlockedDomains.Items)
                        lines.Add(item.ToString());

                    File.WriteAllLines(dlg.FileName, lines, Utf8NoBom);
                    SetFooter($"Exported {lstBlockedDomains.Items.Count} domains to {Path.GetFileName(dlg.FileName)}");
                }
                catch (Exception ex) { HandleGeneral(ex); }
            }
        }

        private void btnSelectAllBlocked_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstBlockedDomains.Items.Count; i++)
                lstBlockedDomains.SetSelected(i, true);
        }

        private void btnUnblockSelected_Click(object sender, EventArgs e)
        {
            if (lstBlockedDomains.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select one or more domains to unblock.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var toRemove = lstBlockedDomains.SelectedItems.Cast<object>().Select(x => x.ToString()).ToList();
            ApplyDomainRemovals(toRemove);
        }

        private void btnUnblockAll_Click(object sender, EventArgs e)
        {
            if (lstBlockedDomains.Items.Count == 0) return;

            var confirm = MessageBox.Show(
                $"Remove all {lstBlockedDomains.Items.Count} blocked domain entries from hosts?",
                "Confirm Unblock All", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var toRemove = _allBlockedDomains.ToList();
            ApplyDomainRemovals(toRemove);
        }

        private void RefreshSafeSearchButton(string hostsContent)
        {
            bool enabled = HostsSystemHelper.IsSafeSearchEnabled(hostsContent);
            btnToggleSafeSearch.Text = enabled ? "Disable SafeSearch" : "Enable SafeSearch";
            btnToggleSafeSearch.BackColor = enabled ? Color.FromArgb(180, 83, 9) : Color.FromArgb(15, 118, 110);
        }

        private async void btnToggleSafeSearch_Click(object sender, EventArgs e)
        {
            string current = File.Exists(HostsPath) ? File.ReadAllText(HostsPath, Utf8NoBom) : DefaultHostsContent();
            bool currentlyEnabled = HostsSystemHelper.IsSafeSearchEnabled(current);
            bool targetState = !currentlyEnabled;

            btnToggleSafeSearch.Enabled = false;
            SetFooter(targetState ? "Resolving SafeSearch endpoints (Google & Bing)..." : "Removing SafeSearch entries...");
            try
            {
                string updated = await Task.Run(() => HostsSystemHelper.SetSafeSearchEnabled(current, targetState));
                if (WriteHostsWithPipeline(updated, targetState ? "enabling SafeSearch" : "disabling SafeSearch", confirmAction: false, showPopup: false))
                {
                    string dohHint = targetState && HostsSystemHelper.GetDisabledDohPolicyCount() == 0
                        ? " (Tip: click 'Disable Browser DoH' so browsers enforce SafeSearch)"
                        : string.Empty;
                    SetFooter((targetState ? "SafeSearch enabled for Google & Bing." : "SafeSearch disabled.") + dohHint);
                }
            }
            finally
            {
                btnToggleSafeSearch.Enabled = true;
            }
        }

        private void btnEnforceDohOff_Click(object sender, EventArgs e)
        {
            try
            {
                HostsSystemHelper.SetBrowserDohDisabled(true);
                RefreshDohStatus();
                SetFooter("Disabled DNS-over-HTTPS policies for Chrome, Edge, CocCoc, Brave, and Firefox.");
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnResetDoh_Click(object sender, EventArgs e)
        {
            try
            {
                HostsSystemHelper.ResetAllBrowserPolicies();
                RefreshDohStatus();
                SetFooter("Cleared browser DoH and URLBlocklist policy overrides.");
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void ApplyDomainAdditions(List<string> domains, string categoryTag = null)
        {
            string current = File.Exists(HostsPath) ? File.ReadAllText(HostsPath, Utf8NoBom) : DefaultHostsContent();
            string updated = HostsSystemHelper.AddBlockedDomains(current, domains, out int addedCount, chkIncludeIpv6.Checked, categoryTag);

            if (addedCount == 0)
            {
                SetFooter("All specified domains are already blocked.");
                MessageBox.Show("All specified domains are already present in the hosts file.", "No Changes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (WriteHostsWithPipeline(updated, $"blocking {addedCount} domain(s)", confirmAction: false, showPopup: false))
            {
                string dohHint = HostsSystemHelper.GetDisabledDohPolicyCount() == 0
                    ? " (Tip: click 'Disable Browser DoH' if browsers still bypass hosts)"
                    : string.Empty;
                SetFooter($"Blocked {addedCount} new domain(s) and flushed DNS cache.{dohHint}");
            }
        }

        private void ApplyDomainRemovals(List<string> domainsToRemove)
        {
            if (!File.Exists(HostsPath)) return;

            string current = File.ReadAllText(HostsPath, Utf8NoBom);
            string updated = HostsSystemHelper.RemoveBlockedDomains(current, domainsToRemove, out int removedCount);

            if (removedCount == 0) return;

            if (WriteHostsWithPipeline(updated, $"unblocking {removedCount} entry(s)", confirmAction: false, showPopup: false))
                SetFooter($"Unblocked {removedCount} entry(s) and flushed DNS cache.");
        }

        // ─────────────────────────────────────────────
        // PHASE 4 – Backup Manager Tab Actions
        // ─────────────────────────────────────────────

        private void lvBackups_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasSelection = lvBackups.SelectedItems.Count > 0;
            btnMgrRestore.Enabled = hasSelection;
            btnMgrCompare.Enabled = hasSelection;
            btnMgrDelete.Enabled = hasSelection;

            lblPreviewHeader.Text = "Backup Preview";
            if (!hasSelection)
            {
                txtBackupPreview.Text = string.Empty;
                return;
            }

            string path = lvBackups.SelectedItems[0].Tag as string;
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                try { txtBackupPreview.Text = File.ReadAllText(path, Utf8NoBom); }
                catch (Exception ex) { txtBackupPreview.Text = "Unable to read backup: " + ex.Message; }
            }
        }

        private void btnMgrRestore_Click(object sender, EventArgs e)
        {
            if (lvBackups.SelectedItems.Count == 0) return;
            RestoreFromBackupFileName(lvBackups.SelectedItems[0].Text);
        }

        private void btnMgrCompare_Click(object sender, EventArgs e)
        {
            if (lvBackups.SelectedItems.Count == 0) return;

            string name = lvBackups.SelectedItems[0].Text;
            string path = lvBackups.SelectedItems[0].Tag as string;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            try
            {
                string backupContent = File.ReadAllText(path, Utf8NoBom);
                string currentContent = File.Exists(HostsPath) ? File.ReadAllText(HostsPath, Utf8NoBom) : string.Empty;
                string diff = HostsSystemHelper.BuildHostsDiffSummary(currentContent, backupContent);

                txtBackupPreview.Text = diff;
                lblPreviewHeader.Text = $"Diff: {name} vs. current hosts";
                SetFooter($"Compared {name} with current hosts.");
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnMgrDelete_Click(object sender, EventArgs e)
        {
            if (lvBackups.SelectedItems.Count == 0) return;

            string name = lvBackups.SelectedItems[0].Text;
            string path = lvBackups.SelectedItems[0].Tag as string;

            var confirm = MessageBox.Show(
                $"Delete backup file \"{name}\" permanently?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    File.Delete(path);
                ReloadBackupList();
                SetFooter("Deleted backup: " + name);
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnMgrOpenFolder_Click(object sender, EventArgs e)
        {
            EnsureBackupsDirSecured();
            Process.Start("explorer.exe", BackupsDir);
        }

        // ─────────────────────────────────────────────
        // PHASE 4B – App / Game Blocker Actions
        // ─────────────────────────────────────────────

        private void ReloadAppBlockerLists()
        {
            var blockedExes = AppBlockerHelper.GetBlockedExesIfeo();
            lstBlockedExes.BeginUpdate();
            lstBlockedExes.Items.Clear();
            foreach (string exe in blockedExes)
                lstBlockedExes.Items.Add(exe);
            lstBlockedExes.EndUpdate();

            lblBlockedExesHeader.Text = $"Blocked executables (IFEO) ({blockedExes.Count}):";
            btnUnblockExe.Enabled = blockedExes.Count > 0;
            btnUnblockAllExes.Enabled = blockedExes.Count > 0;

            var folders = AppBlockerHelper.LoadBlockedFolders();
            lstBlockedFolders.BeginUpdate();
            lstBlockedFolders.Items.Clear();
            foreach (string folder in folders)
                lstBlockedFolders.Items.Add(folder);
            lstBlockedFolders.EndUpdate();
            btnRemoveGameFolder.Enabled = folders.Count > 0;
        }

        private void txtExeName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBlockExe.PerformClick();
            }
        }

        private void btnBrowseExe_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select Game or Application Executable";
                dlg.Filter = "Executables (*.exe)|*.exe";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                txtExeName.Text = Path.GetFileName(dlg.FileName);
            }
        }

        private void btnBlockExe_Click(object sender, EventArgs e)
        {
            string normalized = AppBlockerHelper.NormalizeExeName(txtExeName.Text);
            if (normalized == null)
            {
                MessageBox.Show("Enter a valid .exe filename (e.g. gta_sa.exe).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                AppBlockerHelper.BlockExeIfeo(normalized);
                txtExeName.Clear();
                ReloadAppBlockerLists();
                SetFooter($"Blocked {normalized} system-wide via IFEO.");
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnUnblockExe_Click(object sender, EventArgs e)
        {
            if (lstBlockedExes.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select one or more executables to unblock.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var items = lstBlockedExes.SelectedItems.Cast<object>().Select(x => x.ToString()).ToList();
            foreach (string exe in items)
                AppBlockerHelper.UnblockExeIfeo(exe);

            ReloadAppBlockerLists();
            SetFooter($"Unblocked {items.Count} executable(s).");
        }

        private void btnUnblockAllExes_Click(object sender, EventArgs e)
        {
            if (lstBlockedExes.Items.Count == 0) return;

            var confirm = MessageBox.Show(
                $"Unblock all {lstBlockedExes.Items.Count} executables?",
                "Confirm Unblock All", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var items = lstBlockedExes.Items.Cast<object>().Select(x => x.ToString()).ToList();
            foreach (string exe in items)
                AppBlockerHelper.UnblockExeIfeo(exe);

            ReloadAppBlockerLists();
            SetFooter("Unblocked all executables.");
        }

        private void btnAddGameFolder_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select a game folder to block all executables inside it";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                var folders = AppBlockerHelper.LoadBlockedFolders();
                if (!folders.Contains(dlg.SelectedPath, StringComparer.OrdinalIgnoreCase))
                {
                    folders.Add(dlg.SelectedPath);
                    EnsureBackupsDirSecured();
                    AppBlockerHelper.SaveBlockedFolders(folders);
                    ReloadAppBlockerLists();
                    SetFooter("Added blocked game folder: " + dlg.SelectedPath);
                }
            }
        }

        private void btnRemoveGameFolder_Click(object sender, EventArgs e)
        {
            if (lstBlockedFolders.SelectedItem == null) return;
            string selected = lstBlockedFolders.SelectedItem.ToString();

            var folders = AppBlockerHelper.LoadBlockedFolders()
                .Where(f => !string.Equals(f, selected, StringComparison.OrdinalIgnoreCase))
                .ToList();
            AppBlockerHelper.SaveBlockedFolders(folders);
            ReloadAppBlockerLists();
            SetFooter("Removed game folder: " + selected);
        }

        private void chkFolderWatcher_CheckedChanged(object sender, EventArgs e)
        {
            tmrFolderWatcher.Enabled = chkFolderWatcher.Checked;
            if (chkFolderWatcher.Checked)
            {
                int killed = AppBlockerHelper.KillProcessesInBlockedFolders(AppBlockerHelper.LoadBlockedFolders());
                SetFooter(killed > 0
                    ? $"Folder Watcher active — terminated {killed} running game process(es)."
                    : "Folder Watcher active (monitoring blocked game folders every 1.5s).");
            }
            else
            {
                SetFooter("Folder Watcher paused.");
            }
        }

        private void tmrFolderWatcher_Tick(object sender, EventArgs e)
        {
            var folders = AppBlockerHelper.LoadBlockedFolders();
            if (folders.Count == 0) return;

            int killed = AppBlockerHelper.KillProcessesInBlockedFolders(folders);
            if (killed > 0)
                SetFooter($"Folder Watcher terminated {killed} blocked process(es).");
        }

        // ─────────────────────────────────────────────
        // PHASE 5 – Safe Write Pipeline & Error Handling
        // ─────────────────────────────────────────────

        /// <summary>Tự động lưu snapshot nội dung hosts hiện tại trước khi ghi đè.</summary>
        private static void AutoSnapshotCurrentHostsFile()
        {
            try
            {
                string current = File.ReadAllText(HostsPath, Utf8NoBom);
                if (string.IsNullOrWhiteSpace(current)) return;

                EnsureBackupsDirSecured();
                string fileName = "autosave_before_restore_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".bak";
                File.WriteAllText(Path.Combine(BackupsDir, fileName), current, Utf8NoBom);
                PruneOldAutosaves(25);
            }
            catch
            {
                // Backup tự động là tính năng phụ trợ — không chặn luồng chính nếu lỗi.
            }
        }

        private static void PruneOldAutosaves(int keepCount)
        {
            try
            {
                var autosaves = new DirectoryInfo(BackupsDir).GetFiles("autosave_before_restore_*.bak");
                if (autosaves.Length <= keepCount) return;

                Array.Sort(autosaves, (a, b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
                for (int i = keepCount; i < autosaves.Length; i++)
                {
                    try { autosaves[i].Delete(); } catch { }
                }
            }
            catch { }
        }

        /// <summary>Safe write pipeline: auto-snapshot → strip Read-Only → atomic write → re-lock → flush DNS.</summary>
        private bool WriteHostsWithPipeline(string newContent, string sourceLabel, bool confirmAction, bool showPopup)
        {
            if (confirmAction)
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to restore the hosts file from {sourceLabel}?",
                    "Confirm Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return false;
            }

            bool wasReadOnly = false;
            try
            {
                string dir = Path.GetDirectoryName(HostsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                if (File.Exists(HostsPath))
                {
                    var attrs = File.GetAttributes(HostsPath);
                    wasReadOnly = (attrs & FileAttributes.ReadOnly) != 0;
                    if (wasReadOnly)
                        File.SetAttributes(HostsPath, attrs & ~FileAttributes.ReadOnly);

                    AutoSnapshotCurrentHostsFile();
                }

                AtomicWriteAllText(HostsPath, newContent, Utf8NoBom);

                File.SetAttributes(HostsPath,
                    File.GetAttributes(HostsPath) | FileAttributes.ReadOnly);

                HostsSystemHelper.FlushDnsCache();
                NetworkRepairHelper.LogActivity("Updated hosts (" + sourceLabel + ")");

                ReloadBackupList();
                LoadHostsFile();
                RefreshActivityLog();

                if (showPopup)
                {
                    MessageBox.Show("Hosts file updated successfully! DNS cache has been flushed.",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                TryRestoreReadOnly(wasReadOnly);
                HandleUnauthorized();
            }
            catch (IOException ex)
            {
                TryRestoreReadOnly(wasReadOnly);
                HandleIOError(ex);
            }
            catch (Exception ex)
            {
                TryRestoreReadOnly(wasReadOnly);
                HandleGeneral(ex);
            }
            return false;
        }

        private static void TryRestoreReadOnly(bool shouldRestore)
        {
            if (!shouldRestore || !File.Exists(HostsPath)) return;
            try
            {
                File.SetAttributes(HostsPath,
                    File.GetAttributes(HostsPath) | FileAttributes.ReadOnly);
            }
            catch { }
        }

        private static void HandleUnauthorized()
        {
            MessageBox.Show(
                "The file is locked by another application (e.g. Antivirus or Notepad).\n" +
                "Close that application and try again.",
                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void HandleIOError(IOException ex)
        {
            MessageBox.Show(
                "The disk is full or a hardware error prevented the file from being written.\n\nDetails: " + ex.Message,
                "I/O Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void HandleGeneral(Exception ex)
        {
            MessageBox.Show(
                "An unexpected error occurred:\n\n" + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnLanguage_Click(object sender, EventArgs e)
        {
            langMenu.Show(btnLanguage, new Point(0, btnLanguage.Height));
        }

        private void SetLanguage(string lang)
        {
            if (_currentLang == lang) return;
            _currentLang = lang;
            ApplyLanguage(lang);
        }

        private void ApplyLanguage(string lang)
        {
            bool vi = lang == "vi";
            btnNavHosts.Text = vi ? "Hosts & Khôi phục" : "Hosts & Recovery";
            btnNavBlocker.Text = vi ? "Chặn Tên Miền" : "Domain Blocker";
            btnNavApps.Text = vi ? "Chặn Game / App" : "App / Game Blocker";
            btnNavBackups.Text = vi ? "Quản lý Backup" : "Backup Manager";
            btnNavRepair.Text = vi ? "Sửa Mạng & Cài đặt" : "Network Repair";

            btnLanguage.Text = vi ? "Ngôn ngữ: Tiếng Việt ▼" : "Language: English ▼";
            btnCheckUpdates.Text = vi ? "Kiểm tra Cập nhật" : "Check for Updates";
            btnToggleTheme.Text = vi
                ? (_isDarkMode ? "Chế độ Sáng" : "Chế độ Tối")
                : (_isDarkMode ? "Light Mode" : "Dark Mode");
            btnHideToTray.Text = vi ? "Thu gọn xuống Tray" : "Hide to System Tray";

            // Page 1
            chkEditMode.Text = vi ? "Sửa tay" : "Edit Mode";
            btnSaveHosts.Text = vi ? "Lưu" : "Save";
            btnBackup.Text = vi ? "Sao lưu" : "Back Up";
            btnRestoreDefault.Text = vi ? "Khôi phục gốc" : "Restore Default";
            btnFlushDns.Text = vi ? "Xóa DNS" : "Flush DNS";
            bool isRo = File.Exists(HostsPath) && (File.GetAttributes(HostsPath) & FileAttributes.ReadOnly) != 0;
            btnToggleReadOnly.Text = vi
                ? (isRo ? "Mở khóa Hosts" : "Khóa Hosts")
                : (isRo ? "Unlock Hosts" : "Lock Hosts");
            btnHealthCheck.Text = vi ? "Kiểm tra" : "Health Check";
            btnCleanDupes.Text = vi ? "Xóa trùng" : "Clean Dupes";
            btnOpenHostsFolder.Text = vi ? "Thư mục" : "Folder";
            btnRefresh.Text = vi ? "Làm mới" : "Refresh";
            lblSearchHosts.Text = vi ? "Tìm (Ctrl+F):" : "Find (Ctrl+F):";
            btnHostsFindNext.Text = vi ? "Tìm tiếp" : "Find Next";
            lblBackupList.Text = vi ? "Khôi phục nhanh:" : "Quick Restore:";
            btnRestoreSelected.Text = vi ? "Khôi phục bản chọn" : "Restore Selected";

            // Page 2
            lblDomainInput.Text = vi ? "Chặn tên miền (vd: facebook.com, tiktok.com):" : "Block domain(s) (e.g. facebook.com, tiktok.com):";
            btnBlockDomain.Text = vi ? "Chặn" : "Block";
            btnTestDns.Text = vi ? "Test DNS" : "Test DNS";
            btnPresets.Text = vi ? "Gói sẵn ▼" : "Presets ▼";
            btnImportTxt.Text = vi ? "Nhập .txt" : "Import .txt";
            btnExportTxt.Text = vi ? "Xuất .txt" : "Export .txt";
            lblFilter.Text = vi ? "Lọc:" : "Filter:";
            btnSelectAllBlocked.Text = vi ? "Chọn hết" : "Select All";
            btnUnblockSelected.Text = vi ? "Bỏ chọn" : "Unblock Selected";
            btnUnblockAll.Text = vi ? "Bỏ hết" : "Unblock All";
            lblDohTitle.Text = vi ? "Chính sách DoH & URLBlocklist Trình duyệt" : "Browser DNS-over-HTTPS (DoH) & URLBlocklist Policy";
            btnEnforceDohOff.Text = vi ? "Tắt DoH Trình duyệt" : "Disable Browser DoH";
            btnResetDoh.Text = vi ? "Gỡ Policy" : "Reset Policies";

            // Page 3
            btnMgrBackupNow.Text = vi ? "Tạo Backup" : "Create Backup";
            btnMgrRestore.Text = vi ? "Khôi phục" : "Restore Selected";
            btnMgrCompare.Text = vi ? "So sánh hiện tại" : "Compare with Current";
            btnMgrDelete.Text = vi ? "Xóa bản chọn" : "Delete Selected";
            btnMgrOpenFolder.Text = vi ? "Mở Thư mục" : "Open Folder";
            lblPreviewHeader.Text = vi ? "Xem trước bản sao lưu" : "Backup Preview";

            // Page 4
            lblExeInput.Text = vi ? "Chặn game offline / file .exe toàn hệ thống (IFEO — chạy cả khi tắt app):" : "Block offline game or app .exe system-wide (IFEO — works even when Hosts Guard is closed):";
            btnBrowseExe.Text = vi ? "Chọn .exe..." : "Browse .exe...";
            btnBlockExe.Text = vi ? "Chặn .exe" : "Block .exe";
            btnUnblockExe.Text = vi ? "Bỏ chọn" : "Unblock Selected";
            btnUnblockAllExes.Text = vi ? "Bỏ hết" : "Unblock All";
            lblBlockedFoldersHeader.Text = vi ? "Thư mục game bị chặn (chặn mọi .exe trong thư mục khi bật Tray Watcher):" : "Blocked game folders (blocks renamed .exe inside folder while Tray Watcher is enabled):";
            btnAddGameFolder.Text = vi ? "Thêm Thư mục..." : "Add Game Folder...";
            btnRemoveGameFolder.Text = vi ? "Gỡ Thư mục" : "Remove Folder";
            chkFolderWatcher.Text = vi ? "Bật Giám sát Thư mục (tự đóng game khi chạy)" : "Enable Folder Watcher (auto-close games in Tray)";

            // Page 5
            lblRepairTitle.Text = vi ? "Sửa chữa Mạng & Hệ thống (chọn mục cần đặt lại):" : "Basic Network & System Repair Actions (select items to reset):";
            chkRepairProxy.Text = vi ? "Reset Proxy (IE / WinHTTP)" : "Reset Proxy (IE / WinHTTP)";
            chkRepairWinsock.Text = vi ? "Reset Winsock" : "Reset Winsock";
            chkRepairTcpIp.Text = vi ? "Reset TCP/IP" : "Reset TCP/IP";
            btnRunRepairs.Text = vi ? "Chạy Sửa chữa" : "Run Selected Repairs";
            lblLogHeader.Text = vi ? "Nhật ký Hoạt động (mới nhất lên đầu):" : "Activity Log (newest first):";
            btnRefreshLog.Text = vi ? "Làm mới Log" : "Refresh Log";
            chkRememberUi.Text = vi ? "Nhớ kích thước cửa sổ, Dark Mode & Ngôn ngữ" : "Remember window size & Dark Mode on next startup";
            btnCleanUninstall.Text = vi ? "Gỡ sạch (Reset hết)" : "Clean Uninstall (Reset All)";

            SwitchPage(_currentPageIndex);
            ApplyTooltips(vi);
            SetFooter(vi ? "Đã chuyển sang Tiếng Việt." : "Switched language to English.");
        }

        private void ApplyTooltips(bool vi)
        {
            toolTip.SetToolTip(btnNavHosts, vi ? "Xem, sửa, sao lưu và khôi phục file hosts Windows" : "View, edit, back up, and restore the Windows hosts file");
            toolTip.SetToolTip(btnNavBlocker, vi ? "Chặn/bỏ chặn tên miền, nhập/xuất .txt và tắt DoH trình duyệt" : "Block/unblock domains, import/export .txt lists, and manage browser DoH");
            toolTip.SetToolTip(btnNavApps, vi ? "Chặn game offline và file .exe qua IFEO hoặc giám sát thư mục" : "Block offline games and .exe apps via IFEO or folder watcher");
            toolTip.SetToolTip(btnNavBackups, vi ? "Quản lý các bản sao lưu .bak trong %ProgramData%" : "Manage saved .bak snapshots in %ProgramData%");
            toolTip.SetToolTip(btnNavRepair, vi ? "Reset Proxy, Winsock, TCP/IP, xem nhật ký hoặc gỡ sạch ứng dụng" : "Reset Proxy, Winsock, TCP/IP, view activity log, or clean uninstall");

            toolTip.SetToolTip(btnLanguage, vi ? "Đổi ngôn ngữ giao diện giữa English và Tiếng Việt" : "Switch interface language between English and Tiếng Việt");
            toolTip.SetToolTip(btnCheckUpdates, vi ? "Kiểm tra bản cập nhật mới trên GitHub Releases" : "Check GitHub Releases for a newer version of Hosts Guard");
            toolTip.SetToolTip(btnToggleTheme, vi ? "Chuyển đổi giữa giao diện Sáng và Tối" : "Switch between Light and Dark mode");
            toolTip.SetToolTip(btnHideToTray, vi ? "Thu gọn Hosts Guard xuống khay hệ thống (Phím tắt: Ctrl+Alt+Shift+H)" : "Minimize Hosts Guard to the system tray (Global Hotkey: Ctrl+Alt+Shift+H)");

            toolTip.SetToolTip(chkEditMode, vi ? "Mở khóa khung soạn thảo để sửa tay file hosts" : "Unlock the editor below to manually edit the hosts file");
            toolTip.SetToolTip(btnSaveHosts, vi ? "Lưu an toàn nội dung đã sửa vào hosts và xóa cache DNS (Ctrl+S)" : "Atomically save manual edits to hosts and flush DNS cache (Ctrl+S)");
            toolTip.SetToolTip(btnBackup, vi ? "Tạo bản sao lưu có dấu thời gian trong %ProgramData%" : "Create a timestamped backup snapshot in secured %ProgramData%");
            toolTip.SetToolTip(btnRestoreDefault, vi ? "Khôi phục file hosts mặc định của Windows (tự sao lưu bản cũ trước)" : "Restore Windows default hosts (auto-snapshots current file first)");
            toolTip.SetToolTip(btnFlushDns, vi ? "Xóa ngay bộ nhớ đệm DNS của Windows (DnsFlushResolverCache)" : "Flush Windows DNS resolver cache immediately (DnsFlushResolverCache)");
            toolTip.SetToolTip(btnToggleReadOnly, vi ? "Bật/tắt thuộc tính Chỉ đọc (Read-Only) cho file hosts" : "Toggle Read-Only protection attribute on the hosts file");
            toolTip.SetToolTip(btnHealthCheck, vi ? "Quét file hosts tìm dòng chuyển hướng IP lạ, dòng trùng hoặc lỗi cú pháp" : "Scan hosts for suspicious custom IP redirects, duplicates, and malformed lines");
            toolTip.SetToolTip(btnCleanDupes, vi ? "Xóa các dòng hosts bị trùng lặp nhưng vẫn giữ nguyên chú thích" : "Remove duplicate hosts entries while preserving comments");
            toolTip.SetToolTip(txtHostsSearch, vi ? "Tìm chữ trong file hosts (Ctrl+F, nhấn Enter để tìm tiếp)" : "Search text inside the hosts file (Ctrl+F, press Enter for next match)");
            toolTip.SetToolTip(btnHostsFindNext, vi ? "Tìm vị trí khớp tiếp theo" : "Find next match");
            toolTip.SetToolTip(btnOpenHostsFolder, vi ? "Mở thư mục C:\\Windows\\System32\\drivers\\etc trong Explorer" : "Open C:\\Windows\\System32\\drivers\\etc in Explorer");
            toolTip.SetToolTip(btnRefresh, vi ? "Tải lại file hosts, danh sách backup và trạng thái DoH (F5)" : "Reload hosts file, backup list, and browser policy status (F5)");
            toolTip.SetToolTip(cboBackups, vi ? "Chọn bản sao lưu muốn khôi phục" : "Select a backup snapshot to restore");
            toolTip.SetToolTip(btnRestoreSelected, vi ? "Khôi phục hosts từ bản sao lưu đã chọn" : "Restore hosts from the selected backup (auto-snapshots current file first)");

            toolTip.SetToolTip(txtDomainInput, vi ? "Nhập tên miền (cách nhau bằng dấu phẩy hoặc ;) rồi nhấn Enter" : "Enter one or more domains separated by commas or semicolons, then press Enter");
            toolTip.SetToolTip(chkAutoWww, vi ? "Tự động chặn kèm biến thể www.<tên_miền>" : "Automatically include www.<domain> when blocking root domains");
            toolTip.SetToolTip(chkIncludeIpv6, vi ? "Chặn thêm địa chỉ IPv6 (:: <tên_miền>) cho mạng có IPv6" : "Also add IPv6 sinkhole (:: <domain>) for networks with IPv6 enabled");
            toolTip.SetToolTip(btnBlockDomain, vi ? "Thêm dòng chặn 0.0.0.0 cho tên miền vừa nhập và xóa cache DNS" : "Add 0.0.0.0 entries for the entered domain(s) and flush DNS");
            toolTip.SetToolTip(btnTestDns, vi ? "Kiểm tra Windows hiện tại phân giải tên miền ra 0.0.0.0 hay IP thật" : "Test how Windows currently resolves the entered or selected domain");
            toolTip.SetToolTip(btnPresets, vi ? "Chặn nhanh theo nhóm (Mạng xã hội, Video, Chat, Game, StevenBlack)" : "Quickly block common categories (Social Media, Video, Chat, Gaming)");
            toolTip.SetToolTip(txtBlockFilter, vi ? "Lọc nhanh danh sách tên miền đang chặn" : "Filter the blocked domains list in real time");
            toolTip.SetToolTip(btnImportTxt, vi ? "Nhập danh sách tên miền từ file .txt (hỗ trợ # comment, UTF-8/ANSI)" : "Import domains from .txt file(s) (# comments supported, UTF-8 or ANSI)");
            toolTip.SetToolTip(btnExportTxt, vi ? "Xuất danh sách tên miền đang chặn ra file .txt" : "Export currently blocked domains to a .txt file");
            toolTip.SetToolTip(lstBlockedDomains, vi ? "Chọn các tên miền cần bỏ chặn (giữ Ctrl/Shift để chọn nhiều)" : "Select domains to unblock (Ctrl/Shift for multi-select)");
            toolTip.SetToolTip(btnSelectAllBlocked, vi ? "Chọn toàn bộ tên miền trong danh sách" : "Select all blocked domains in the list");
            toolTip.SetToolTip(btnUnblockSelected, vi ? "Xóa các tên miền đã chọn khỏi file hosts và xóa cache DNS" : "Remove selected domains from hosts and flush DNS");
            toolTip.SetToolTip(btnUnblockAll, vi ? "Xóa toàn bộ tên miền đang chặn khỏi file hosts" : "Remove all blocked domain entries from hosts");
            toolTip.SetToolTip(btnToggleSafeSearch, vi ? "Bật hoặc tắt ép SafeSearch cho Google và Bing qua file hosts" : "Enforce or disable SafeSearch for Google & Bing via hosts");
            toolTip.SetToolTip(btnEnforceDohOff, vi ? "Tắt DNS-over-HTTPS trên Chrome, Edge, Cốc Cốc, Brave, Firefox để hosts có hiệu lực" : "Disable DNS-over-HTTPS in Chrome, Edge, CocCoc, Brave & Firefox so hosts is respected");
            toolTip.SetToolTip(btnResetDoh, vi ? "Gỡ bỏ các thiết lập DoH và URLBlocklist khỏi trình duyệt" : "Remove DoH and URLBlocklist policy overrides from supported browsers");

            toolTip.SetToolTip(btnMgrBackupNow, vi ? "Tạo ngay một bản sao lưu mới của file hosts hiện tại" : "Create a new timestamped backup of the current hosts file");
            toolTip.SetToolTip(btnMgrRestore, vi ? "Khôi phục file hosts từ bản sao lưu đang chọn" : "Restore hosts from the selected backup file");
            toolTip.SetToolTip(btnMgrCompare, vi ? "So sánh sự khác biệt giữa bản sao lưu này và file hosts hiện tại" : "Compare the selected backup against the current hosts file");
            toolTip.SetToolTip(btnMgrDelete, vi ? "Xóa vĩnh viễn bản sao lưu đang chọn" : "Permanently delete the selected backup file");
            toolTip.SetToolTip(btnMgrOpenFolder, vi ? "Mở thư mục %ProgramData%\\HostsFileRecoveryTool\\Backups trong Explorer" : "Open %ProgramData%\\HostsFileRecoveryTool\\Backups in Explorer");

            toolTip.SetToolTip(txtExeName, vi ? "Nhập tên file .exe (vd: gta_sa.exe) hoặc bấm Chọn .exe..." : "Enter an executable name (e.g. gta_sa.exe) or browse for it");
            toolTip.SetToolTip(btnBrowseExe, vi ? "Chọn file .exe game hoặc ứng dụng muốn chặn" : "Pick an .exe game or application to block");
            toolTip.SetToolTip(btnBlockExe, vi ? "Chặn file .exe toàn hệ thống qua Windows IFEO (không cần mở app)" : "Block the .exe system-wide using Windows IFEO (no background process needed)");
            toolTip.SetToolTip(btnUnblockExe, vi ? "Gỡ chặn IFEO cho các file .exe đã chọn" : "Remove IFEO block for selected .exe entries");
            toolTip.SetToolTip(btnUnblockAllExes, vi ? "Gỡ toàn bộ danh sách chặn .exe do Hosts Guard tạo" : "Remove all Hosts Guard IFEO blocks");
            toolTip.SetToolTip(btnAddGameFolder, vi ? "Thêm thư mục game để chặn mọi .exe bên trong" : "Add a game folder to block all .exe files inside it");
            toolTip.SetToolTip(btnRemoveGameFolder, vi ? "Gỡ thư mục đang chọn khỏi danh sách giám sát" : "Remove the selected folder from the watcher list");
            toolTip.SetToolTip(chkFolderWatcher, vi ? "Tự động đóng game chạy từ thư mục bị chặn mỗi 1.5 giây khi app đang chạy" : "Continuously monitor and close games launched from blocked folders while running");

            toolTip.SetToolTip(chkRepairProxy, vi ? "Tắt proxy IE/Windows và reset WinHTTP proxy (sửa lỗi adware chiếm proxy)" : "Disable IE/Windows proxy and reset WinHTTP proxy (fixes adware proxy hijacks)");
            toolTip.SetToolTip(chkRepairWinsock, vi ? "Đặt lại danh mục Winsock của Windows (netsh winsock reset)" : "Reset Windows Winsock catalog (netsh winsock reset)");
            toolTip.SetToolTip(chkRepairTcpIp, vi ? "Đặt lại ngăn xếp mạng TCP/IP của Windows (netsh int ip reset)" : "Reset Windows TCP/IP stack (netsh int ip reset)");
            toolTip.SetToolTip(btnRunRepairs, vi ? "Thực thi các tác vụ sửa mạng đã chọn" : "Execute the selected network and policy repair actions");
            toolTip.SetToolTip(btnRefreshLog, vi ? "Tải lại nhật ký hoạt động gần đây" : "Reload recent Hosts Guard activity entries");
            toolTip.SetToolTip(txtActivityLog, vi ? "Nhật ký các lần sửa hosts và sửa mạng lưu trong %ProgramData%" : "Recent hosts and network repair actions stored in %ProgramData%");
            toolTip.SetToolTip(chkRememberUi, vi ? "Tự nhớ kích thước cửa sổ, Chế độ Tối và Ngôn ngữ cho lần mở sau" : "Save window size, Dark Mode, and Language across restarts");
            toolTip.SetToolTip(btnCleanUninstall, vi ? "Khôi phục hosts gốc, gỡ hết IFEO/DoH của Hosts Guard và xóa dữ liệu trong %ProgramData%" : "Restore default hosts, remove all Hosts Guard IFEO/DoH policies, and delete %ProgramData% data");
        }

        private async void btnCheckUpdates_Click(object sender, EventArgs e)
        {
            btnCheckUpdates.Enabled = false;
            mnuTrayCheckUpdates.Enabled = false;
            SetFooter("Checking GitHub Releases for updates...");
            try
            {
                Version current = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                ReleaseAssetInfo release = await UpdateService.CheckForUpdateAsync(current);
                if (release == null)
                {
                    SetFooter($"You are on the latest version (v{current.Major}.{current.Minor}.{current.Build}).");
                    MessageBox.Show(
                        $"You are already running the latest version (v{current.Major}.{current.Minor}.{current.Build}).",
                        "No Updates Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirm = MessageBox.Show(
                    $"A new version is available: {release.TagName} (current: v{current.Major}.{current.Minor}.{current.Build}).\n\n" +
                    "Download, verify SHA-256 checksum, and restart Hosts Guard?",
                    "Update Available", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                {
                    SetFooter("Update cancelled.");
                    return;
                }

                SetFooter($"Downloading and verifying {release.ZipName}...");
                string stagedExe = await UpdateService.DownloadAndStageUpdateAsync(release);

                trayIcon.Visible = false;
                UpdateService.ApplyStagedUpdateAndRestart(stagedExe, Application.ExecutablePath, Program.ReleaseSingleInstanceMutex);
                Application.Exit();
            }
            catch (Exception ex)
            {
                SetFooter("Update check failed.");
                MessageBox.Show("Update failed:\n\n" + ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckUpdates.Enabled = true;
                mnuTrayCheckUpdates.Enabled = true;
            }
        }

        private void RefreshActivityLog()
        {
            txtActivityLog.Text = NetworkRepairHelper.ReadActivityLog();
        }

        private async void btnRunRepairs_Click(object sender, EventArgs e)
        {
            bool doProxy = chkRepairProxy.Checked;
            bool doWinsock = chkRepairWinsock.Checked;
            bool doTcpIp = chkRepairTcpIp.Checked;

            if (!doProxy && !doWinsock && !doTcpIp)
            {
                MessageBox.Show("Select at least one repair action.", "Network Repair", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnRunRepairs.Enabled = false;
            SetFooter("Running selected network repairs...");
            try
            {
                var summary = await Task.Run(() =>
                {
                    var lines = new List<string>();
                    if (doProxy)
                    {
                        NetworkRepairHelper.ResetProxy();
                        lines.Add("• Proxy reset (IE + WinHTTP)");
                    }
                    if (doWinsock)
                    {
                        string res = NetworkRepairHelper.ResetWinsock();
                        lines.Add("• Winsock reset: " + res);
                    }
                    if (doTcpIp)
                    {
                        string res = NetworkRepairHelper.ResetTcpIp();
                        lines.Add("• TCP/IP reset: " + res);
                    }
                    return string.Join(Environment.NewLine, lines);
                });

                NetworkRepairHelper.LogActivity("Network Repair executed");
                RefreshActivityLog();
                SetFooter("Selected repair actions completed.");
                MessageBox.Show("Repair completed:\n\n" + summary, "Network Repair", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleGeneral(ex); }
            finally { btnRunRepairs.Enabled = true; }
        }

        private void btnCleanUninstall_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Clean Uninstall will:\n" +
                "• Restore Windows default hosts file\n" +
                "• Remove all Hosts Guard IFEO game/app blocks\n" +
                "• Clear Browser DoH & URLBlocklist overrides\n" +
                "• Delete all backups, logs, and settings in %ProgramData%\\HostsFileRecoveryTool\n\n" +
                "Proceed?",
                "Confirm Clean Uninstall", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                WriteHostsWithPipeline(DefaultHostsContent(), "clean uninstall", confirmAction: false, showPopup: false);

                foreach (string exe in AppBlockerHelper.GetBlockedExesIfeo())
                    AppBlockerHelper.UnblockExeIfeo(exe);

                HostsSystemHelper.ResetAllBrowserPolicies();
                _skipSaveSettingsOnClose = true;
                NetworkRepairHelper.RemoveAllAppData();

                ReloadBackupList();
                ReloadAppBlockerLists();
                RefreshDohStatus();
                RefreshActivityLog();

                SetFooter("Clean Uninstall completed — all Hosts Guard traces removed.");
                MessageBox.Show(
                    "All Hosts Guard policies, IFEO blocks, backups, and settings have been removed.\n" +
                    "You can now safely delete the .exe file.",
                    "Clean Uninstall Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { HandleGeneral(ex); }
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            _isDarkMode = !_isDarkMode;
            ApplyTheme(_isDarkMode);
        }

        private void ApplyTheme(bool dark)
        {
            Color canvasBg = dark ? Color.FromArgb(13, 17, 23) : Color.FromArgb(243, 245, 248);
            Color cardBg = dark ? Color.FromArgb(22, 27, 34) : Color.White;
            Color textPrimary = dark ? Color.FromArgb(230, 237, 243) : Color.FromArgb(15, 23, 42);
            Color textMuted = dark ? Color.FromArgb(139, 148, 158) : Color.FromArgb(100, 116, 139);
            Color inputBg = dark ? Color.FromArgb(13, 17, 23) : Color.White;

            pnlMain.BackColor = canvasBg;
            pnlPagesHost.BackColor = canvasBg;
            pnlPageHeader.BackColor = cardBg;
            pnlFooter.BackColor = cardBg;
            lblPageTitle.ForeColor = textPrimary;
            lblPageDesc.ForeColor = textMuted;
            lblFooterMsg.ForeColor = textMuted;

            Panel[] cards = { cardHostsToolbar, cardHostsEditor, cardQuickRestore, cardBlockInput, cardBlockedList, cardDohPolicy, cardBackupToolbar, cardBackupList, cardBackupPreview, cardAppInput, cardBlockedExes, cardFolderWatcher, cardRepairActions, cardActivityLog, cardSettingsUninstall };
            foreach (var c in cards)
                c.BackColor = cardBg;

            Label[] labels = { lblBackupList, lblDomainInput, lblBlockedHeader, lblDohTitle, lblPreviewHeader, lblExeInput, lblBlockedExesHeader, lblBlockedFoldersHeader, lblRepairTitle, lblLogHeader };
            foreach (var l in labels)
                l.ForeColor = textPrimary;

            lblSearchHosts.ForeColor = textMuted;
            lblFilter.ForeColor = textMuted;

            Color secBtnBg = dark ? Color.FromArgb(33, 40, 48) : Color.FromArgb(248, 250, 252);
            Color secBtnFg = dark ? Color.FromArgb(230, 237, 243) : Color.FromArgb(30, 41, 59);
            Button[] secBtns =
            {
                btnFlushDns, btnToggleReadOnly, btnHealthCheck, btnCleanDupes, btnOpenHostsFolder, btnRefresh,
                btnHostsFindNext, btnTestDns, btnExportTxt, btnSelectAllBlocked, btnResetDoh,
                btnMgrOpenFolder, btnBrowseExe, btnRemoveGameFolder, btnRefreshLog
            };
            foreach (var b in secBtns)
            {
                b.BackColor = secBtnBg;
                b.ForeColor = secBtnFg;
            }
            if (!chkEditMode.Checked)
            {
                chkEditMode.BackColor = secBtnBg;
                chkEditMode.ForeColor = secBtnFg;
            }

            chkAutoWww.ForeColor = textPrimary;
            chkIncludeIpv6.ForeColor = textPrimary;
            chkFolderWatcher.ForeColor = textPrimary;
            chkRepairProxy.ForeColor = textPrimary;
            chkRepairWinsock.ForeColor = textPrimary;
            chkRepairTcpIp.ForeColor = textPrimary;
            chkRememberUi.ForeColor = textPrimary;

            TextBox[] boxes = { txtHostsContent, txtHostsSearch, txtDomainInput, txtBlockFilter, txtBackupPreview, txtExeName, txtActivityLog };
            foreach (var tb in boxes)
            {
                tb.BackColor = inputBg;
                tb.ForeColor = textPrimary;
            }

            lstBlockedDomains.BackColor = cardBg;
            lstBlockedDomains.ForeColor = textPrimary;
            lstBlockedExes.BackColor = cardBg;
            lstBlockedExes.ForeColor = textPrimary;
            lstBlockedFolders.BackColor = cardBg;
            lstBlockedFolders.ForeColor = textPrimary;
            lvBackups.BackColor = cardBg;
            lvBackups.ForeColor = textPrimary;
            cboBackups.BackColor = inputBg;
            cboBackups.ForeColor = textPrimary;

            btnToggleTheme.Text = dark ? "Light Mode" : "Dark Mode";
            SetFooter(dark ? "Switched to Dark Mode." : "Switched to Light Mode.");
        }

        private void tsbHideToTray_Click(object sender, EventArgs e)
        {
            this.Hide();
            trayIcon.ShowBalloonTip(2000, "Hosts File Recovery", "Running in the system tray. Double-click to reopen.", ToolTipIcon.Info);
        }

        private void mnuTrayOpen_Click(object sender, EventArgs e)
        {
            this.Show();
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void mnuTrayExit_Click(object sender, EventArgs e)
        {
            trayIcon.Visible = false;
            Application.Exit();
        }

        private void SetStatus(string message, bool ok)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = ok ? Color.FromArgb(134, 239, 172) : Color.FromArgb(252, 165, 165);
        }

        private void SetFooter(string message)
        {
            lblFooterMsg.Text = message;
        }

        private static string DefaultHostsContent()
        {
            return
                "# Copyright (c) 1993-2009 Microsoft Corp." + Environment.NewLine +
                "#" + Environment.NewLine +
                "# This is a sample HOSTS file used by Microsoft TCP/IP for Windows." + Environment.NewLine +
                "#" + Environment.NewLine +
                "# This file contains the mappings of IP addresses to host names. Each" + Environment.NewLine +
                "# entry should be kept on an individual line. The IP address should" + Environment.NewLine +
                "# be placed in the first column followed by the corresponding host name." + Environment.NewLine +
                "# The IP address and the host name should be separated by at least one" + Environment.NewLine +
                "# space." + Environment.NewLine +
                "#" + Environment.NewLine +
                "# Additionally, comments (such as these) may be inserted on individual" + Environment.NewLine +
                "# lines or following the machine name denoted by a '#' symbol." + Environment.NewLine +
                "#" + Environment.NewLine +
                "# For example:" + Environment.NewLine +
                "#" + Environment.NewLine +
                "#      102.54.94.97     rhino.acme.com          # source server" + Environment.NewLine +
                "#       38.25.63.10     x.acme.com              # x client host" + Environment.NewLine +
                Environment.NewLine +
                "# localhost name resolution is handled within DNS itself." + Environment.NewLine +
                "#\t127.0.0.1       localhost" + Environment.NewLine +
                "#\t::1             localhost" + Environment.NewLine;
        }
    }
}
