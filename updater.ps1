param(
    [switch]$SilentCheck
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$WpDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$VersionFile = Join-Path $WpDir "version.json"
$ConfigFile = Join-Path $WpDir "config.json"

$localVer = "1.0.0"
$wpRepo = "Kichu-jaka/Lyric-TV-wallpaper-beta"
$coreRepo = "Kichu-jaka/Lyric-TV-beta-"

if (Test-Path $VersionFile) {
    try {
        $vObj = Get-Content $VersionFile -Raw | ConvertFrom-Json
        if ($vObj.version) { $localVer = $vObj.version }
        if ($vObj.repo) { $wpRepo = $vObj.repo }
        if ($vObj.upstreamRepo) { $coreRepo = $vObj.upstreamRepo }
    } catch {}
}

$cfg = @{}
if (Test-Path $ConfigFile) {
    try { $cfg = Get-Content $ConfigFile -Raw | ConvertFrom-Json } catch {}
}

function Get-GitHubCommitInfo([string]$repo) {
    $headers = @{ "User-Agent" = "LyricTV-Wallpaper/1.0"; "Accept" = "application/vnd.github+json" }
    $c = Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/commits/main" -Headers $headers -TimeoutSec 8
    return [PSCustomObject]@{
        Sha     = $c.sha.Substring(0, 7)
        FullSha = $c.sha
        Message = ($c.commit.message -split "`n")[0]
        Date    = $c.commit.author.date
        Url     = $c.html_url
    }
}

Write-Host "Checking GitHub for updates..." -ForegroundColor Cyan
Write-Host "  Wallpaper Repo : https://github.com/$wpRepo"
Write-Host "  Core Repo      : https://github.com/$coreRepo"
Write-Host ""

$wpInfo = $null
$coreInfo = $null
try { $wpInfo = Get-GitHubCommitInfo $wpRepo } catch { Write-Host "Could not query $wpRepo : $($_.Exception.Message)" -ForegroundColor Yellow }
try { $coreInfo = Get-GitHubCommitInfo $coreRepo } catch { Write-Host "Could not query $coreRepo : $($_.Exception.Message)" -ForegroundColor Yellow }

if ($wpInfo) {
    Write-Host ("Latest Wallpaper Commit : {0} - {1}" -f $wpInfo.Sha, $wpInfo.Message) -ForegroundColor Green
}
if ($coreInfo) {
    Write-Host ("Latest Core Commit      : {0} - {1}" -f $coreInfo.Sha, $coreInfo.Message) -ForegroundColor Green
}

if ($SilentCheck) { return }

Write-Host ""
$ans = Read-Host "Download & apply latest files from GitHub now? (y/N)"
if ($ans -notin @("y", "Y", "yes", "YES")) {
    Write-Host "Skipped update. You can view commits at https://github.com/$wpRepo/commits/main"
    exit 0
}

$tempZip = Join-Path $env:TEMP "LyricTV_Wallpaper_Update.zip"
$tempExtract = Join-Path $env:TEMP "LyricTV_Wallpaper_Extract"
if (Test-Path $tempExtract) { Remove-Item $tempExtract -Recurse -Force }

Write-Host "Downloading latest $wpRepo..." -ForegroundColor Cyan
Invoke-WebRequest -Uri "https://github.com/$wpRepo/archive/refs/heads/main.zip" -OutFile $tempZip -UseBasicParsing
Expand-Archive -Path $tempZip -DestinationPath $tempExtract -Force
$inner = Get-ChildItem $tempExtract -Directory | Select-Object -First 1
if ($inner) {
    Get-ChildItem $inner.FullName -Force | ForEach-Object {
        if ($_.Name -ne "config.json" -and $_.Name -ne "core") {
            Copy-Item $_.FullName -Destination $WpDir -Recurse -Force
        }
    }
    Write-Host "Updated Wallpaper files in $WpDir (preserved config.json)." -ForegroundColor Green
}

$coreDir = Join-Path $WpDir "core"
if (Test-Path $coreDir) {
    Write-Host "Updating local core copy in $coreDir..." -ForegroundColor Cyan
    $coreZip = Join-Path $env:TEMP "LyricTV_Core_Update.zip"
    $coreExtract = Join-Path $env:TEMP "LyricTV_Core_Extract"
    if (Test-Path $coreExtract) { Remove-Item $coreExtract -Recurse -Force }
    Invoke-WebRequest -Uri "https://github.com/$coreRepo/archive/refs/heads/main.zip" -OutFile $coreZip -UseBasicParsing
    Expand-Archive -Path $coreZip -DestinationPath $coreExtract -Force
    $cInner = Get-ChildItem $coreExtract -Directory | Select-Object -First 1
    if ($cInner) {
        Copy-Item (Join-Path $cInner.FullName "*") -Destination $coreDir -Recurse -Force
        Write-Host "Updated local core copy." -ForegroundColor Green
    }
}

Write-Host "Update complete! Restart Start_Wallpaper.bat if it is currently running." -ForegroundColor Cyan
