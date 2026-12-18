$ErrorActionPreference = 'SilentlyContinue'

# 1. Stop any running Lyric TV Wallpaper processes cleanly
$wpDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $wpDir 'LyricTVWallpaper.exe'
if (Test-Path $exe) {
    & $exe --stop | Out-Null
    Start-Sleep -Milliseconds 600
}
Get-Process -Name 'LyricTVWallpaper' | Stop-Process -Force
Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" |
    Where-Object { $_.CommandLine -like '*LyricTV\WallpaperProfile*' } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force }

# 2. Search Windows wallpaper history & theme cache files for the previous wallpaper
$appData = Join-Path $env:LOCALAPPDATA 'LyricTV'
New-Item -ItemType Directory -Force -Path $appData | Out-Null

$candidates = New-Object System.Collections.Generic.List[string]

$bkpTxt = Join-Path $appData 'backup_wallpaper_path.txt'
if (Test-Path $bkpTxt) {
    $candidates.Add((Get-Content $bkpTxt -Raw).Trim())
}

$bkpImg = Join-Path $appData 'TranscodedWallpaper_backup.jpg'
if (Test-Path $bkpImg) {
    $candidates.Add($bkpImg)
}

for ($i = 0; $i -le 4; $i++) {
    $name = "BackgroundHistoryPath$i"
    $hp = (Get-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Wallpapers' -Name $name).$name
    if ($hp -and ($hp -notlike '*LyricTV*')) {
        $candidates.Add([string]$hp)
    }
}

$tic = (Get-ItemProperty -Path 'HKCU:\Control Panel\Desktop' -Name 'TranscodedImageCache').TranscodedImageCache
if ($tic -is [byte[]] -and $tic.Length -gt 24) {
    $decoded = [System.Text.Encoding]::Unicode.GetString($tic)
    if ($decoded -match '([A-Za-z]:\\[^\x00\r\n]+?\.(jpg|jpeg|png|bmp|gif|webp))') {
        $candidates.Add($matches[1])
    }
}

$curReg = (Get-ItemProperty -Path 'HKCU:\Control Panel\Desktop' -Name 'Wallpaper').Wallpaper
if ($curReg) {
    $candidates.Add([string]$curReg)
}

$themesDir = Join-Path $env:APPDATA 'Microsoft\Windows\Themes'
$trans = Join-Path $themesDir 'TranscodedWallpaper'
if ((Test-Path $trans) -and ((Get-Item $trans).Length -gt 1024)) {
    $rec = Join-Path $appData 'Recovered_Wallpaper.jpg'
    Copy-Item -Path $trans -Destination $rec -Force
    $candidates.Add($rec)
}

$cachedDir = Join-Path $themesDir 'CachedFiles'
if (Test-Path $cachedDir) {
    Get-ChildItem $cachedDir -Filter 'CachedImage_*' |
        Sort-Object LastWriteTime -Descending |
        ForEach-Object { $candidates.Add($_.FullName) }
}

$chosen = $candidates | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1

if ($chosen) {
    Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class LyricWallpaperRestore {
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);
}
'@
    [void][LyricWallpaperRestore]::SystemParametersInfo(20, 0, $chosen, 0x01 -bor 0x02)
    Write-Host "Restored your desktop wallpaper:" -ForegroundColor Green
    Write-Host "  $chosen" -ForegroundColor White
} else {
    Write-Host "No cached wallpaper image was found automatically." -ForegroundColor Yellow
    Write-Host "Opening Windows Background Settings so you can re-select your image..." -ForegroundColor Cyan
    Start-Process 'ms-settings:personalization-background'
}
