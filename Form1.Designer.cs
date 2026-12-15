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
            this.toolTip.InitialDelay = 300;
            this.toolTip.ReshowDelay = 100;
            this.toolTip.AutoPopDelay = 7000;
            this.toolTip.ShowAlways = true;

            // Sidebar
            this.pnlSidebar = new Panel();
            this.pnlBrand = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSub = new Label();
            this.btnNavHosts = new Button();
            this.btnNavBlocker = new Button();
            this.btnNavApps = new Button();
            this.btnNavRepair = new Button();
            this.btnNavBackups = new Button();
            this.pnlNavIndicator = new Panel();
            this.pnlSidebarBottom = new Panel();
            this.lblStatus = new Label();
            this.btnLanguage = new Button();
            this.langMenu = new ContextMenuStrip(this.components);
            this.btnCheckUpdates = new Button();
            this.btnToggleTheme = new Button();
            this.btnHideToTray = new Button();

            // Main Canvas
            this.pnlMain = new Panel();
            this.pnlPageHeader = new Panel();
            this.lblPageTitle = new Label();
            this.lblPageDesc = new Label();
            this.pnlPagesHost = new Panel();

            // Page 1: Hosts & Recovery
            this.pageHosts = new Panel();
            this.cardHostsToolbar = new Panel();
            this.chkEditMode = new CheckBox();
            this.btnSaveHosts = new Button();
            this.btnBackup = new Button();
            this.btnRestoreDefault = new Button();
            this.btnFlushDns = new Button();
            this.btnToggleReadOnly = new Button();
            this.btnHealthCheck = new Button();
            this.btnCleanDupes = new Button();
            this.btnOpenHostsFolder = new Button();
            this.btnRefresh = new Button();
            this.cardHostsEditor = new Panel();
            this.pnlHostsSearch = new Panel();
            this.lblSearchHosts = new Label();
            this.txtHostsSearch = new TextBox();
            this.btnHostsFindNext = new Button();
            this.txtHostsContent = new TextBox();
            this.cardQuickRestore = new Panel();
            this.lblBackupList = new Label();
            this.cboBackups = new ComboBox();
            this.btnRestoreSelected = new Button();

            // Page 2: Domain Blocker & DoH
            this.pageBlocker = new Panel();
            this.cardBlockInput = new Panel();
            this.lblDomainInput = new Label();
            this.txtDomainInput = new TextBox();
            this.chkAutoWww = new CheckBox();
            this.chkIncludeIpv6 = new CheckBox();
            this.btnBlockDomain = new Button();
            this.btnTestDns = new Button();
            this.btnPresets = new Button();
            this.btnImportTxt = new Button();
            this.btnExportTxt = new Button();
            this.presetsMenu = new ContextMenuStrip(this.components);
            this.cardBlockedList = new Panel();
            this.lblBlockedHeader = new Label();
            this.lblFilter = new Label();
            this.txtBlockFilter = new TextBox();
            this.lstBlockedDomains = new ListBox();
            this.pnlBlockedListFooter = new Panel();
            this.btnSelectAllBlocked = new Button();
            this.btnUnblockSelected = new Button();
            this.btnUnblockAll = new Button();
            this.btnToggleSafeSearch = new Button();
            this.cardDohPolicy = new Panel();
            this.lblDohTitle = new Label();
            this.lblDohStatus = new Label();
            this.btnEnforceDohOff = new Button();
            this.btnResetDoh = new Button();

            // Page 3: Backup Manager
            this.pageBackups = new Panel();
            this.cardBackupToolbar = new Panel();
            this.btnMgrBackupNow = new Button();
            this.btnMgrRestore = new Button();
            this.btnMgrCompare = new Button();
            this.btnMgrDelete = new Button();
            this.btnMgrOpenFolder = new Button();
            this.cardBackupList = new Panel();
            this.lvBackups = new ListView();
            this.colBakName = new ColumnHeader();
            this.colBakDate = new ColumnHeader();
            this.colBakSize = new ColumnHeader();
            this.cardBackupPreview = new Panel();
            this.lblPreviewHeader = new Label();
            this.txtBackupPreview = new TextBox();

            // Page 4: App / Game Blocker
            this.pageApps = new Panel();
            this.cardAppInput = new Panel();
            this.lblExeInput = new Label();
            this.txtExeName = new TextBox();
            this.btnBrowseExe = new Button();
            this.btnBlockExe = new Button();
            this.cardBlockedExes = new Panel();
            this.lblBlockedExesHeader = new Label();
            this.lstBlockedExes = new ListBox();
            this.pnlBlockedExesFooter = new Panel();
            this.btnUnblockExe = new Button();
            this.btnUnblockAllExes = new Button();
            this.cardFolderWatcher = new Panel();
            this.lblBlockedFoldersHeader = new Label();
            this.lstBlockedFolders = new ListBox();
            this.pnlFolderWatcherFooter = new Panel();
            this.btnAddGameFolder = new Button();
            this.btnRemoveGameFolder = new Button();
            this.chkFolderWatcher = new CheckBox();
            this.tmrFolderWatcher = new Timer(this.components);

            // Page 5: Network Repair & Settings
            this.pageRepair = new Panel();
            this.cardRepairActions = new Panel();
            this.lblRepairTitle = new Label();
            this.chkRepairProxy = new CheckBox();
            this.chkRepairWinsock = new CheckBox();
            this.chkRepairTcpIp = new CheckBox();
            this.btnRunRepairs = new Button();
            this.cardActivityLog = new Panel();
            this.lblLogHeader = new Label();
            this.btnRefreshLog = new Button();
            this.txtActivityLog = new TextBox();
            this.cardSettingsUninstall = new Panel();
            this.chkRememberUi = new CheckBox();
            this.btnCleanUninstall = new Button();

            // Status Footer
            this.pnlFooter = new Panel();
            this.lblFooterMsg = new Label();
            this.lblFooterPath = new Label();

            // System Tray
            this.trayMenu = new ContextMenuStrip(this.components);
            this.mnuTrayOpen = new ToolStripMenuItem();
            this.mnuTrayCheckUpdates = new ToolStripMenuItem();
            this.mnuTrayFlushDns = new ToolStripMenuItem();
            this.mnuTrayRestoreDefault = new ToolStripMenuItem();
            this.mnuTrayExit = new ToolStripMenuItem();
            this.trayIcon = new NotifyIcon(this.components);

            this.pnlSidebar.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlPageHeader.SuspendLayout();
            this.pnlPagesHost.SuspendLayout();
            this.pageHosts.SuspendLayout();
            this.cardHostsToolbar.SuspendLayout();
            this.cardHostsEditor.SuspendLayout();
            this.cardQuickRestore.SuspendLayout();
            this.pageBlocker.SuspendLayout();
            this.cardBlockInput.SuspendLayout();
            this.cardBlockedList.SuspendLayout();
            this.pnlBlockedListFooter.SuspendLayout();
            this.cardDohPolicy.SuspendLayout();
            this.pageBackups.SuspendLayout();
            this.cardBackupToolbar.SuspendLayout();
            this.cardBackupList.SuspendLayout();
            this.cardBackupPreview.SuspendLayout();
            this.pageApps.SuspendLayout();
            this.cardAppInput.SuspendLayout();
            this.cardBlockedExes.SuspendLayout();
            this.pnlBlockedExesFooter.SuspendLayout();
            this.cardFolderWatcher.SuspendLayout();
            this.pnlFolderWatcherFooter.SuspendLayout();
            this.pageRepair.SuspendLayout();
            this.cardRepairActions.SuspendLayout();
            this.cardActivityLog.SuspendLayout();
            this.cardSettingsUninstall.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ═════════════════════════════════════════════════════════════════
            // LEFT SIDEBAR
            // ═════════════════════════════════════════════════════════════════
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 220;
            this.pnlSidebar.BackColor = Color.FromArgb(22, 27, 34);

            this.pnlBrand.Dock = DockStyle.Top;
            this.pnlBrand.Height = 76;
            this.pnlBrand.Padding = new Padding(20, 18, 16, 10);

            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Location = new Point(20, 18);
            this.lblBrandTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Color.White;
            this.lblBrandTitle.Text = "HOSTS GUARD";

            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Location = new Point(21, 43);
            this.lblBrandSub.Font = new Font("Segoe UI", 8.5F);
            this.lblBrandSub.ForeColor = Color.FromArgb(139, 148, 158);
            this.lblBrandSub.Text = "v1.2  •  Administrator";

            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.lblBrandSub);

            this.pnlNavIndicator.Size = new Size(4, 42);
            this.pnlNavIndicator.Location = new Point(0, 84);
            this.pnlNavIndicator.BackColor = Color.FromArgb(59, 130, 246);

            StyleNavButton(this.btnNavHosts, "Hosts & Recovery", 84);
            this.btnNavHosts.Click += (s, e) => SwitchPage(0);

            StyleNavButton(this.btnNavBlocker, "Domain Blocker", 130);
            this.btnNavBlocker.Click += (s, e) => SwitchPage(1);

            StyleNavButton(this.btnNavApps, "App / Game Blocker", 176);
            this.btnNavApps.Click += (s, e) => SwitchPage(3);

            StyleNavButton(this.btnNavBackups, "Backup Manager", 222);
            this.btnNavBackups.Click += (s, e) => SwitchPage(2);

            StyleNavButton(this.btnNavRepair, "Network Repair", 268);
            this.btnNavRepair.Click += (s, e) => SwitchPage(4);

            this.pnlSidebarBottom.Dock = DockStyle.Bottom;
            this.pnlSidebarBottom.Height = 244;
            this.pnlSidebarBottom.Padding = new Padding(16, 10, 16, 14);

            this.lblStatus.Location = new Point(16, 6);
            this.lblStatus.Size = new Size(188, 62);
            this.lblStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(134, 239, 172);
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Text = "Checking hosts...";

            this.btnLanguage.Location = new Point(16, 74);
            this.btnLanguage.Size = new Size(188, 34);
            this.btnLanguage.FlatStyle = FlatStyle.Flat;
            this.btnLanguage.BackColor = Color.FromArgb(33, 40, 48);
            this.btnLanguage.ForeColor = Color.FromArgb(201, 209, 217);
            this.btnLanguage.Font = new Font("Segoe UI", 9F);
            this.btnLanguage.FlatAppearance.BorderSize = 1;
            this.btnLanguage.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            this.btnLanguage.Text = "Language: English ▼";
            this.btnLanguage.Cursor = Cursors.Hand;
            this.btnLanguage.Click += this.btnLanguage_Click;

            var mnuLangEn = new ToolStripMenuItem("English");
            mnuLangEn.Click += (s, e) => SetLanguage("en");
            var mnuLangVi = new ToolStripMenuItem("Tiếng Việt");
            mnuLangVi.Click += (s, e) => SetLanguage("vi");
            this.langMenu.Items.AddRange(new ToolStripItem[] { mnuLangEn, mnuLangVi });

            this.btnCheckUpdates.Location = new Point(16, 114);
            this.btnCheckUpdates.Size = new Size(188, 34);
            this.btnCheckUpdates.FlatStyle = FlatStyle.Flat;
            this.btnCheckUpdates.BackColor = Color.FromArgb(33, 40, 48);
            this.btnCheckUpdates.ForeColor = Color.FromArgb(201, 209, 217);
            this.btnCheckUpdates.Font = new Font("Segoe UI", 9F);
            this.btnCheckUpdates.FlatAppearance.BorderSize = 1;
            this.btnCheckUpdates.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            this.btnCheckUpdates.Text = "Check for Updates";
            this.btnCheckUpdates.Cursor = Cursors.Hand;
            this.btnCheckUpdates.Click += this.btnCheckUpdates_Click;

            this.btnToggleTheme.Location = new Point(16, 154);
            this.btnToggleTheme.Size = new Size(188, 34);
            this.btnToggleTheme.FlatStyle = FlatStyle.Flat;
            this.btnToggleTheme.BackColor = Color.FromArgb(33, 40, 48);
            this.btnToggleTheme.ForeColor = Color.FromArgb(201, 209, 217);
            this.btnToggleTheme.Font = new Font("Segoe UI", 9F);
            this.btnToggleTheme.FlatAppearance.BorderSize = 1;
            this.btnToggleTheme.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            this.btnToggleTheme.Text = "Dark Mode";
            this.btnToggleTheme.Cursor = Cursors.Hand;
            this.btnToggleTheme.Click += this.btnToggleTheme_Click;

            this.btnHideToTray.Location = new Point(16, 194);
            this.btnHideToTray.Size = new Size(188, 34);
            this.btnHideToTray.FlatStyle = FlatStyle.Flat;
            this.btnHideToTray.BackColor = Color.FromArgb(33, 40, 48);
            this.btnHideToTray.ForeColor = Color.FromArgb(201, 209, 217);
            this.btnHideToTray.Font = new Font("Segoe UI", 9F);
            this.btnHideToTray.FlatAppearance.BorderSize = 1;
            this.btnHideToTray.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            this.btnHideToTray.Text = "Hide to System Tray";
            this.btnHideToTray.Cursor = Cursors.Hand;
            this.btnHideToTray.Click += this.tsbHideToTray_Click;

            this.pnlSidebarBottom.Controls.Add(this.lblStatus);
            this.pnlSidebarBottom.Controls.Add(this.btnLanguage);
            this.pnlSidebarBottom.Controls.Add(this.btnCheckUpdates);
            this.pnlSidebarBottom.Controls.Add(this.btnToggleTheme);
            this.pnlSidebarBottom.Controls.Add(this.btnHideToTray);

            this.pnlSidebar.Controls.Add(this.pnlNavIndicator);
            this.pnlSidebar.Controls.Add(this.btnNavHosts);
            this.pnlSidebar.Controls.Add(this.btnNavBlocker);
            this.pnlSidebar.Controls.Add(this.btnNavApps);
            this.pnlSidebar.Controls.Add(this.btnNavBackups);
            this.pnlSidebar.Controls.Add(this.btnNavRepair);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);

            // ═════════════════════════════════════════════════════════════════
            // MAIN CANVAS
            // ═════════════════════════════════════════════════════════════════
            this.pnlMain.Dock = DockStyle.Fill;
            this.pnlMain.BackColor = Color.FromArgb(243, 245, 248);

            this.pnlPageHeader.Dock = DockStyle.Top;
            this.pnlPageHeader.Height = 68;
            this.pnlPageHeader.BackColor = Color.White;
            this.pnlPageHeader.Padding = new Padding(24, 14, 24, 10);
            this.pnlPageHeader.Paint += DrawBottomDivider;

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Location = new Point(24, 12);
            this.lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblPageTitle.UseMnemonic = false;
            this.lblPageTitle.Text = "Hosts & Recovery";

            this.lblPageDesc.AutoSize = true;
            this.lblPageDesc.Location = new Point(25, 39);
            this.lblPageDesc.Font = new Font("Segoe UI", 9F);
            this.lblPageDesc.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblPageDesc.UseMnemonic = false;
            this.lblPageDesc.Text = "Inspect, edit, back up, and atomically restore your Windows hosts file";

            this.pnlPageHeader.Controls.Add(this.lblPageTitle);
            this.pnlPageHeader.Controls.Add(this.lblPageDesc);

            // Footer bar
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Height = 30;
            this.pnlFooter.BackColor = Color.White;
            this.pnlFooter.Paint += DrawTopDivider;

            this.lblFooterMsg.AutoSize = false;
            this.lblFooterMsg.Location = new Point(24, 5);
            this.lblFooterMsg.Size = new Size(430, 20);
            this.lblFooterMsg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblFooterMsg.Font = new Font("Segoe UI", 8.5F);
            this.lblFooterMsg.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblFooterMsg.Text = "Ready";

            this.lblFooterPath.AutoSize = false;
            this.lblFooterPath.Location = new Point(460, 5);
            this.lblFooterPath.Size = new Size(256, 20);
            this.lblFooterPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblFooterPath.TextAlign = ContentAlignment.MiddleRight;
            this.lblFooterPath.Font = new Font("Consolas", 8F);
            this.lblFooterPath.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblFooterPath.Text = @"drivers\etc\hosts";

            this.pnlFooter.Controls.Add(this.lblFooterMsg);
            this.pnlFooter.Controls.Add(this.lblFooterPath);

            this.pnlPagesHost.Dock = DockStyle.Fill;
            this.pnlPagesHost.Padding = new Padding(20, 16, 20, 16);

            // ═════════════════════════════════════════════════════════════════
            // PAGE 1: Hosts & Recovery
            // ═════════════════════════════════════════════════════════════════
            this.pageHosts.Dock = DockStyle.Fill;

            this.cardHostsToolbar.Dock = DockStyle.Top;
            this.cardHostsToolbar.Height = 56;
            this.cardHostsToolbar.BackColor = Color.White;
            this.cardHostsToolbar.Padding = new Padding(12, 10, 12, 4);
            this.cardHostsToolbar.Paint += DrawCardBorder;
            this.cardHostsToolbar.Resize += InvalidateOnResize;

            var flowHostsLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                AutoScroll = false,
                Margin = new Padding(0)
            };
            flowHostsLeft.SizeChanged += (s, e) =>
            {
                this.cardHostsToolbar.Height = flowHostsLeft.Height + 16;
            };

            this.chkEditMode.Appearance = Appearance.Button;
            this.chkEditMode.Size = new Size(84, 32);
            this.chkEditMode.Text = "Edit Mode";
            this.chkEditMode.TextAlign = ContentAlignment.MiddleCenter;
            this.chkEditMode.FlatStyle = FlatStyle.Flat;
            this.chkEditMode.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            this.chkEditMode.BackColor = Color.FromArgb(248, 250, 252);
            this.chkEditMode.ForeColor = Color.FromArgb(30, 41, 59);
            this.chkEditMode.Font = new Font("Segoe UI", 9F);
            this.chkEditMode.Margin = new Padding(0, 0, 6, 6);
            this.chkEditMode.Cursor = Cursors.Hand;
            this.chkEditMode.CheckedChanged += this.chkEditMode_CheckedChanged;

            StyleActionBtn(this.btnSaveHosts, "Save", 0, 0, 66, Color.FromArgb(22, 163, 74), Color.White);
            this.btnSaveHosts.Enabled = false;
            this.btnSaveHosts.Margin = new Padding(0, 0, 6, 6);
            this.btnSaveHosts.Click += this.btnSaveHosts_Click;

            StyleActionBtn(this.btnBackup, "Back Up", 0, 0, 80, Color.FromArgb(37, 99, 235), Color.White);
            this.btnBackup.Margin = new Padding(0, 0, 6, 6);
            this.btnBackup.Click += this.btnBackup_Click;

            StyleActionBtn(this.btnRestoreDefault, "Restore Default", 0, 0, 112, Color.FromArgb(234, 88, 12), Color.White);
            this.btnRestoreDefault.Margin = new Padding(0, 0, 6, 6);
            this.btnRestoreDefault.Click += this.btnRestoreDefault_Click;

            StyleActionBtn(this.btnFlushDns, "Flush DNS", 0, 0, 82, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnFlushDns.Margin = new Padding(0, 0, 6, 6);
            this.btnFlushDns.Click += this.btnFlushDns_Click;

            StyleActionBtn(this.btnToggleReadOnly, "Lock Hosts", 0, 0, 106, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnToggleReadOnly.Margin = new Padding(0, 0, 6, 6);
            this.btnToggleReadOnly.Click += this.btnToggleReadOnly_Click;

            StyleActionBtn(this.btnHealthCheck, "Health Check", 0, 0, 104, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnHealthCheck.Margin = new Padding(0, 0, 6, 6);
            this.btnHealthCheck.Click += this.btnHealthCheck_Click;

            StyleActionBtn(this.btnCleanDupes, "Clean Dupes", 0, 0, 100, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnCleanDupes.Margin = new Padding(0, 0, 6, 6);
            this.btnCleanDupes.Click += this.btnCleanDupes_Click;

            StyleActionBtn(this.btnOpenHostsFolder, "Folder", 0, 0, 66, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnOpenHostsFolder.Margin = new Padding(0, 0, 6, 6);
            this.btnOpenHostsFolder.Click += this.btnOpenHostsFolder_Click;

            StyleActionBtn(this.btnRefresh, "Refresh", 0, 0, 72, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnRefresh.Margin = new Padding(0, 0, 0, 6);
            this.btnRefresh.Click += this.btnRefresh_Click;

            flowHostsLeft.Controls.AddRange(new Control[]
            {
                this.chkEditMode, this.btnSaveHosts, this.btnBackup, this.btnRestoreDefault,
                this.btnFlushDns, this.btnToggleReadOnly, this.btnHealthCheck, this.btnCleanDupes,
                this.btnOpenHostsFolder, this.btnRefresh
            });
            this.cardHostsToolbar.Controls.Add(flowHostsLeft);

            this.cardHostsEditor.Dock = DockStyle.Fill;
            this.cardHostsEditor.BackColor = Color.White;
            this.cardHostsEditor.Padding = new Padding(12);
            this.cardHostsEditor.Paint += DrawCardBorder;
            this.cardHostsEditor.Resize += InvalidateOnResize;

            this.pnlHostsSearch.Dock = DockStyle.Top;
            this.pnlHostsSearch.Height = 32;
            this.pnlHostsSearch.Padding = new Padding(0, 0, 0, 6);

            this.lblSearchHosts.Dock = DockStyle.Left;
            this.lblSearchHosts.Width = 92;
            this.lblSearchHosts.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSearchHosts.Font = new Font("Segoe UI", 8.5F);
            this.lblSearchHosts.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblSearchHosts.Text = "Find (Ctrl+F):";
            this.txtHostsSearch.Dock = DockStyle.Fill;
            this.txtHostsSearch.Font = new Font("Consolas", 9F);
            this.txtHostsSearch.BorderStyle = BorderStyle.FixedSingle;
            this.txtHostsSearch.KeyDown += this.txtHostsSearch_KeyDown;

            StyleActionBtn(this.btnHostsFindNext, "Find Next", 0, 0, 86, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnHostsFindNext.Height = 24;
            this.btnHostsFindNext.Dock = DockStyle.Right;
            this.btnHostsFindNext.Click += this.btnHostsFindNext_Click;

            this.pnlHostsSearch.Controls.Add(this.txtHostsSearch);
            this.pnlHostsSearch.Controls.Add(this.lblSearchHosts);
            this.pnlHostsSearch.Controls.Add(this.btnHostsFindNext);

            this.txtHostsContent.Dock = DockStyle.Fill;
            this.txtHostsContent.Multiline = true;
            this.txtHostsContent.ScrollBars = ScrollBars.Both;
            this.txtHostsContent.ReadOnly = true;
            this.txtHostsContent.Font = new Font("Consolas", 9.5F);
            this.txtHostsContent.WordWrap = false;
            this.txtHostsContent.BackColor = Color.White;
            this.txtHostsContent.ForeColor = Color.FromArgb(30, 41, 59);
            this.txtHostsContent.BorderStyle = BorderStyle.None;
            this.cardHostsEditor.Controls.Add(this.txtHostsContent);
            this.cardHostsEditor.Controls.Add(this.pnlHostsSearch);

            this.cardQuickRestore.Dock = DockStyle.Bottom;
            this.cardQuickRestore.Height = 52;
            this.cardQuickRestore.BackColor = Color.White;
            this.cardQuickRestore.Padding = new Padding(14, 10, 12, 10);
            this.cardQuickRestore.Paint += DrawCardBorder;
            this.cardQuickRestore.Resize += InvalidateOnResize;

            this.lblBackupList.Dock = DockStyle.Left;
            this.lblBackupList.Width = 104;
            this.lblBackupList.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBackupList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBackupList.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblBackupList.Text = "Quick Restore:";

            var pnlCboWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 3, 10, 0) };
            this.cboBackups.Dock = DockStyle.Top;
            this.cboBackups.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBackups.Font = new Font("Consolas", 9F);
            this.cboBackups.SelectedIndexChanged += this.cboBackups_SelectedIndexChanged;
            pnlCboWrap.Controls.Add(this.cboBackups);

            StyleActionBtn(this.btnRestoreSelected, "Restore Selected", 0, 0, 148, Color.FromArgb(15, 23, 42), Color.White);
            this.btnRestoreSelected.Dock = DockStyle.Right;
            this.btnRestoreSelected.Enabled = false;
            this.btnRestoreSelected.Click += this.btnRestoreSelected_Click;

            this.cardQuickRestore.Controls.Add(pnlCboWrap);
            this.cardQuickRestore.Controls.Add(this.lblBackupList);
            this.cardQuickRestore.Controls.Add(this.btnRestoreSelected);

            Panel sp1 = Spacer(12);
            Panel sp2 = Spacer(12);
            sp2.Dock = DockStyle.Bottom;

            this.pageHosts.Controls.Add(this.cardHostsEditor);
            this.pageHosts.Controls.Add(sp1);
            this.pageHosts.Controls.Add(this.cardHostsToolbar);
            this.pageHosts.Controls.Add(sp2);
            this.pageHosts.Controls.Add(this.cardQuickRestore);

            // ═════════════════════════════════════════════════════════════════
            // PAGE 2: Domain Blocker & DoH
            // ═════════════════════════════════════════════════════════════════
            this.pageBlocker.Dock = DockStyle.Fill;
            this.pageBlocker.Visible = false;

            this.cardBlockInput.Dock = DockStyle.Top;
            this.cardBlockInput.Height = 80;
            this.cardBlockInput.BackColor = Color.White;
            this.cardBlockInput.Padding = new Padding(14, 10, 14, 10);
            this.cardBlockInput.Paint += DrawCardBorder;
            this.cardBlockInput.Resize += InvalidateOnResize;

            this.lblDomainInput.Dock = DockStyle.Top;
            this.lblDomainInput.Height = 22;
            this.lblDomainInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDomainInput.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblDomainInput.UseMnemonic = false;
            this.lblDomainInput.Text = "Block domain(s) (e.g. facebook.com, tiktok.com):";

            var pnlBlockRow = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };

            var pnlTxtWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 10, 0) };
            this.txtDomainInput.Dock = DockStyle.Top;
            this.txtDomainInput.Font = new Font("Consolas", 10F);
            this.txtDomainInput.BorderStyle = BorderStyle.FixedSingle;
            this.txtDomainInput.KeyDown += this.txtDomainInput_KeyDown;
            pnlTxtWrap.Controls.Add(this.txtDomainInput);

            var flowBlockBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0)
            };

            this.chkAutoWww.AutoSize = true;
            this.chkAutoWww.Checked = true;
            this.chkAutoWww.Font = new Font("Segoe UI", 8.5F);
            this.chkAutoWww.Text = "+ www.";
            this.chkAutoWww.Margin = new Padding(0, 7, 6, 0);

            this.chkIncludeIpv6.AutoSize = true;
            this.chkIncludeIpv6.Checked = false;
            this.chkIncludeIpv6.Font = new Font("Segoe UI", 8.5F);
            this.chkIncludeIpv6.Text = "+ IPv6";
            this.chkIncludeIpv6.Margin = new Padding(0, 7, 8, 0);

            StyleActionBtn(this.btnBlockDomain, "Block", 0, 0, 74, Color.FromArgb(220, 38, 38), Color.White);
            this.btnBlockDomain.Margin = new Padding(0, 0, 6, 0);
            this.btnBlockDomain.Click += this.btnBlockDomain_Click;

            StyleActionBtn(this.btnTestDns, "Test DNS", 0, 0, 82, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnTestDns.Margin = new Padding(0, 0, 6, 0);
            this.btnTestDns.Click += this.btnTestDns_Click;

            StyleActionBtn(this.btnPresets, "Presets ▼", 0, 0, 88, Color.FromArgb(15, 23, 42), Color.White);
            this.btnPresets.Margin = new Padding(0, 0, 6, 0);
            this.btnPresets.Click += this.btnPresets_Click;

            StyleActionBtn(this.btnImportTxt, "Import .txt", 0, 0, 92, Color.FromArgb(37, 99, 235), Color.White);
            this.btnImportTxt.Margin = new Padding(0, 0, 6, 0);
            this.btnImportTxt.Click += this.btnImportTxt_Click;

            StyleActionBtn(this.btnExportTxt, "Export .txt", 0, 0, 92, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnExportTxt.Margin = new Padding(0);
            this.btnExportTxt.Click += this.btnExportTxt_Click;

            flowBlockBtns.Controls.AddRange(new Control[]
            {
                this.chkAutoWww, this.chkIncludeIpv6, this.btnBlockDomain, this.btnTestDns, this.btnPresets, this.btnImportTxt, this.btnExportTxt
            });

            var mnuPresetSocial = new ToolStripMenuItem("Social Media (Facebook, TikTok, Instagram, X)");
            mnuPresetSocial.Click += (s, e) => ApplyPreset("Social", new[] { "facebook.com", "fb.com", "instagram.com", "tiktok.com", "threads.net", "x.com", "twitter.com" });
            var mnuPresetVideo = new ToolStripMenuItem("Video & Streaming (YouTube, Twitch, Netflix)");
            mnuPresetVideo.Click += (s, e) => ApplyPreset("Video", new[] { "youtube.com", "youtu.be", "twitch.tv", "netflix.com" });
            var mnuPresetChat = new ToolStripMenuItem("Messaging & Chat (Zalo, Discord, WhatsApp)");
            mnuPresetChat.Click += (s, e) => ApplyPreset("Chat", new[] { "zalo.me", "chat.zalo.me", "discord.com", "web.whatsapp.com" });
            var mnuPresetGames = new ToolStripMenuItem("Gaming Portals (GameVui, TroChoiViet, Y8, Poki)");
            mnuPresetGames.Click += (s, e) => ApplyPreset("Gaming", new[] { "gamevui.vn", "trochoiviet.com", "y8.com", "poki.com" });
            var mnuPresetCommunity = new ToolStripMenuItem("Community: StevenBlack Ads + Malware List (Online)");
            mnuPresetCommunity.Click += this.mnuPresetCommunity_Click;
            this.presetsMenu.Items.AddRange(new ToolStripItem[] { mnuPresetSocial, mnuPresetVideo, mnuPresetChat, mnuPresetGames, new ToolStripSeparator(), mnuPresetCommunity });

            pnlBlockRow.Controls.Add(pnlTxtWrap);
            pnlBlockRow.Controls.Add(flowBlockBtns);

            this.cardBlockInput.Controls.Add(pnlBlockRow);
            this.cardBlockInput.Controls.Add(this.lblDomainInput);

            this.cardBlockedList.Dock = DockStyle.Fill;
            this.cardBlockedList.BackColor = Color.White;
            this.cardBlockedList.Padding = new Padding(14, 12, 14, 12);
            this.cardBlockedList.Paint += DrawCardBorder;
            this.cardBlockedList.Resize += InvalidateOnResize;

            var pnlBlockedHeaderRow = new Panel { Dock = DockStyle.Top, Height = 28, Padding = new Padding(0, 0, 0, 4) };

            this.lblBlockedHeader.Dock = DockStyle.Fill;
            this.lblBlockedHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBlockedHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBlockedHeader.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblBlockedHeader.UseMnemonic = false;
            this.lblBlockedHeader.Text = "Blocked domains in hosts (0):";

            var pnlFilterWrap = new Panel { Dock = DockStyle.Right, Width = 220 };
            this.lblFilter.Dock = DockStyle.Left;
            this.lblFilter.Width = 48;
            this.lblFilter.TextAlign = ContentAlignment.MiddleLeft;
            this.lblFilter.Font = new Font("Segoe UI", 8.5F);
            this.lblFilter.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblFilter.Text = "Filter:";
            this.txtBlockFilter.Dock = DockStyle.Fill;
            this.txtBlockFilter.Font = new Font("Consolas", 9F);
            this.txtBlockFilter.BorderStyle = BorderStyle.FixedSingle;
            this.txtBlockFilter.TextChanged += this.txtBlockFilter_TextChanged;
            pnlFilterWrap.Controls.Add(this.txtBlockFilter);
            pnlFilterWrap.Controls.Add(this.lblFilter);

            pnlBlockedHeaderRow.Controls.Add(this.lblBlockedHeader);
            pnlBlockedHeaderRow.Controls.Add(pnlFilterWrap);

            this.lstBlockedDomains.Dock = DockStyle.Fill;
            this.lstBlockedDomains.Font = new Font("Consolas", 9.5F);
            this.lstBlockedDomains.SelectionMode = SelectionMode.MultiExtended;
            this.lstBlockedDomains.BorderStyle = BorderStyle.None;

            this.pnlBlockedListFooter.Dock = DockStyle.Bottom;
            this.pnlBlockedListFooter.Height = 42;
            this.pnlBlockedListFooter.Padding = new Padding(0, 8, 0, 0);

            StyleActionBtn(this.btnSelectAllBlocked, "Select All", 0, 8, 92, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnSelectAllBlocked.Click += this.btnSelectAllBlocked_Click;

            StyleActionBtn(this.btnUnblockSelected, "Unblock Selected", 98, 8, 132, Color.FromArgb(22, 163, 74), Color.White);
            this.btnUnblockSelected.Click += this.btnUnblockSelected_Click;

            StyleActionBtn(this.btnUnblockAll, "Unblock All", 236, 8, 104, Color.FromArgb(234, 88, 12), Color.White);
            this.btnUnblockAll.Click += this.btnUnblockAll_Click;

            StyleActionBtn(this.btnToggleSafeSearch, "Enable SafeSearch", 346, 8, 150, Color.FromArgb(15, 118, 110), Color.White);
            this.btnToggleSafeSearch.Click += this.btnToggleSafeSearch_Click;

            this.pnlBlockedListFooter.Controls.AddRange(new Control[]
            {
                this.btnSelectAllBlocked, this.btnUnblockSelected, this.btnUnblockAll, this.btnToggleSafeSearch
            });

            this.cardBlockedList.Controls.Add(this.lstBlockedDomains);
            this.cardBlockedList.Controls.Add(pnlBlockedHeaderRow);
            this.cardBlockedList.Controls.Add(this.pnlBlockedListFooter);

            this.cardDohPolicy.Dock = DockStyle.Bottom;
            this.cardDohPolicy.Height = 70;
            this.cardDohPolicy.BackColor = Color.White;
            this.cardDohPolicy.Padding = new Padding(14, 12, 14, 12);
            this.cardDohPolicy.Paint += DrawCardBorder;
            this.cardDohPolicy.Resize += InvalidateOnResize;

            var pnlDohLeft = new Panel { Dock = DockStyle.Fill };

            this.lblDohTitle.Dock = DockStyle.Top;
            this.lblDohTitle.Height = 22;
            this.lblDohTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDohTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblDohTitle.UseMnemonic = false;
            this.lblDohTitle.Text = "Browser DNS-over-HTTPS (DoH) & URLBlocklist Policy";

            this.lblDohStatus.Dock = DockStyle.Fill;
            this.lblDohStatus.Font = new Font("Segoe UI", 8.5F);
            this.lblDohStatus.UseMnemonic = false;
            this.lblDohStatus.Text = "Checking...";

            pnlDohLeft.Controls.Add(this.lblDohStatus);
            pnlDohLeft.Controls.Add(this.lblDohTitle);

            var flowDohBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 6, 0, 0),
                Margin = new Padding(0)
            };

            StyleActionBtn(this.btnEnforceDohOff, "Disable Browser DoH", 0, 0, 148, Color.FromArgb(15, 23, 42), Color.White);
            this.btnEnforceDohOff.Margin = new Padding(0, 0, 6, 0);
            this.btnEnforceDohOff.Click += this.btnEnforceDohOff_Click;

            StyleActionBtn(this.btnResetDoh, "Reset Policies", 0, 0, 114, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnResetDoh.Margin = new Padding(0);
            this.btnResetDoh.Click += this.btnResetDoh_Click;

            flowDohBtns.Controls.Add(this.btnEnforceDohOff);
            flowDohBtns.Controls.Add(this.btnResetDoh);

            this.cardDohPolicy.Controls.Add(pnlDohLeft);
            this.cardDohPolicy.Controls.Add(flowDohBtns);

            Panel sp3 = Spacer(12);
            Panel sp4 = Spacer(12);
            sp4.Dock = DockStyle.Bottom;

            this.pageBlocker.Controls.Add(this.cardBlockedList);
            this.pageBlocker.Controls.Add(sp3);
            this.pageBlocker.Controls.Add(this.cardBlockInput);
            this.pageBlocker.Controls.Add(sp4);
            this.pageBlocker.Controls.Add(this.cardDohPolicy);

            // ═════════════════════════════════════════════════════════════════
            // PAGE 3: Backup Manager
            // ═════════════════════════════════════════════════════════════════
            this.pageBackups.Dock = DockStyle.Fill;
            this.pageBackups.Visible = false;

            this.cardBackupToolbar.Dock = DockStyle.Top;
            this.cardBackupToolbar.Height = 52;
            this.cardBackupToolbar.BackColor = Color.White;
            this.cardBackupToolbar.Paint += DrawCardBorder;

            StyleActionBtn(this.btnMgrBackupNow, "Create Backup", 12, 10, 120, Color.FromArgb(37, 99, 235), Color.White);
            this.btnMgrBackupNow.Click += this.btnBackup_Click;

            StyleActionBtn(this.btnMgrRestore, "Restore Selected", 138, 10, 126, Color.FromArgb(22, 163, 74), Color.White);
            this.btnMgrRestore.Enabled = false;
            this.btnMgrRestore.Click += this.btnMgrRestore_Click;

            StyleActionBtn(this.btnMgrCompare, "Compare with Current", 270, 10, 156, Color.FromArgb(15, 23, 42), Color.White);
            this.btnMgrCompare.Enabled = false;
            this.btnMgrCompare.Click += this.btnMgrCompare_Click;

            StyleActionBtn(this.btnMgrDelete, "Delete Selected", 432, 10, 118, Color.FromArgb(220, 38, 38), Color.White);
            this.btnMgrDelete.Enabled = false;
            this.btnMgrDelete.Click += this.btnMgrDelete_Click;

            StyleActionBtn(this.btnMgrOpenFolder, "Open Folder", 556, 10, 104, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnMgrOpenFolder.Click += this.btnMgrOpenFolder_Click;

            this.cardBackupToolbar.Controls.AddRange(new Control[]
            {
                this.btnMgrBackupNow, this.btnMgrRestore, this.btnMgrCompare, this.btnMgrDelete, this.btnMgrOpenFolder
            });

            this.cardBackupList.Dock = DockStyle.Fill;
            this.cardBackupList.BackColor = Color.White;
            this.cardBackupList.Padding = new Padding(10);
            this.cardBackupList.Paint += DrawCardBorder;

            this.colBakName.Text = "Backup File";
            this.colBakName.Width = 340;
            this.colBakDate.Text = "Modified";
            this.colBakDate.Width = 170;
            this.colBakSize.Text = "Size";
            this.colBakSize.Width = 90;

            this.lvBackups.Dock = DockStyle.Fill;
            this.lvBackups.View = View.Details;
            this.lvBackups.FullRowSelect = true;
            this.lvBackups.GridLines = true;
            this.lvBackups.MultiSelect = false;
            this.lvBackups.BorderStyle = BorderStyle.None;
            this.lvBackups.Font = new Font("Consolas", 9F);
            this.lvBackups.Columns.AddRange(new ColumnHeader[] { this.colBakName, this.colBakDate, this.colBakSize });
            this.lvBackups.SelectedIndexChanged += this.lvBackups_SelectedIndexChanged;
            this.cardBackupList.Controls.Add(this.lvBackups);

            this.cardBackupPreview.Dock = DockStyle.Bottom;
            this.cardBackupPreview.Height = 180;
            this.cardBackupPreview.BackColor = Color.White;
            this.cardBackupPreview.Padding = new Padding(12);
            this.cardBackupPreview.Paint += DrawCardBorder;

            this.lblPreviewHeader.Dock = DockStyle.Top;
            this.lblPreviewHeader.Height = 22;
            this.lblPreviewHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPreviewHeader.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblPreviewHeader.Text = "Backup Preview";

            this.txtBackupPreview.Dock = DockStyle.Fill;
            this.txtBackupPreview.Multiline = true;
            this.txtBackupPreview.ReadOnly = true;
            this.txtBackupPreview.ScrollBars = ScrollBars.Both;
            this.txtBackupPreview.WordWrap = false;
            this.txtBackupPreview.BorderStyle = BorderStyle.None;
            this.txtBackupPreview.BackColor = Color.White;
            this.txtBackupPreview.Font = new Font("Consolas", 9F);

            this.cardBackupPreview.Controls.Add(this.txtBackupPreview);
            this.cardBackupPreview.Controls.Add(this.lblPreviewHeader);

            Panel sp5 = Spacer(12);
            Panel sp6 = Spacer(12);
            sp6.Dock = DockStyle.Bottom;

            this.pageBackups.Controls.Add(this.cardBackupList);
            this.pageBackups.Controls.Add(sp5);
            this.pageBackups.Controls.Add(this.cardBackupToolbar);
            this.pageBackups.Controls.Add(sp6);
            this.pageBackups.Controls.Add(this.cardBackupPreview);

            // ═════════════════════════════════════════════════════════════════
            // PAGE 4: App / Game Blocker (Offline .exe + Folder Watcher)
            // ═════════════════════════════════════════════════════════════════
            this.pageApps.Dock = DockStyle.Fill;
            this.pageApps.Visible = false;

            this.cardAppInput.Dock = DockStyle.Top;
            this.cardAppInput.Height = 80;
            this.cardAppInput.BackColor = Color.White;
            this.cardAppInput.Padding = new Padding(14, 10, 14, 10);
            this.cardAppInput.Paint += DrawCardBorder;
            this.cardAppInput.Resize += InvalidateOnResize;

            this.lblExeInput.Dock = DockStyle.Top;
            this.lblExeInput.Height = 22;
            this.lblExeInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblExeInput.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblExeInput.UseMnemonic = false;
            this.lblExeInput.Text = "Block offline game or app .exe system-wide (IFEO — works even when Hosts Guard is closed):";

            var pnlExeRow = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 0) };
            var pnlExeTxtWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 10, 0) };
            this.txtExeName.Dock = DockStyle.Top;
            this.txtExeName.Font = new Font("Consolas", 10F);
            this.txtExeName.BorderStyle = BorderStyle.FixedSingle;
            this.txtExeName.KeyDown += this.txtExeName_KeyDown;
            pnlExeTxtWrap.Controls.Add(this.txtExeName);

            var flowExeBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0)
            };

            StyleActionBtn(this.btnBrowseExe, "Browse .exe...", 0, 0, 106, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnBrowseExe.Margin = new Padding(0, 0, 6, 0);
            this.btnBrowseExe.Click += this.btnBrowseExe_Click;

            StyleActionBtn(this.btnBlockExe, "Block .exe", 0, 0, 96, Color.FromArgb(220, 38, 38), Color.White);
            this.btnBlockExe.Margin = new Padding(0);
            this.btnBlockExe.Click += this.btnBlockExe_Click;

            flowExeBtns.Controls.Add(this.btnBrowseExe);
            flowExeBtns.Controls.Add(this.btnBlockExe);

            pnlExeRow.Controls.Add(pnlExeTxtWrap);
            pnlExeRow.Controls.Add(flowExeBtns);
            this.cardAppInput.Controls.Add(pnlExeRow);
            this.cardAppInput.Controls.Add(this.lblExeInput);

            this.cardBlockedExes.Dock = DockStyle.Fill;
            this.cardBlockedExes.BackColor = Color.White;
            this.cardBlockedExes.Padding = new Padding(14, 12, 14, 12);
            this.cardBlockedExes.Paint += DrawCardBorder;
            this.cardBlockedExes.Resize += InvalidateOnResize;

            this.lblBlockedExesHeader.Dock = DockStyle.Top;
            this.lblBlockedExesHeader.Height = 24;
            this.lblBlockedExesHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBlockedExesHeader.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblBlockedExesHeader.UseMnemonic = false;
            this.lblBlockedExesHeader.Text = "Blocked executables (IFEO) (0):";

            this.lstBlockedExes.Dock = DockStyle.Fill;
            this.lstBlockedExes.Font = new Font("Consolas", 9.5F);
            this.lstBlockedExes.SelectionMode = SelectionMode.MultiExtended;
            this.lstBlockedExes.BorderStyle = BorderStyle.None;

            this.pnlBlockedExesFooter.Dock = DockStyle.Bottom;
            this.pnlBlockedExesFooter.Height = 42;
            this.pnlBlockedExesFooter.Padding = new Padding(0, 8, 0, 0);

            StyleActionBtn(this.btnUnblockExe, "Unblock Selected", 0, 8, 132, Color.FromArgb(22, 163, 74), Color.White);
            this.btnUnblockExe.Click += this.btnUnblockExe_Click;

            StyleActionBtn(this.btnUnblockAllExes, "Unblock All", 138, 8, 104, Color.FromArgb(234, 88, 12), Color.White);
            this.btnUnblockAllExes.Click += this.btnUnblockAllExes_Click;

            this.pnlBlockedExesFooter.Controls.Add(this.btnUnblockExe);
            this.pnlBlockedExesFooter.Controls.Add(this.btnUnblockAllExes);

            this.cardBlockedExes.Controls.Add(this.lstBlockedExes);
            this.cardBlockedExes.Controls.Add(this.lblBlockedExesHeader);
            this.cardBlockedExes.Controls.Add(this.pnlBlockedExesFooter);

            this.cardFolderWatcher.Dock = DockStyle.Bottom;
            this.cardFolderWatcher.Height = 166;
            this.cardFolderWatcher.BackColor = Color.White;
            this.cardFolderWatcher.Padding = new Padding(14, 12, 14, 12);
            this.cardFolderWatcher.Paint += DrawCardBorder;
            this.cardFolderWatcher.Resize += InvalidateOnResize;

            this.lblBlockedFoldersHeader.Dock = DockStyle.Top;
            this.lblBlockedFoldersHeader.Height = 24;
            this.lblBlockedFoldersHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBlockedFoldersHeader.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblBlockedFoldersHeader.UseMnemonic = false;
            this.lblBlockedFoldersHeader.Text = "Blocked game folders (blocks renamed .exe inside folder while Tray Watcher is enabled):";

            this.lstBlockedFolders.Dock = DockStyle.Fill;
            this.lstBlockedFolders.Font = new Font("Consolas", 9F);
            this.lstBlockedFolders.BorderStyle = BorderStyle.None;

            this.pnlFolderWatcherFooter.Dock = DockStyle.Bottom;
            this.pnlFolderWatcherFooter.Height = 42;
            this.pnlFolderWatcherFooter.Padding = new Padding(0, 8, 0, 0);

            StyleActionBtn(this.btnAddGameFolder, "Add Game Folder...", 0, 8, 138, Color.FromArgb(37, 99, 235), Color.White);
            this.btnAddGameFolder.Click += this.btnAddGameFolder_Click;

            StyleActionBtn(this.btnRemoveGameFolder, "Remove Folder", 144, 8, 118, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnRemoveGameFolder.Click += this.btnRemoveGameFolder_Click;

            this.chkFolderWatcher.AutoSize = true;
            this.chkFolderWatcher.Location = new Point(276, 15);
            this.chkFolderWatcher.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.chkFolderWatcher.Text = "Enable Folder Watcher (auto-close games in Tray)";
            this.chkFolderWatcher.CheckedChanged += this.chkFolderWatcher_CheckedChanged;

            this.pnlFolderWatcherFooter.Controls.Add(this.btnAddGameFolder);
            this.pnlFolderWatcherFooter.Controls.Add(this.btnRemoveGameFolder);
            this.pnlFolderWatcherFooter.Controls.Add(this.chkFolderWatcher);

            this.cardFolderWatcher.Controls.Add(this.lstBlockedFolders);
            this.cardFolderWatcher.Controls.Add(this.lblBlockedFoldersHeader);
            this.cardFolderWatcher.Controls.Add(this.pnlFolderWatcherFooter);

            this.tmrFolderWatcher.Interval = 1500;
            this.tmrFolderWatcher.Tick += this.tmrFolderWatcher_Tick;

            Panel sp7 = Spacer(12);
            Panel sp8 = Spacer(12);
            sp8.Dock = DockStyle.Bottom;

            this.pageApps.Controls.Add(this.cardBlockedExes);
            this.pageApps.Controls.Add(sp7);
            this.pageApps.Controls.Add(this.cardAppInput);
            this.pageApps.Controls.Add(sp8);
            this.pageApps.Controls.Add(this.cardFolderWatcher);

            this.pnlPagesHost.Controls.Add(this.pageHosts);
            this.pnlPagesHost.Controls.Add(this.pageBlocker);
            this.pnlPagesHost.Controls.Add(this.pageBackups);
            this.pnlPagesHost.Controls.Add(this.pageApps);

            // ═════════════════════════════════════════════════════════════════
            // PAGE 5: Network Repair & Settings
            // ═════════════════════════════════════════════════════════════════
            this.pageRepair.Dock = DockStyle.Fill;
            this.pageRepair.Visible = false;

            this.cardRepairActions.Dock = DockStyle.Top;
            this.cardRepairActions.Height = 116;
            this.cardRepairActions.BackColor = Color.White;
            this.cardRepairActions.Padding = new Padding(14, 12, 14, 12);
            this.cardRepairActions.Paint += DrawCardBorder;
            this.cardRepairActions.Resize += InvalidateOnResize;

            this.lblRepairTitle.Dock = DockStyle.Top;
            this.lblRepairTitle.Height = 24;
            this.lblRepairTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRepairTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblRepairTitle.UseMnemonic = false;
            this.lblRepairTitle.Text = "Basic Network & System Repair Actions (select items to reset):";

            var flowRepairChecks = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                Padding = new Padding(0, 6, 0, 0)
            };

            this.chkRepairProxy.AutoSize = true;
            this.chkRepairProxy.Checked = true;
            this.chkRepairProxy.Font = new Font("Segoe UI", 9F);
            this.chkRepairProxy.Text = "Reset Proxy (IE / WinHTTP)";
            this.chkRepairProxy.Margin = new Padding(0, 4, 24, 6);

            this.chkRepairWinsock.AutoSize = true;
            this.chkRepairWinsock.Checked = false;
            this.chkRepairWinsock.Font = new Font("Segoe UI", 9F);
            this.chkRepairWinsock.Text = "Reset Winsock";
            this.chkRepairWinsock.Margin = new Padding(0, 4, 24, 6);

            this.chkRepairTcpIp.AutoSize = true;
            this.chkRepairTcpIp.Checked = false;
            this.chkRepairTcpIp.Font = new Font("Segoe UI", 9F);
            this.chkRepairTcpIp.Text = "Reset TCP/IP";
            this.chkRepairTcpIp.Margin = new Padding(0, 4, 24, 6);

            flowRepairChecks.Controls.AddRange(new Control[]
            {
                this.chkRepairProxy, this.chkRepairWinsock, this.chkRepairTcpIp
            });

            var pnlRepairBtnRow = new Panel { Dock = DockStyle.Bottom, Height = 36 };
            StyleActionBtn(this.btnRunRepairs, "Run Selected Repairs", 0, 2, 176, Color.FromArgb(37, 99, 235), Color.White);
            this.btnRunRepairs.Click += this.btnRunRepairs_Click;
            pnlRepairBtnRow.Controls.Add(this.btnRunRepairs);

            this.cardRepairActions.Controls.Add(flowRepairChecks);
            this.cardRepairActions.Controls.Add(this.lblRepairTitle);
            this.cardRepairActions.Controls.Add(pnlRepairBtnRow);

            this.cardActivityLog.Dock = DockStyle.Fill;
            this.cardActivityLog.BackColor = Color.White;
            this.cardActivityLog.Padding = new Padding(14, 12, 14, 12);
            this.cardActivityLog.Paint += DrawCardBorder;
            this.cardActivityLog.Resize += InvalidateOnResize;

            var pnlLogHeaderRow = new Panel { Dock = DockStyle.Top, Height = 34, Padding = new Padding(0, 0, 0, 6) };
            this.lblLogHeader.Dock = DockStyle.Fill;
            this.lblLogHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.lblLogHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblLogHeader.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblLogHeader.Text = "Activity Log (newest first):";

            StyleActionBtn(this.btnRefreshLog, "Refresh Log", 0, 0, 96, Color.FromArgb(248, 250, 252), Color.FromArgb(30, 41, 59));
            this.btnRefreshLog.Height = 26;
            this.btnRefreshLog.Dock = DockStyle.Right;
            this.btnRefreshLog.Click += (s, e) => RefreshActivityLog();

            pnlLogHeaderRow.Controls.Add(this.lblLogHeader);
            pnlLogHeaderRow.Controls.Add(this.btnRefreshLog);

            this.txtActivityLog.Dock = DockStyle.Fill;
            this.txtActivityLog.Multiline = true;
            this.txtActivityLog.ReadOnly = true;
            this.txtActivityLog.ScrollBars = ScrollBars.Both;
            this.txtActivityLog.WordWrap = false;
            this.txtActivityLog.BorderStyle = BorderStyle.None;
            this.txtActivityLog.BackColor = Color.White;
            this.txtActivityLog.Font = new Font("Consolas", 9F);

            this.cardActivityLog.Controls.Add(this.txtActivityLog);
            this.cardActivityLog.Controls.Add(pnlLogHeaderRow);

            this.cardSettingsUninstall.Dock = DockStyle.Bottom;
            this.cardSettingsUninstall.Height = 56;
            this.cardSettingsUninstall.BackColor = Color.White;
            this.cardSettingsUninstall.Padding = new Padding(14, 10, 14, 10);
            this.cardSettingsUninstall.Paint += DrawCardBorder;
            this.cardSettingsUninstall.Resize += InvalidateOnResize;

            this.chkRememberUi.Dock = DockStyle.Fill;
            this.chkRememberUi.Checked = true;
            this.chkRememberUi.Font = new Font("Segoe UI", 9F);
            this.chkRememberUi.UseMnemonic = false;
            this.chkRememberUi.Text = "Remember window size & Dark Mode on next startup";

            StyleActionBtn(this.btnCleanUninstall, "Clean Uninstall (Reset All)", 0, 0, 196, Color.FromArgb(220, 38, 38), Color.White);
            this.btnCleanUninstall.Dock = DockStyle.Right;
            this.btnCleanUninstall.Click += this.btnCleanUninstall_Click;

            this.cardSettingsUninstall.Controls.Add(this.chkRememberUi);
            this.cardSettingsUninstall.Controls.Add(this.btnCleanUninstall);

            Panel sp9 = Spacer(12);
            Panel sp10 = Spacer(12);
            sp10.Dock = DockStyle.Bottom;

            this.pageRepair.Controls.Add(this.cardActivityLog);
            this.pageRepair.Controls.Add(sp9);
            this.pageRepair.Controls.Add(this.cardRepairActions);
            this.pageRepair.Controls.Add(sp10);
            this.pageRepair.Controls.Add(this.cardSettingsUninstall);

            this.pnlPagesHost.Controls.Add(this.pageRepair);

            this.pnlMain.Controls.Add(this.pnlPagesHost);
            this.pnlMain.Controls.Add(this.pnlPageHeader);
            this.pnlMain.Controls.Add(this.pnlFooter);

            // ═════════════════════════════════════════════════════════════════
            // SYSTEM TRAY
            // ═════════════════════════════════════════════════════════════════
            this.mnuTrayOpen.Text = "Open Hosts Guard";
            this.mnuTrayOpen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.mnuTrayOpen.Click += this.mnuTrayOpen_Click;

            this.mnuTrayCheckUpdates.Text = "Check for Updates...";
            this.mnuTrayCheckUpdates.Click += this.btnCheckUpdates_Click;

            this.mnuTrayFlushDns.Text = "Flush DNS Cache";
            this.mnuTrayFlushDns.Click += this.btnFlushDns_Click;

            this.mnuTrayRestoreDefault.Text = "Restore Default Hosts";
            this.mnuTrayRestoreDefault.Click += this.btnRestoreDefault_Click;

            this.mnuTrayExit.Text = "Exit";
            this.mnuTrayExit.Click += this.mnuTrayExit_Click;

            this.trayMenu.Items.AddRange(new ToolStripItem[]
            {
                this.mnuTrayOpen,
                this.mnuTrayCheckUpdates,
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

            // ═════════════════════════════════════════════════════════════════
            // TOOLTIPS
            // ═════════════════════════════════════════════════════════════════
            this.toolTip.SetToolTip(this.btnNavHosts, "View, edit, back up, and restore the Windows hosts file");
            this.toolTip.SetToolTip(this.btnNavBlocker, "Block/unblock domains, import/export .txt lists, and manage browser DoH");
            this.toolTip.SetToolTip(this.btnNavApps, "Block offline games and .exe apps via IFEO or folder watcher");
            this.toolTip.SetToolTip(this.btnNavRepair, "Reset Proxy, Winsock, TCP/IP, view activity log, or clean uninstall");
            this.toolTip.SetToolTip(this.btnNavBackups, "Manage saved .bak snapshots in %ProgramData%");
            this.toolTip.SetToolTip(this.btnLanguage, "Switch interface language between English and Tiếng Việt");
            this.toolTip.SetToolTip(this.btnCheckUpdates, "Check GitHub Releases for a newer version of Hosts Guard");
            this.toolTip.SetToolTip(this.btnToggleTheme, "Switch between Light and Dark mode");
            this.toolTip.SetToolTip(this.btnHideToTray, "Minimize Hosts Guard to the system tray (Global Hotkey: Ctrl+Alt+Shift+H)");

            this.toolTip.SetToolTip(this.chkEditMode, "Unlock the editor below to manually edit the hosts file");
            this.toolTip.SetToolTip(this.btnSaveHosts, "Atomically save manual edits to hosts and flush DNS cache (Ctrl+S)");
            this.toolTip.SetToolTip(this.btnBackup, "Create a timestamped backup snapshot in secured %ProgramData%");
            this.toolTip.SetToolTip(this.btnRestoreDefault, "Restore Windows default hosts (auto-snapshots current file first)");
            this.toolTip.SetToolTip(this.btnFlushDns, "Flush Windows DNS resolver cache immediately (DnsFlushResolverCache)");
            this.toolTip.SetToolTip(this.btnToggleReadOnly, "Toggle Read-Only protection attribute on the hosts file");
            this.toolTip.SetToolTip(this.btnHealthCheck, "Scan hosts for suspicious custom IP redirects, duplicates, and malformed lines");
            this.toolTip.SetToolTip(this.btnCleanDupes, "Remove duplicate hosts entries while preserving comments");
            this.toolTip.SetToolTip(this.txtHostsSearch, "Search text inside the hosts file (Ctrl+F, press Enter for next match)");
            this.toolTip.SetToolTip(this.btnOpenHostsFolder, "Open C:\\Windows\\System32\\drivers\\etc in Explorer");
            this.toolTip.SetToolTip(this.btnRefresh, "Reload hosts file, backup list, and browser policy status (F5)");
            this.toolTip.SetToolTip(this.cboBackups, "Select a backup snapshot to restore");
            this.toolTip.SetToolTip(this.btnRestoreSelected, "Restore hosts from the selected backup (auto-snapshots current file first)");

            this.toolTip.SetToolTip(this.txtDomainInput, "Enter one or more domains separated by commas or semicolons, then press Enter");
            this.toolTip.SetToolTip(this.chkAutoWww, "Automatically include www.<domain> when blocking root domains");
            this.toolTip.SetToolTip(this.chkIncludeIpv6, "Also add IPv6 sinkhole (:: <domain>) for networks with IPv6 enabled");
            this.toolTip.SetToolTip(this.btnBlockDomain, "Add 0.0.0.0 entries for the entered domain(s) and flush DNS");
            this.toolTip.SetToolTip(this.btnTestDns, "Test how Windows currently resolves the entered or selected domain");
            this.toolTip.SetToolTip(this.btnPresets, "Quickly block common categories (Social Media, Video, Chat, Gaming)");
            this.toolTip.SetToolTip(this.txtBlockFilter, "Filter the blocked domains list in real time");
            this.toolTip.SetToolTip(this.btnImportTxt, "Import domains from .txt file(s) (# comments supported, UTF-8 or ANSI)");
            this.toolTip.SetToolTip(this.btnExportTxt, "Export currently blocked domains to a .txt file");
            this.toolTip.SetToolTip(this.lstBlockedDomains, "Select domains to unblock (Ctrl/Shift for multi-select)");
            this.toolTip.SetToolTip(this.btnSelectAllBlocked, "Select all blocked domains in the list");
            this.toolTip.SetToolTip(this.btnUnblockSelected, "Remove selected domains from hosts and flush DNS");
            this.toolTip.SetToolTip(this.btnUnblockAll, "Remove all blocked domain entries from hosts");
            this.toolTip.SetToolTip(this.btnToggleSafeSearch, "Enforce or disable SafeSearch for Google & Bing via hosts");
            this.toolTip.SetToolTip(this.btnEnforceDohOff, "Disable DNS-over-HTTPS in Chrome, Edge, CocCoc, Brave & Firefox so hosts is respected");
            this.toolTip.SetToolTip(this.btnResetDoh, "Remove DoH and URLBlocklist policy overrides from supported browsers");

            this.toolTip.SetToolTip(this.btnMgrBackupNow, "Create a new timestamped backup of the current hosts file");
            this.toolTip.SetToolTip(this.btnMgrRestore, "Restore hosts from the selected backup file");
            this.toolTip.SetToolTip(this.btnMgrCompare, "Compare the selected backup against the current hosts file");
            this.toolTip.SetToolTip(this.btnMgrDelete, "Permanently delete the selected backup file");
            this.toolTip.SetToolTip(this.btnMgrOpenFolder, "Open %ProgramData%\\HostsFileRecoveryTool\\Backups in Explorer");

            this.toolTip.SetToolTip(this.txtExeName, "Enter an executable name (e.g. gta_sa.exe) or browse for it");
            this.toolTip.SetToolTip(this.btnBrowseExe, "Pick an .exe game or application to block");
            this.toolTip.SetToolTip(this.btnBlockExe, "Block the .exe system-wide using Windows IFEO (no background process needed)");
            this.toolTip.SetToolTip(this.btnUnblockExe, "Remove IFEO block for selected .exe entries");
            this.toolTip.SetToolTip(this.btnUnblockAllExes, "Remove all Hosts Guard IFEO blocks");
            this.toolTip.SetToolTip(this.btnAddGameFolder, "Add a game folder to block all .exe files inside it");
            this.toolTip.SetToolTip(this.btnRemoveGameFolder, "Remove the selected folder from the watcher list");
            this.toolTip.SetToolTip(this.chkFolderWatcher, "Continuously monitor and close games launched from blocked folders while running");
            this.toolTip.SetToolTip(this.chkRepairProxy, "Disable IE/Windows proxy and reset WinHTTP proxy (fixes adware proxy hijacks)");
            this.toolTip.SetToolTip(this.chkRepairWinsock, "Reset Windows Winsock catalog (netsh winsock reset)");
            this.toolTip.SetToolTip(this.chkRepairTcpIp, "Reset Windows TCP/IP stack (netsh int ip reset)");
            this.toolTip.SetToolTip(this.btnRunRepairs, "Execute the selected network and policy repair actions");
            this.toolTip.SetToolTip(this.btnRefreshLog, "Reload recent Hosts Guard activity entries");
            this.toolTip.SetToolTip(this.txtActivityLog, "Recent hosts and network repair actions stored in %ProgramData%");
            this.toolTip.SetToolTip(this.chkRememberUi, "Save window size, Dark Mode, and Language across restarts");
            this.toolTip.SetToolTip(this.btnCleanUninstall, "Restore default hosts, remove all Hosts Guard IFEO/DoH policies, and delete %ProgramData% data");

            // ═════════════════════════════════════════════════════════════════
            // FORM
            // ═════════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.KeyPreview = true;
            this.KeyDown += this.Form1_KeyDown;
            this.ClientSize = new Size(1080, 650);
            this.MinimumSize = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "Form1";
            this.Text = "Hosts Guard — Recovery & Policy Manager";
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlSidebarBottom.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlPageHeader.ResumeLayout(false);
            this.pnlPageHeader.PerformLayout();
            this.pnlPagesHost.ResumeLayout(false);
            this.pageHosts.ResumeLayout(false);
            this.cardHostsToolbar.ResumeLayout(false);
            this.cardHostsEditor.ResumeLayout(false);
            this.cardHostsEditor.PerformLayout();
            this.cardQuickRestore.ResumeLayout(false);
            this.cardQuickRestore.PerformLayout();
            this.pageBlocker.ResumeLayout(false);
            this.cardBlockInput.ResumeLayout(false);
            this.cardBlockInput.PerformLayout();
            this.cardBlockedList.ResumeLayout(false);
            this.pnlBlockedListFooter.ResumeLayout(false);
            this.cardDohPolicy.ResumeLayout(false);
            this.cardDohPolicy.PerformLayout();
            this.pageBackups.ResumeLayout(false);
            this.cardBackupToolbar.ResumeLayout(false);
            this.cardBackupList.ResumeLayout(false);
            this.cardBackupPreview.ResumeLayout(false);
            this.cardBackupPreview.PerformLayout();
            this.pageApps.ResumeLayout(false);
            this.cardAppInput.ResumeLayout(false);
            this.cardAppInput.PerformLayout();
            this.cardBlockedExes.ResumeLayout(false);
            this.pnlBlockedExesFooter.ResumeLayout(false);
            this.cardFolderWatcher.ResumeLayout(false);
            this.pnlFolderWatcherFooter.ResumeLayout(false);
            this.pnlFolderWatcherFooter.PerformLayout();
            this.pageRepair.ResumeLayout(false);
            this.cardRepairActions.ResumeLayout(false);
            this.cardActivityLog.ResumeLayout(false);
            this.cardActivityLog.PerformLayout();
            this.cardSettingsUninstall.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Color.Transparent };
        }

        private static void StyleNavButton(Button btn, string text, int top)
        {
            btn.Location = new Point(0, top);
            btn.Size = new Size(220, 42);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 40, 48);
            btn.BackColor = Color.FromArgb(22, 27, 34);
            btn.ForeColor = Color.FromArgb(177, 186, 196);
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.UseMnemonic = false;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(22, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
        }

        private static void StyleActionBtn(Button btn, string text, int x, int y, int width, Color backColor, Color foreColor)
        {
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 32);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            bool isLight = backColor.R > 220 && backColor.G > 220 && backColor.B > 220;
            btn.Font = new Font("Segoe UI", 9F, isLight ? FontStyle.Regular : FontStyle.Bold);
            btn.FlatAppearance.BorderSize = isLight ? 1 : 0;
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.Cursor = Cursors.Hand;
        }

        private static void InvalidateOnResize(object sender, System.EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        private static void DrawCardBorder(object sender, PaintEventArgs e)
        {
            var c = (Control)sender;
            using (var pen = new Pen(Color.FromArgb(220, 227, 236)))
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
        }

        private static void DrawBottomDivider(object sender, PaintEventArgs e)
        {
            var c = (Control)sender;
            using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                e.Graphics.DrawLine(pen, 0, c.Height - 1, c.Width, c.Height - 1);
        }

        private static void DrawTopDivider(object sender, PaintEventArgs e)
        {
            var c = (Control)sender;
            using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                e.Graphics.DrawLine(pen, 0, 0, c.Width, 0);
        }

        #endregion

        private ToolTip toolTip;

        private Panel pnlSidebar;
        private Panel pnlBrand;
        private Label lblBrandTitle;
        private Label lblBrandSub;
        private Button btnNavHosts;
        private Button btnNavBlocker;
        private Button btnNavApps;
        private Button btnNavRepair;
        private Button btnNavBackups;
        private Panel pnlNavIndicator;
        private Panel pnlSidebarBottom;
        private Label lblStatus;
        private Button btnLanguage;
        private ContextMenuStrip langMenu;
        private Button btnCheckUpdates;
        private Button btnToggleTheme;
        private Button btnHideToTray;

        private Panel pnlMain;
        private Panel pnlPageHeader;
        private Label lblPageTitle;
        private Label lblPageDesc;
        private Panel pnlPagesHost;

        private Panel pageHosts;
        private Panel cardHostsToolbar;
        private CheckBox chkEditMode;
        private Button btnSaveHosts;
        private Button btnBackup;
        private Button btnRestoreDefault;
        private Button btnFlushDns;
        private Button btnToggleReadOnly;
        private Button btnHealthCheck;
        private Button btnCleanDupes;
        private Button btnOpenHostsFolder;
        private Button btnRefresh;
        private Panel cardHostsEditor;
        private Panel pnlHostsSearch;
        private Label lblSearchHosts;
        private TextBox txtHostsSearch;
        private Button btnHostsFindNext;
        private TextBox txtHostsContent;
        private Panel cardQuickRestore;
        private Label lblBackupList;
        private ComboBox cboBackups;
        private Button btnRestoreSelected;

        private Panel pageBlocker;
        private Panel cardBlockInput;
        private Label lblDomainInput;
        private TextBox txtDomainInput;
        private CheckBox chkAutoWww;
        private CheckBox chkIncludeIpv6;
        private Button btnBlockDomain;
        private Button btnTestDns;
        private Button btnPresets;
        private ContextMenuStrip presetsMenu;
        private Button btnImportTxt;
        private Button btnExportTxt;
        private Panel cardBlockedList;
        private Label lblBlockedHeader;
        private Label lblFilter;
        private TextBox txtBlockFilter;
        private ListBox lstBlockedDomains;
        private Panel pnlBlockedListFooter;
        private Button btnSelectAllBlocked;
        private Button btnUnblockSelected;
        private Button btnUnblockAll;
        private Button btnToggleSafeSearch;
        private Panel cardDohPolicy;
        private Label lblDohTitle;
        private Label lblDohStatus;
        private Button btnEnforceDohOff;
        private Button btnResetDoh;

        private Panel pageBackups;
        private Panel cardBackupToolbar;
        private Button btnMgrBackupNow;
        private Button btnMgrRestore;
        private Button btnMgrCompare;
        private Button btnMgrDelete;
        private Button btnMgrOpenFolder;
        private Panel cardBackupList;
        private ListView lvBackups;
        private ColumnHeader colBakName;
        private ColumnHeader colBakDate;
        private ColumnHeader colBakSize;
        private Panel cardBackupPreview;
        private Label lblPreviewHeader;
        private TextBox txtBackupPreview;

        private Panel pageApps;
        private Panel cardAppInput;
        private Label lblExeInput;
        private TextBox txtExeName;
        private Button btnBrowseExe;
        private Button btnBlockExe;
        private Panel cardBlockedExes;
        private Label lblBlockedExesHeader;
        private ListBox lstBlockedExes;
        private Panel pnlBlockedExesFooter;
        private Button btnUnblockExe;
        private Button btnUnblockAllExes;
        private Panel cardFolderWatcher;
        private Label lblBlockedFoldersHeader;
        private ListBox lstBlockedFolders;
        private Panel pnlFolderWatcherFooter;
        private Button btnAddGameFolder;
        private Button btnRemoveGameFolder;
        private CheckBox chkFolderWatcher;
        private Timer tmrFolderWatcher;

        private Panel pageRepair;
        private Panel cardRepairActions;
        private Label lblRepairTitle;
        private CheckBox chkRepairProxy;
        private CheckBox chkRepairWinsock;
        private CheckBox chkRepairTcpIp;
        private Button btnRunRepairs;
        private Panel cardActivityLog;
        private Label lblLogHeader;
        private Button btnRefreshLog;
        private TextBox txtActivityLog;
        private Panel cardSettingsUninstall;
        private CheckBox chkRememberUi;
        private Button btnCleanUninstall;

        private Panel pnlFooter;
        private Label lblFooterMsg;
        private Label lblFooterPath;

        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem mnuTrayOpen;
        private ToolStripMenuItem mnuTrayCheckUpdates;
        private ToolStripMenuItem mnuTrayFlushDns;
        private ToolStripMenuItem mnuTrayRestoreDefault;
        private ToolStripMenuItem mnuTrayExit;
    }
}
