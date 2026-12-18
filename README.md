<div align="center">

# Lyric TV — Live Desktop Wallpaper

**Real-time Music-Reactive Lyric Desktop Wallpaper for Windows 10/11**  
Connected Companion Repository to **[Lyric-TV-beta-](https://github.com/Kichu-jaka/Lyric-TV-beta-)**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?style=flat-square)
![Upstream](https://img.shields.io/badge/Core-Lyric--TV--beta---a855f7?style=flat-square)
![Last Commit](https://img.shields.io/github/last-commit/Kichu-jaka/Lyric-TV-wallpaper-beta?style=flat-square&color=fbbf24)
![Latest Release](https://img.shields.io/github/v/release/Kichu-jaka/Lyric-TV-wallpaper-beta?style=flat-square&color=34d399)
![Upstream Commit](https://img.shields.io/github/last-commit/Kichu-jaka/Lyric-TV-beta-?label=core%20last%20commit&style=flat-square&color=38bdf8)

</div>

---

> **Get Alerted of New Updates on GitHub:**
> - Click **Watch -> Custom -> Releases** on this repository (and on [Lyric-TV-beta-](https://github.com/Kichu-jaka/Lyric-TV-beta-)) to receive GitHub notifications whenever a new release is published.
> - Subscribe to the RSS/Atom feeds:
>   - Wallpaper Releases: `https://github.com/Kichu-jaka/Lyric-TV-wallpaper-beta/releases.atom`
>   - Wallpaper Commits: `https://github.com/Kichu-jaka/Lyric-TV-wallpaper-beta/commits/main.atom`
>   - Core Lyric TV Commits: `https://github.com/Kichu-jaka/Lyric-TV-beta-/commits/main.atom`
> - Built-in Windows Tray alerts automatically notify you when either repo gets a new update.

---

## Features

- **Native Windows Wallpaper Host (`LyricTVWallpaper.exe`)**: Compiled C# Win32/WinForms host (`src/LyricTVWallpaper.cs`) styled after Lively Wallpaper and Wallpaper Engine — no fragile hidden PowerShell chains, visible error dialogs if a dependency fails, single-instance lock, stale Edge `SingletonLock` cleanup, and automatic port fallback (`41938..41945`) for the Console UI.
- **Borderless `WorkerW` Desktop Embedding**: Embeds Lyric TV directly behind your desktop icons (`WorkerW` + `DwmSetWindowAttribute` `DWMWCP_DONOTROUND` + stripped window borders) — 100% borderless.
- **Auto-Pause When Another App Is Open**: Detects open/unminimized windows (`any-app`, `maximized`, or `off`) via `DWMWA_CLOAKED` + `EnumWindows`, immediately pauses Canvas/WebGL rendering, lowers Edge priority to `Idle`, and backs off polling.
- **Liquid Glass Console GUI (`Open_Console.bat` or `LyricTVWallpaper.exe --console`)**: Standalone Liquid Glass app window with animated fluid aurora backdrop, pointer-tracking optical reflections, 3D hover tilt & click ripples to switch templates (`1`–`7`), toggle **Favourite Templates**, and tune FPS cap (`24/30/45/60`), DPR cap (`1.0x/1.25x/1.5x`), FX level, Glow intensity, Reveal mode, and Pause behavior live.
- **Lively Wallpaper & Wallpaper Engine Compatible**: Includes `LivelyInfo.json` + `lively.html` (for [Lively Wallpaper](https://www.rocksdanister.com/lively/)) and `project.json` (for Wallpaper Engine Web wallpapers).
- **Connected to `Kichu-jaka/Lyric-TV-beta-`**: Auto-attaches to `http://127.0.0.1:41937/` (and auto-upgrades stale servers missing `/api/wallpaper`), launches a sibling `server.ps1`, or downloads the core repo into `./core/` if needed.

---

## Quick Start

1. Double-click **`Start_Wallpaper.bat`** (auto-compiles `LyricTVWallpaper.exe` on first run via `build.ps1`) or run **`LyricTVWallpaper.exe`** directly.
2. Double-click **`Open_Console.bat`** (or choose **Open Liquid Glass Console** from the System Tray menu, or run `LyricTVWallpaper.exe --console`) to switch templates, star favourites, and configure pause/FPS/efficiency settings live.
3. Optional: Run `powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -DesktopShortcut` to create Desktop shortcuts for the Wallpaper and Console.
4. To stop the engine cleanly and restore your previous desktop wallpaper, use the tray menu **Exit** or run **`Stop_Wallpaper.bat`** (`LyricTVWallpaper.exe --stop`). If Windows ever loses your wallpaper image, double-click **`Restore_Old_Wallpaper.bat`**.
5. To check for and pull updates from GitHub without Git installed, run **`Update_Wallpaper.bat`**.

---

## Files

```text
LyricTV-Wallpaper/
├── src/
│   └── LyricTVWallpaper.cs    # Native C# Win32/WinForms wallpaper engine & tray/console host
├── build.ps1                  # Compiles LyricTVWallpaper.exe via .NET 4 csc.exe (+ -DesktopShortcut)
├── Start_Wallpaper.bat        # Auto-builds if needed and launches LyricTVWallpaper.exe
├── Open_Console.bat           # Opens the Liquid Glass GUI Console (--console)
├── Stop_Wallpaper.bat         # Cleanly stops LyricTVWallpaper.exe (--stop) & restores wallpaper
├── Restore_Old_Wallpaper.bat  # One-click Windows wallpaper recovery helper
├── Restore_Old_Wallpaper.ps1  # Restores previous desktop image from Windows history/cache
├── Update_Wallpaper.bat       # Check GitHub for updates and pull latest files
├── console-ui/                # Liquid Glass Console HTML/CSS/JS with optical reflections & hover 3D tilt
├── updater.ps1                # GitHub update checker & ZIP updater for both repos
├── config.json                # Saved template, pauseMode, fps, dprCap & glow settings
├── version.json               # Local version manifest linked to Kichu-jaka/Lyric-TV-beta-
├── project.json               # Wallpaper Engine web wallpaper descriptor
├── LivelyInfo.json            # Lively Wallpaper metadata
├── lively.html                # Lively Wallpaper web entry page
├── CHANGELOG.md               # Release notes & Atom feed links
└── .github/workflows/
    └── release-alert.yml      # Auto-creates GitHub Releases for Watch notifications
```
