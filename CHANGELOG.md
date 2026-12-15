# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

---

## [1.4.8]

### Fixed
- **Toolbar Wrapping Height**: Automatically resize `cardHostsToolbar` height to match wrapped button rows so row 2 (`Folder` / `Refresh`) is never clipped.
- **Full Tooltip & Dark Mode Sync**: Translated all tooltips into Vietnamese when `Tiếng Việt` is selected, translated `Find`/`Find Next`/`Filter`/`Lock Hosts` labels, and themed secondary buttons in Dark Mode.

---

## [1.4.7]

### Added
- **Bilingual Language Selector (`English` / `Tiếng Việt`)**: Added language switcher menu in the left sidebar, persisted in `settings.ini`.
- **Network Repair ToolTips**: Added descriptive tooltips to all checkboxes, activity log controls, and settings in *Network Repair & Settings*.

---

## [1.4.6]

### Changed
- **Direct Single-`.exe` Auto-Update**: Replaced `.zip` packaging with direct `Hosts.File.Recovery.Tool.exe` + `SHA256SUMS.txt` download and SHA-256 verification.

---

## [1.4.5]

### Fixed
- **GitHub API 403 Rate-Limit Fallback (`Services/UpdateService.cs`)**: Automatically falls back to `https://github.com/.../releases/latest` redirect resolution when `api.github.com` returns HTTP `403` (60 req/hr unauthenticated limit).

---

## [1.4.4]

### Added
- **Network Repair & Settings Page (`Services/NetworkRepairHelper.cs`)**:
  - **1-Click Network Repair**: Checkable repair actions for *Reset Proxy (IE / WinHTTP)*, *Flush DNS Cache*, *Reset Winsock*, *Reset TCP/IP*, *Reset Browser DoH & URLBlocklist*, and *Remove Hosts Guard IFEO Blocks*.
  - **Activity Log**: Records hosts updates and repair operations to `%ProgramData%\HostsFileRecoveryTool\activity.log` with an in-app viewer.
  - **Remember Window Size & Dark Mode**: Persists theme and window dimensions across restarts (`settings.ini`).
  - **Clean Uninstall**: One-click reset restoring default `hosts`, removing all Hosts Guard IFEO/DoH policies, and deleting `%ProgramData%\HostsFileRecoveryTool`.

---

## [1.4.3]

### Added
- **Auto-Update via GitHub Releases (`Services/UpdateService.cs`)**:
  - Added **Check for Updates** button in the Sidebar and **Check for Updates...** in the System Tray menu.
  - Enforces HTTPS + trusted GitHub redirect allowlist (`github.com`, `*.githubusercontent.com`), verifies `SHA256SUMS.txt` before extracting, and blocks Zip-Slip & Zip-Bomb archives.
  - Releases the single-instance `Mutex` before restarting and cleans up `.old` binary on next launch.
  - Added `--self-test` CLI flag covering version parsing, release parsing, SHA-256 verification, and Zip-Slip rejection.
  - Updated CI workflow to publish `HostsGuard-v{ver}-win-x64.zip` and `SHA256SUMS.txt` on `v*` tags.

---

## [1.4.2]

### Added
- **Custom App Icon (`app.ico`)**: Designed a modern multi-resolution Windows 11 Fluent shield-and-lock icon (`16px`–`256px`) and wired it to the `.exe`, window titlebar, taskbar, and System Tray.

---

## [1.4.1]

### Fixed
- **Sidebar Version Sync**: Dynamically read `AssemblyVersion` (`v1.4.1`) instead of hardcoded `v1.2` in the sidebar header.

---

## [1.4.0]

### Added
- **App / Game Blocker (Offline Games & Executables)**:
  - **System-Wide `.exe` Blocking via Windows IFEO**: Blocks specified `.exe` files instantaneously at launch without requiring Hosts Guard to stay open, tagged cleanly with `HostsGuardBlocked` so only app-created rules are managed.
  - **Game Folder Process Watcher**: Add entire game folders and enable the Tray Folder Watcher (`1.5s` interval) to automatically terminate renamed `.exe` games launched from blocked directories.
  - **Protected System Process Whitelist**: Prevents accidentally blocking critical Windows executables (`explorer.exe`, `svchost.exe`, `winlogon.exe`, `cmd.exe`, etc.).

---

## [1.3.0]

### Added
- **Hosts Health Check & Duplicate Cleaner**: Scan `hosts` for suspicious non-sinkhole IP redirects, duplicates, and malformed lines (`Health Check`), and remove duplicate entries safely (`Clean Dupes`).
- **In-Editor Search (`Ctrl+F`)**: Search bar inside *Hosts & Recovery* with `Find Next` and keyboard shortcuts (`Ctrl+F`, `Ctrl+S`, `F5`).
- **IPv6 Sinkhole (`+ IPv6`) & Category Tags**: Optional `:: <domain>` blocking alongside `0.0.0.0`, plus category tags on presets.
- **Community Blocklist (Online)**: Download, preview count, and import *StevenBlack Unified Hosts (Adware + Malware)* from `Presets ▼`.
- **Dark / Light Mode Toggle**: Switch the entire dashboard between Light and Dark themes from the sidebar.
- **Global Hotkey (`Ctrl+Alt+Shift+H`)**: Toggle hiding to / restoring from the System Tray from anywhere.
- **Autosave Retention**: Automatically keeps the newest 25 `autosave_before_restore_*.bak` snapshots in `%ProgramData%`.
- **CI Auto-Release**: Pushing a `v*` tag automatically attaches `Hosts File Recovery Tool.exe` to a GitHub Release.

---

## [1.2.1]

### Added
- **Sidebar + Card Dashboard Redesign**: Modern dark sidebar navigation (`Hosts Guard`) with clean white bordered cards and `UseMnemonic = false` fixes.
- **UIPI-Safe Drag & Drop `.txt`**: Drag and drop one or more `.txt` domain lists from standard Windows Explorer directly into the elevated window (`WM_DROPFILES` + `ChangeWindowMessageFilterEx`).
- **Real-Time Filter, `Test DNS`, and `Presets ▼`**: Live domain list filter, asynchronous `Dns.GetHostAddresses` resolution check, and 1-click category presets (*Social Media*, *Video & Streaming*, *Messaging & Chat*, *Gaming Portals*).
- **SafeSearch Enforcement**: 1-click **Enable / Disable SafeSearch** for Google and Bing (`forcesafesearch.google.com` / `strict.bing.com` with fallback VIPs).
- **Backup Diff (`Compare with Current`)**: Compare any saved `.bak` snapshot against the active `hosts` file before restoring.
- **Full ToolTips**: Added descriptive tooltips across all navigation, recovery, blocker, and backup controls.

### Fixed
- **Backups Folder Explorer Access**: Granted `ReadAndExecute` to `Users` on `%ProgramData%\HostsFileRecoveryTool\Backups` so **Open Folder** works in non-elevated Explorer while writes remain strictly `Administrators`/`SYSTEM`-only.
- **High-DPI Layout**: Fixed right-anchored button clipping, toolbar scrollbar overlap, `+ www.` checkbox width, and `Lock Hosts` button sizing.

---

## [1.2.0]

### Added
- **Modern Tabbed UI**: Redesigned resizable window with Header banner, StatusStrip, and 3 dedicated tabs (*Hosts & Recovery*, *Domain Blocker & DoH*, *Backup Manager*).
- **Edit Mode & Lock Toggle**: Toggle manual editing of `hosts` with atomic save, plus one-click Read-Only lock/unlock and Open Folder actions.
- **Domain Blocker & `.txt` Import/Export**: Block single/multiple domains (with optional auto `www.` expansion), import `.txt` lists (supporting `#` comments, UTF-8/ANSI, and deduplication), export blocked lists, and unblock selected/all entries.
- **Browser DoH & `URLBlocklist` Policy Control**: Inspect and toggle/reset DNS-over-HTTPS (`DnsOverHttpsMode`, `BuiltInDnsClientEnabled`) and `URLBlocklist` policies across Chrome, Edge, Cốc Cốc, Brave, and Firefox.
- **Backup Manager**: Detailed `ListView` with file size, timestamp, live content preview, restore, and delete actions.
- **System Tray (`NotifyIcon`)**: Minimize to tray with quick context menu (*Open Window*, *Flush DNS Cache*, *Restore Default Hosts*, *Exit*).
- **Single-Instance Mutex**: Prevents multiple elevated instances from running simultaneously.
- **DPI Awareness & Common Controls v6**: Enabled `dpiAware` and `longPathAware` in `app.manifest` for sharp rendering on high-DPI displays.

### Changed
- **Direct DNS Cache Flush**: Replaced `ipconfig /flushdns` process spawning with native `DnsFlushResolverCache` P/Invoke (`dnsapi.dll`), keeping `ipconfig` as fallback.

---

## [1.1.1]

### Security
- Backups folder ACL is now re-applied even when the folder already exists, so a pre-planted folder with loose permissions is locked down.

### Security
- **Backups folder hardened**: moved from a folder next to the `.exe` (often Desktop/Downloads,
  writable by any non-elevated process run by the same user) to
  `%ProgramData%\HostsFileRecoveryTool\Backups\`, created with an ACL restricted to
  Administrators/SYSTEM. Prevents a non-elevated process from planting a malicious `.bak` file
  that later gets written into the system `hosts` file via "Restore from Backup" run elevated.

### Added
- Automatic snapshot of the current `hosts` file right before any restore overwrites it
  (`autosave_before_restore_*.bak`), so an accidental "Restore Default" click is always recoverable.
- Atomic write for restores (write to a temp file, then swap into place) so a crash or power loss
  mid-write can no longer leave the `hosts` file truncated/corrupted.

### Fixed
- Startup OS-detection/backup-listing logic unaffected; backup filenames now include milliseconds
  (`hosts_YYYYMMDD_HHmmss_fff.bak`) to avoid same-second collisions from rapid clicks.

---

## [1.0.0] — 2026

### Added
- Detect presence of `C:\Windows\System32\drivers\etc\hosts` at startup
- Display hosts file content in a read-only Consolas text box
- Timestamped backup to local `Backups/` folder (`hosts_YYYYMMDD_HHmmss.bak`)
- Dropdown list of available backups, sorted newest-first
- Restore to Windows factory default content
- Restore from any selected `.bak` backup
- Read-Only attribute strip-before / re-lock-after pipeline for every write
- Silent `ipconfig /flushdns` after every restore
- Guard against restoring empty or whitespace-only backup files
- BOM-free UTF-8 encoding on all reads and writes
- UAC elevation at launch (auto-restart with `runas` verb)
- Windows version gate: requires build 7601 (Windows 7 SP1) or later
- Application icon (48 × 32 × 16 px shield design, PNG-in-ICO)
