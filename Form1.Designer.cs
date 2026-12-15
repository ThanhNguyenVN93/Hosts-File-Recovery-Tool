using System.Drawing;
using System.Windows.Forms;

namespace frm_hosts_file_recovery
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip = new ToolTip(this.components);

            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblStatus = new Label();

            this.tabMain = new TabControl();
            this.tabHosts = new TabPage();
            this.tabBlocker = new TabPage();
            this.tabBackups = new TabPage();

            // Tab 1: Hosts & Recovery
            this.pnlHostsActions = new FlowLayoutPanel();
            this.chkEditMode = new CheckBox();
            this.btnSaveHosts = new Button();
            this.btnBackup = new Button();
            this.btnRestoreDefault = new Button();
            this.btnFlushDns = new Button();
            this.btnToggleReadOnly = new Button();
            this.btnOpenHostsFolder = new Button();
            this.btnRefresh = new Button();
            this.txtHostsContent = new TextBox();
            this.pnlQuickRestore = new Panel();
            this.lblBackupList = new Label();
            this.cboBackups = new ComboBox();
            this.btnRestoreSelected = new Button();

            // Tab 2: Domain Blocker & DoH
            this.pnlBlockInput = new Panel();
            this.lblDomainInput = new Label();
            this.txtDomainInput = new TextBox();
            this.chkAutoWww = new CheckBox();
            this.btnBlockDomain = new Button();
            this.btnImportTxt = new Button();
            this.btnExportTxt = new Button();
            this.lblBlockedHeader = new Label();
            this.lstBlockedDomains = new ListBox();
            this.pnlBlockActions = new Panel();
            this.btnSelectAllBlocked = new Button();
            this.btnUnblockSelected = new Button();
            this.btnUnblockAll = new Button();
            this.pnlDohBar = new Panel();
            this.lblDohStatus = new Label();
            this.btnEnforceDohOff = new Button();
            this.btnResetDoh = new Button();

            // Tab 3: Backup Manager
            this.pnlBackupMgrActions = new FlowLayoutPanel();
            this.btnMgrBackupNow = new Button();
            this.btnMgrRestore = new Button();
            this.btnMgrDelete = new Button();
            this.btnMgrOpenFolder = new Button();
            this.lvBackups = new ListView();
            this.colBakName = new ColumnHeader();
            this.colBakDate = new ColumnHeader();
            this.colBakSize = new ColumnHeader();
            this.lblPreviewHeader = new Label();
            this.txtBackupPreview = new TextBox();

            // StatusStrip
            this.statusStrip = new StatusStrip();
            this.tslAdmin = new ToolStripStatusLabel();
            this.tslMessage = new ToolStripStatusLabel();
            this.tslPath = new ToolStripStatusLabel();
            this.tsbHideToTray = new ToolStripButton();

            // System Tray
            this.trayMenu = new ContextMenuStrip(this.components);
            this.mnuTrayOpen = new ToolStripMenuItem();
            this.mnuTrayFlushDns = new ToolStripMenuItem();
            this.mnuTrayRestoreDefault = new ToolStripMenuItem();
            this.mnuTrayExit = new ToolStripMenuItem();
            this.trayIcon = new NotifyIcon(this.components);

            this.pnlHeader.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabHosts.SuspendLayout();
            this.pnlHostsActions.SuspendLayout();
            this.pnlQuickRestore.SuspendLayout();
            this.tabBlocker.SuspendLayout();
            this.pnlBlockInput.SuspendLayout();
            this.pnlBlockActions.SuspendLayout();
            this.pnlDohBar.SuspendLayout();
            this.tabBackups.SuspendLayout();
            this.pnlBackupMgrActions.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // ── Header ───────────────────────────────────────────────────────
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.BackColor = Color.FromArgb(24, 34, 48);
            this.pnlHeader.Padding = new Padding(14, 10, 14, 10);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(14, 9);
            this.lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Text = "Hosts File Recovery & Policy Manager";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new Point(15, 36);
            this.lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = Color.FromArgb(176, 194, 212);
            this.lblSubtitle.Text = "Backup, atomic restore, domain blocking, and browser DNS-over-HTTPS policy control";

            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblStatus.Location = new Point(440, 16);
            this.lblStatus.Size = new Size(364, 32);
            this.lblStatus.TextAlign = ContentAlignment.MiddleRight;
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.LightGreen;
            this.lblStatus.Text = "Starting...";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblStatus);

            // ── TabControl ───────────────────────────────────────────────────
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Font = new Font("Segoe UI", 9.5F);
            this.tabMain.Padding = new Point(12, 5);
            this.tabMain.Controls.Add(this.tabHosts);
            this.tabMain.Controls.Add(this.tabBlocker);
            this.tabMain.Controls.Add(this.tabBackups);

            // ═════════════════════════════════════════════════════════════════
            // TAB 1: Hosts & Recovery
            // ═════════════════════════════════════════════════════════════════
            this.tabHosts.Text = "Hosts && Recovery";
            this.tabHosts.BackColor = Color.FromArgb(248, 249, 251);
            this.tabHosts.Padding = new Padding(8);

            this.pnlHostsActions.Dock = DockStyle.Top;
            this.pnlHostsActions.Height = 44;
            this.pnlHostsActions.WrapContents = false;
            this.pnlHostsActions.AutoScroll = true;
            this.pnlHostsActions.Padding = new Padding(0, 4, 0, 4);

            this.chkEditMode.Appearance = Appearance.Button;
            this.chkEditMode.Size = new Size(92, 32);
            this.chkEditMode.Text = "Edit Mode";
            this.chkEditMode.TextAlign = ContentAlignment.MiddleCenter;
            this.chkEditMode.FlatStyle = FlatStyle.Flat;
            this.chkEditMode.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 208);
            this.chkEditMode.BackColor = Color.White;
            this.chkEditMode.Font = new Font("Segoe UI", 9F);
            this.chkEditMode.Margin = new Padding(0, 0, 6, 0);
            this.chkEditMode.CheckedChanged += this.chkEditMode_CheckedChanged;
            this.toolTip.SetToolTip(this.chkEditMode, "Unlock the editor below to manually edit the hosts file");

            StyleButton(this.btnSaveHosts, "Save Changes", 104, Color.FromArgb(22, 130, 76), Color.White);
            this.btnSaveHosts.Enabled = false;
            this.btnSaveHosts.Click += this.btnSaveHosts_Click;
            this.toolTip.SetToolTip(this.btnSaveHosts, "Atomically save manual edits to hosts and flush DNS");

            StyleButton(this.btnBackup, "Back Up", 86, Color.FromArgb(30, 102, 200), Color.White);
            this.btnBackup.Click += this.btnBackup_Click;
            this.toolTip.SetToolTip(this.btnBackup, "Save a timestamped snapshot to secured %ProgramData% folder");

            StyleButton(this.btnRestoreDefault, "Restore Default", 114, Color.FromArgb(204, 102, 20), Color.White);
            this.btnRestoreDefault.Click += this.btnRestoreDefault_Click;
            this.toolTip.SetToolTip(this.btnRestoreDefault, "Restore Windows factory default hosts file (auto-snapshots current file first)");

            StyleButton(this.btnFlushDns, "Flush DNS", 88, Color.White, Color.FromArgb(35, 45, 58));
            this.btnFlushDns.Click += this.btnFlushDns_Click;
            this.toolTip.SetToolTip(this.btnFlushDns, "Clear Windows DNS resolver cache immediately (DnsFlushResolverCache)");

            StyleButton(this.btnToggleReadOnly, "Lock / Unlock", 104, Color.White, Color.FromArgb(35, 45, 58));
            this.btnToggleReadOnly.Click += this.btnToggleReadOnly_Click;
            this.toolTip.SetToolTip(this.btnToggleReadOnly, "Toggle Read-Only protection attribute on the hosts file");

            StyleButton(this.btnOpenHostsFolder, "Open Folder", 96, Color.White, Color.FromArgb(35, 45, 58));
            this.btnOpenHostsFolder.Click += this.btnOpenHostsFolder_Click;
            this.toolTip.SetToolTip(this.btnOpenHostsFolder, "Open C:\\Windows\\System32\\drivers\\etc in Explorer");

            StyleButton(this.btnRefresh, "Refresh", 78, Color.White, Color.FromArgb(35, 45, 58));
            this.btnRefresh.Click += this.btnRefresh_Click;

            this.pnlHostsActions.Controls.AddRange(new Control[]
            {
                this.chkEditMode, this.btnSaveHosts, this.btnBackup, this.btnRestoreDefault,
                this.btnFlushDns, this.btnToggleReadOnly, this.btnOpenHostsFolder, this.btnRefresh
            });

            this.txtHostsContent.Dock = DockStyle.Fill;
            this.txtHostsContent.Multiline = true;
            this.txtHostsContent.ScrollBars = ScrollBars.Both;
            this.txtHostsContent.ReadOnly = true;
            this.txtHostsContent.Font = new Font("Consolas", 9.5F);
            this.txtHostsContent.WordWrap = false;
            this.txtHostsContent.BackColor = Color.FromArgb(245, 246, 248);
            this.txtHostsContent.BorderStyle = BorderStyle.FixedSingle;

            this.pnlQuickRestore.Dock = DockStyle.Bottom;
            this.pnlQuickRestore.Height = 44;
            this.pnlQuickRestore.Padding = new Padding(0, 8, 0, 0);

            this.lblBackupList.AutoSize = true;
            this.lblBackupList.Location = new Point(0, 14);
            this.lblBackupList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBackupList.Text = "Quick Restore:";

            this.cboBackups.Location = new Point(100, 10);
            this.cboBackups.Size = new Size(520, 24);
            this.cboBackups.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cboBackups.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBackups.Font = new Font("Consolas", 9F);
            this.cboBackups.SelectedIndexChanged += this.cboBackups_SelectedIndexChanged;

            StyleButton(this.btnRestoreSelected, "Restore from Backup", 160, Color.FromArgb(48, 68, 94), Color.White);
            this.btnRestoreSelected.Location = new Point(628, 8);
            this.btnRestoreSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRestoreSelected.Enabled = false;
            this.btnRestoreSelected.Click += this.btnRestoreSelected_Click;

            this.pnlQuickRestore.Controls.Add(this.lblBackupList);
            this.pnlQuickRestore.Controls.Add(this.cboBackups);
            this.pnlQuickRestore.Controls.Add(this.btnRestoreSelected);

            this.tabHosts.Controls.Add(this.txtHostsContent);
            this.tabHosts.Controls.Add(this.pnlHostsActions);
            this.tabHosts.Controls.Add(this.pnlQuickRestore);

            // ═════════════════════════════════════════════════════════════════
            // TAB 2: Domain Blocker & DoH Policy
            // ═════════════════════════════════════════════════════════════════
            this.tabBlocker.Text = "Domain Blocker && DoH";
            this.tabBlocker.BackColor = Color.FromArgb(248, 249, 251);
            this.tabBlocker.Padding = new Padding(8);

            this.pnlBlockInput.Dock = DockStyle.Top;
            this.pnlBlockInput.Height = 76;

            this.lblDomainInput.AutoSize = true;
            this.lblDomainInput.Location = new Point(0, 4);
            this.lblDomainInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDomainInput.Text = "Add domain to block (e.g. facebook.com):";

            this.txtDomainInput.Location = new Point(0, 28);
            this.txtDomainInput.Size = new Size(320, 25);
            this.txtDomainInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtDomainInput.Font = new Font("Consolas", 9.5F);
            this.txtDomainInput.KeyDown += this.txtDomainInput_KeyDown;

            this.chkAutoWww.AutoSize = true;
            this.chkAutoWww.Location = new Point(328, 31);
            this.chkAutoWww.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.chkAutoWww.Checked = true;
            this.chkAutoWww.Font = new Font("Segoe UI", 8.5F);
            this.chkAutoWww.Text = "+ www.";
            this.toolTip.SetToolTip(this.chkAutoWww, "Automatically include www.<domain> when blocking");

            StyleButton(this.btnBlockDomain, "Block Domain", 112, Color.FromArgb(190, 46, 56), Color.White);
            this.btnBlockDomain.Location = new Point(394, 25);
            this.btnBlockDomain.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBlockDomain.Click += this.btnBlockDomain_Click;

            StyleButton(this.btnImportTxt, "Import .txt...", 108, Color.FromArgb(30, 102, 200), Color.White);
            this.btnImportTxt.Location = new Point(514, 25);
            this.btnImportTxt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnImportTxt.Click += this.btnImportTxt_Click;
            this.toolTip.SetToolTip(this.btnImportTxt, "Import domains from a .txt file (# comments supported, UTF-8 or ANSI)");

            StyleButton(this.btnExportTxt, "Export .txt...", 104, Color.White, Color.FromArgb(35, 45, 58));
            this.btnExportTxt.Location = new Point(630, 25);
            this.btnExportTxt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnExportTxt.Click += this.btnExportTxt_Click;

            this.lblBlockedHeader.AutoSize = true;
            this.lblBlockedHeader.Location = new Point(0, 56);
            this.lblBlockedHeader.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblBlockedHeader.ForeColor = Color.FromArgb(70, 82, 96);
            this.lblBlockedHeader.Text = "Currently blocked domains in hosts (0):";

            this.pnlBlockInput.Controls.AddRange(new Control[]
            {
                this.lblDomainInput, this.txtDomainInput, this.chkAutoWww,
                this.btnBlockDomain, this.btnImportTxt, this.btnExportTxt, this.lblBlockedHeader
            });

            this.lstBlockedDomains.Dock = DockStyle.Fill;
            this.lstBlockedDomains.Font = new Font("Consolas", 9.5F);
            this.lstBlockedDomains.SelectionMode = SelectionMode.MultiExtended;
            this.lstBlockedDomains.BorderStyle = BorderStyle.FixedSingle;

            this.pnlBlockActions.Dock = DockStyle.Bottom;
            this.pnlBlockActions.Height = 90;
            this.pnlBlockActions.Padding = new Padding(0, 8, 0, 0);

            StyleButton(this.btnSelectAllBlocked, "Select All", 96, Color.White, Color.FromArgb(35, 45, 58));
            this.btnSelectAllBlocked.Location = new Point(0, 8);
            this.btnSelectAllBlocked.Click += this.btnSelectAllBlocked_Click;

            StyleButton(this.btnUnblockSelected, "Unblock Selected", 132, Color.FromArgb(22, 130, 76), Color.White);
            this.btnUnblockSelected.Location = new Point(104, 8);
            this.btnUnblockSelected.Click += this.btnUnblockSelected_Click;

            StyleButton(this.btnUnblockAll, "Unblock All", 110, Color.FromArgb(204, 102, 20), Color.White);
            this.btnUnblockAll.Location = new Point(244, 8);
            this.btnUnblockAll.Click += this.btnUnblockAll_Click;

            this.pnlDohBar.Location = new Point(0, 48);
            this.pnlDohBar.Size = new Size(788, 38);
            this.pnlDohBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlDohBar.BackColor = Color.FromArgb(236, 240, 246);
            this.pnlDohBar.BorderStyle = BorderStyle.FixedSingle;

            this.lblDohStatus.AutoSize = false;
            this.lblDohStatus.Location = new Point(8, 7);
            this.lblDohStatus.Size = new Size(430, 22);
            this.lblDohStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblDohStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblDohStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDohStatus.Text = "Browser DoH Policy: Checking...";

            StyleButton(this.btnEnforceDohOff, "Disable Browser DoH", 156, Color.FromArgb(48, 68, 94), Color.White);
            this.btnEnforceDohOff.Height = 28;
            this.btnEnforceDohOff.Location = new Point(450, 4);
            this.btnEnforceDohOff.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnEnforceDohOff.Click += this.btnEnforceDohOff_Click;
            this.toolTip.SetToolTip(this.btnEnforceDohOff, "Disable DNS-over-HTTPS in Chrome/Edge/CocCoc/Brave/Firefox so hosts blocking works reliably");

            StyleButton(this.btnResetDoh, "Reset Browser Policies", 164, Color.White, Color.FromArgb(35, 45, 58));
            this.btnResetDoh.Height = 28;
            this.btnResetDoh.Location = new Point(614, 4);
            this.btnResetDoh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnResetDoh.Click += this.btnResetDoh_Click;
            this.toolTip.SetToolTip(this.btnResetDoh, "Remove DoH policy overrides from Chrome/Edge/CocCoc/Brave/Firefox");

            this.pnlDohBar.Controls.AddRange(new Control[]
            {
                this.lblDohStatus, this.btnEnforceDohOff, this.btnResetDoh
            });

            this.pnlBlockActions.Controls.AddRange(new Control[]
            {
                this.btnSelectAllBlocked, this.btnUnblockSelected, this.btnUnblockAll, this.pnlDohBar
            });

            this.tabBlocker.Controls.Add(this.lstBlockedDomains);
            this.tabBlocker.Controls.Add(this.pnlBlockInput);
            this.tabBlocker.Controls.Add(this.pnlBlockActions);

            // ═════════════════════════════════════════════════════════════════
            // TAB 3: Backup Manager
            // ═════════════════════════════════════════════════════════════════
            this.tabBackups.Text = "Backup Manager";
            this.tabBackups.BackColor = Color.FromArgb(248, 249, 251);
            this.tabBackups.Padding = new Padding(8);

            this.pnlBackupMgrActions.Dock = DockStyle.Top;
            this.pnlBackupMgrActions.Height = 44;
            this.pnlBackupMgrActions.Padding = new Padding(0, 4, 0, 4);

            StyleButton(this.btnMgrBackupNow, "Create Backup Now", 142, Color.FromArgb(30, 102, 200), Color.White);
            this.btnMgrBackupNow.Click += this.btnBackup_Click;

            StyleButton(this.btnMgrRestore, "Restore Selected", 128, Color.FromArgb(22, 130, 76), Color.White);
            this.btnMgrRestore.Enabled = false;
            this.btnMgrRestore.Click += this.btnMgrRestore_Click;

            StyleButton(this.btnMgrDelete, "Delete Selected", 122, Color.FromArgb(190, 46, 56), Color.White);
            this.btnMgrDelete.Enabled = false;
            this.btnMgrDelete.Click += this.btnMgrDelete_Click;

            StyleButton(this.btnMgrOpenFolder, "Open Backups Folder", 150, Color.White, Color.FromArgb(35, 45, 58));
            this.btnMgrOpenFolder.Click += this.btnMgrOpenFolder_Click;

            this.pnlBackupMgrActions.Controls.AddRange(new Control[]
            {
                this.btnMgrBackupNow, this.btnMgrRestore, this.btnMgrDelete, this.btnMgrOpenFolder
            });

            this.colBakName.Text = "Backup File";
            this.colBakName.Width = 360;
            this.colBakDate.Text = "Modified";
            this.colBakDate.Width = 180;
            this.colBakSize.Text = "Size";
            this.colBakSize.Width = 110;

            this.lvBackups.Dock = DockStyle.Fill;
            this.lvBackups.View = View.Details;
            this.lvBackups.FullRowSelect = true;
            this.lvBackups.GridLines = true;
            this.lvBackups.MultiSelect = false;
            this.lvBackups.Font = new Font("Consolas", 9F);
            this.lvBackups.Columns.AddRange(new ColumnHeader[] { this.colBakName, this.colBakDate, this.colBakSize });
            this.lvBackups.SelectedIndexChanged += this.lvBackups_SelectedIndexChanged;

            this.lblPreviewHeader.Dock = DockStyle.Bottom;
            this.lblPreviewHeader.Height = 24;
            this.lblPreviewHeader.TextAlign = ContentAlignment.BottomLeft;
            this.lblPreviewHeader.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblPreviewHeader.ForeColor = Color.FromArgb(70, 82, 96);
            this.lblPreviewHeader.Text = "Selected backup preview:";

            this.txtBackupPreview.Dock = DockStyle.Bottom;
            this.txtBackupPreview.Height = 160;
            this.txtBackupPreview.Multiline = true;
            this.txtBackupPreview.ReadOnly = true;
            this.txtBackupPreview.ScrollBars = ScrollBars.Both;
            this.txtBackupPreview.WordWrap = false;
            this.txtBackupPreview.Font = new Font("Consolas", 9F);
            this.txtBackupPreview.BackColor = Color.FromArgb(245, 246, 248);
            this.txtBackupPreview.BorderStyle = BorderStyle.FixedSingle;

            this.tabBackups.Controls.Add(this.lvBackups);
            this.tabBackups.Controls.Add(this.pnlBackupMgrActions);
            this.tabBackups.Controls.Add(this.lblPreviewHeader);
            this.tabBackups.Controls.Add(this.txtBackupPreview);

            // ── StatusStrip ──────────────────────────────────────────────────
            this.tslAdmin.Text = "Administrator";
            this.tslAdmin.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.tslAdmin.ForeColor = Color.FromArgb(22, 130, 76);

            this.tslMessage.Spring = true;
            this.tslMessage.TextAlign = ContentAlignment.MiddleLeft;
            this.tslMessage.Text = "Ready";

            this.tslPath.Text = @"C:\Windows\System32\drivers\etc\hosts";
            this.tslPath.ForeColor = Color.DimGray;

            this.tsbHideToTray.Text = "Hide to Tray";
            this.tsbHideToTray.ToolTipText = "Minimize window to the system tray";
            this.tsbHideToTray.Click += this.tsbHideToTray_Click;

            this.statusStrip.Items.AddRange(new ToolStripItem[]
            {
                this.tslAdmin, new ToolStripSeparator(), this.tslMessage, new ToolStripSeparator(), this.tslPath, new ToolStripSeparator(), this.tsbHideToTray
            });

            // ── System Tray ──────────────────────────────────────────────────
            this.mnuTrayOpen.Text = "Open Window";
            this.mnuTrayOpen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.mnuTrayOpen.Click += this.mnuTrayOpen_Click;

            this.mnuTrayFlushDns.Text = "Flush DNS Cache";
            this.mnuTrayFlushDns.Click += this.btnFlushDns_Click;

            this.mnuTrayRestoreDefault.Text = "Restore Default Hosts";
            this.mnuTrayRestoreDefault.Click += this.btnRestoreDefault_Click;

            this.mnuTrayExit.Text = "Exit";
            this.mnuTrayExit.Click += this.mnuTrayExit_Click;

            this.trayMenu.Items.AddRange(new ToolStripItem[]
            {
                this.mnuTrayOpen,
                new ToolStripSeparator(),
                this.mnuTrayFlushDns,
                this.mnuTrayRestoreDefault,
                new ToolStripSeparator(),
                this.mnuTrayExit
            });

            this.trayIcon.Text = "Hosts File Recovery & Policy Manager";
            this.trayIcon.ContextMenuStrip = this.trayMenu;
            this.trayIcon.Visible = true;
            this.trayIcon.DoubleClick += this.mnuTrayOpen_Click;

            // ── Form1 ────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(820, 560);
            this.MinimumSize = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "Form1";
            this.Text = "Hosts File Recovery & Policy Manager";
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabHosts.ResumeLayout(false);
            this.pnlHostsActions.ResumeLayout(false);
            this.pnlQuickRestore.ResumeLayout(false);
            this.pnlQuickRestore.PerformLayout();
            this.tabBlocker.ResumeLayout(false);
            this.pnlBlockInput.ResumeLayout(false);
            this.pnlBlockInput.PerformLayout();
            this.pnlBlockActions.ResumeLayout(false);
            this.pnlDohBar.ResumeLayout(false);
            this.tabBackups.ResumeLayout(false);
            this.pnlBackupMgrActions.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void StyleButton(Button btn, string text, int width, Color backColor, Color foreColor)
        {
            btn.Text = text;
            btn.Size = new Size(width, 32);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font("Segoe UI", 9F, backColor == Color.White ? FontStyle.Regular : FontStyle.Bold);
            btn.FlatAppearance.BorderSize = backColor == Color.White ? 1 : 0;
            btn.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 208);
            btn.Margin = new Padding(0, 0, 6, 0);
            btn.Cursor = Cursors.Hand;
        }

        #endregion

        private ToolTip toolTip;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblStatus;

        private TabControl tabMain;
        private TabPage tabHosts;
        private TabPage tabBlocker;
        private TabPage tabBackups;

        private FlowLayoutPanel pnlHostsActions;
        private CheckBox chkEditMode;
        private Button btnSaveHosts;
        private Button btnBackup;
        private Button btnRestoreDefault;
        private Button btnFlushDns;
        private Button btnToggleReadOnly;
        private Button btnOpenHostsFolder;
        private Button btnRefresh;
        private TextBox txtHostsContent;
        private Panel pnlQuickRestore;
        private Label lblBackupList;
        private ComboBox cboBackups;
        private Button btnRestoreSelected;

        private Panel pnlBlockInput;
        private Label lblDomainInput;
        private TextBox txtDomainInput;
        private CheckBox chkAutoWww;
        private Button btnBlockDomain;
        private Button btnImportTxt;
        private Button btnExportTxt;
        private Label lblBlockedHeader;
        private ListBox lstBlockedDomains;
        private Panel pnlBlockActions;
        private Button btnSelectAllBlocked;
        private Button btnUnblockSelected;
        private Button btnUnblockAll;
        private Panel pnlDohBar;
        private Label lblDohStatus;
        private Button btnEnforceDohOff;
        private Button btnResetDoh;

        private FlowLayoutPanel pnlBackupMgrActions;
        private Button btnMgrBackupNow;
        private Button btnMgrRestore;
        private Button btnMgrDelete;
        private Button btnMgrOpenFolder;
        private ListView lvBackups;
        private ColumnHeader colBakName;
        private ColumnHeader colBakDate;
        private ColumnHeader colBakSize;
        private Label lblPreviewHeader;
        private TextBox txtBackupPreview;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel tslAdmin;
        private ToolStripStatusLabel tslMessage;
        private ToolStripStatusLabel tslPath;
        private ToolStripButton tsbHideToTray;

        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem mnuTrayOpen;
        private ToolStripMenuItem mnuTrayFlushDns;
        private ToolStripMenuItem mnuTrayRestoreDefault;
        private ToolStripMenuItem mnuTrayExit;
    }
}
