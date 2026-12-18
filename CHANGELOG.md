# Changelog

All notable updates to **Lyric TV Wallpaper** are tracked here.  
To get automatic update alerts on GitHub, click **Watch -> Custom -> Releases** on the [repository page](https://github.com/Kichu-jaka/Lyric-TV-wallpaper-beta), or subscribe to the [Releases Atom feed](https://github.com/Kichu-jaka/Lyric-TV-wallpaper-beta/releases.atom) / [Commits Atom feed](https://github.com/Kichu-jaka/Lyric-TV-wallpaper-beta/commits/main.atom).

## [2.0.0] - 2026-12-19
- **Native Windows Wallpaper Engine (`LyricTVWallpaper.exe`)**: Rewrote the launcher and host in native C# (`src/LyricTVWallpaper.cs` built via `build.ps1`) so startup no longer relies on brittle `.bat -> hidden PowerShell` chains that could silently fail or never open.
- **Persistent Unified Host**: `LyricTVWallpaper.exe` runs as a single reliable Win32/WinForms host owning the System Tray icon, `WorkerW` borderless wallpaper monitor, in-process Liquid Glass Console `HttpListener` (`41938..41945`), stale Edge `SingletonLock` cleanup, `--new-window` launch + PID/title HWND fallback, and GitHub update notifications.
- **Wallpaper Engine & Lively Wallpaper Descriptors**: Added `project.json` alongside `LivelyInfo.json` and `lively.html` so you can also import this folder directly into Wallpaper Engine or Lively Wallpaper.

## [1.1.0] - 2026-12-19
- Added **Liquid Glass GUI Console App** (`Open_Console.bat` + `console-ui/`) with animated fluid aurora backdrop, pointer-tracking optical reflections, 3D hover tilt reactions, click ripples, live template/favourite switching, and real-time status monitoring.
- Added **Auto-Pause When Another App Is Open** (`any-app`, `maximized`, or `off`) using Win32 `DWMWA_CLOAKED` + `EnumWindows` detection, dropping render GPU/CPU to near 0% and lowering Edge process priority to `Idle` while paused.
- Added **Efficiency Optimizations**: configurable FPS cap (`30` fps default), DPR scaling cap (`1.0x` default), adaptive polling backoff, zero-render idle pause, and lightweight Edge flags.
- Added **True Borderless Mode**: strips `WS_CAPTION`/`WS_THICKFRAME`/`WS_BORDER` + `WS_EX_*` borders and disables Windows 11 DWM rounded corners (`DWMWCP_DONOTROUND`) and NC shadows.

## [1.0.0] - 2026-12-19
- Initial release of **Lyric TV Live Wallpaper** connected to [Lyric-TV-beta-](https://github.com/Kichu-jaka/Lyric-TV-beta-).
