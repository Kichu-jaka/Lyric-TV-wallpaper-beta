@echo off
setlocal
set "WP_DIR=%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%WP_DIR%Restore_Old_Wallpaper.ps1"
pause
exit /b 0
