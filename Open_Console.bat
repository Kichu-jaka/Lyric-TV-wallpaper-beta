@echo off
setlocal
set "WP_DIR=%~dp0"
set "EXE=%WP_DIR%LyricTVWallpaper.exe"

powershell -NoProfile -ExecutionPolicy Bypass -File "%WP_DIR%build.ps1" -IfNeeded
if errorlevel 1 (
    echo Failed to build LyricTVWallpaper.exe.
    pause
    exit /b 1
)

start "" "%EXE%" --console
exit /b 0
