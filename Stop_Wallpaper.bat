@echo off
setlocal
set "WP_DIR=%~dp0"
set "EXE=%WP_DIR%LyricTVWallpaper.exe"

if exist "%EXE%" (
    "%EXE%" --stop
    timeout /t 1 /nobreak >nul
)

taskkill /F /IM LyricTVWallpaper.exe >nul 2>&1
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-CimInstance Win32_Process -Filter \"Name='msedge.exe'\" -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -like '*LyricTV\WallpaperProfile*' -or $_.CommandLine -like '*LyricTV\ConsoleProfile*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }"
exit /b 0
