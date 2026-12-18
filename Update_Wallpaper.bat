@echo off
setlocal
set "WP_DIR=%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%WP_DIR%updater.ps1"
pause
