# Hosts Guard — Hosts File Recovery & Policy Manager

A lightweight Windows utility to **inspect, back up, atomically restore, and harden** the system `hosts` file — with built-in domain blocking, SafeSearch enforcement, and browser DNS-over-HTTPS (DoH) policy control.

---

## Features

### Hosts & Recovery
- **Auto-detection & Live Editor** — inspects `C:\Windows\System32\drivers\etc\hosts`, with **Edit Mode** (`Ctrl+S` to save) and **Find (`Ctrl+F`)** search bar
- **Health Check & Clean Dupes** — scans for suspicious custom IP redirects, duplicate entries, and malformed lines
- **Safe Backup & Auto-Snapshot** — saves timestamped `.bak` snapshots in `%ProgramData%\HostsFileRecoveryTool\Backups` (`ReadAndExecute` for Users, `FullControl` for Administrators/SYSTEM), auto-snapshots before every restore, and keeps the newest 25 autosaves
- **Atomic Write & Read-Only Protection** — writes via temp-file swap (`File.Replace`) and toggles/preserves `ReadOnly` attribute (`Lock Hosts` / `Unlock Hosts`)
- **Native DNS Flush** — calls `DnsFlushResolverCache` (`dnsapi.dll`) directly with `ipconfig /flushdns` fallback

### Domain Blocker & Browser Policy
- **Block / Unblock Domains** — supports `+ www.` auto-expansion, optional `+ IPv6` (`::`), and `Test DNS` resolution verification
- **`.txt` Import / Export & Drag-and-Drop** — UIPI-safe elevated drag-and-drop (`WM_DROPFILES`), `#` comment support, UTF-8 & ANSI decoding, and live `Filter:` search
- **Presets & Community Blocklist** — 1-click presets (*Social*, *Video*, *Chat*, *Gaming*) plus online *StevenBlack Adware + Malware* import
- **SafeSearch Enforcement** — 1-click **Enable / Disable SafeSearch** for Google and Bing
- **Browser DoH & `URLBlocklist` Control** — disable or reset DNS-over-HTTPS and `URLBlocklist` policies across Chrome, Edge, Cốc Cốc, Brave, and Firefox

### App / Game Blocker (Offline Games)
- **System-Wide `.exe` Blocking (IFEO)** — blocks offline games and `.exe` apps instantaneously at launch via Windows Image File Execution Options, even when Hosts Guard is closed
- **Game Folder Watcher** — blocks any `.exe` launched from selected game folders (even if renamed) while the Tray Watcher is enabled
- **Protected System Whitelist** — prevents blocking critical Windows processes (`explorer.exe`, `svchost.exe`, `cmd.exe`, etc.)

### Network Repair, Logs & Clean Uninstall
- **Network Repair** — 1-click *Reset Proxy (IE / WinHTTP)*, *Reset Winsock*, *Reset TCP/IP*, *Flush DNS*, *Reset Browser Policies*, and *Remove IFEO Blocks*
- **Activity Log & Preferences** — tracks hosts/repair actions in `%ProgramData%` and remembers window size & Dark Mode
- **Clean Uninstall** — restores default `hosts`, clears all Hosts Guard IFEO/DoH overrides, and removes `%ProgramData%\HostsFileRecoveryTool`

### Backup Manager & UX
- **Backup Manager** — `ListView` with file size, timestamp, content preview, **Compare with Current** diff, restore, and delete
- **Dark / Light Mode** — instant theme switch from the sidebar
- **Auto-Update** — click **Check for Updates** (sidebar or System Tray) to download, verify SHA-256 checksum, and self-update from GitHub Releases
- **System Tray & Global Hotkey** — minimize to tray or press `Ctrl+Alt+Shift+H` to toggle visibility; single-instance `Mutex` and `dpiAware` manifest

---

## Requirements

| Requirement | Minimum |
|---|---|
| OS | Windows 7 SP1 (build 7601) or later |
| Runtime | .NET Framework 4.5.2 |
| Privileges | Administrator |

---

## Getting Started

### Option A — Download release
1. Go to the [Releases](../../releases) page
2. Download `Hosts File Recovery Tool.exe`
3. Right-click → **Run as administrator**

### Option B — Build from source
```
git clone https://github.com/ThanhNguyenVN93/Hosts-File-Recovery-Tool.git
```
Open `frm_hosts_file_recovery.slnx` in **Visual Studio 2022** (or later) and build `Release`.
