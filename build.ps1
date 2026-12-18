param(
    [switch]$DesktopShortcut,
    [switch]$IfNeeded
)
$ErrorActionPreference = 'Stop'
$Root = $PSScriptRoot
$Src = Join-Path $Root 'src\LyricTVWallpaper.cs'
$OutExe = Join-Path $Root 'LyricTVWallpaper.exe'

if ($IfNeeded -and (Test-Path $OutExe) -and -not $DesktopShortcut) {
    if ((Get-Item $OutExe).LastWriteTimeUtc -ge (Get-Item $Src).LastWriteTimeUtc) {
        exit 0
    }
}

$Csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $Csc)) { $Csc = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $Csc)) { throw 'Could not find .NET 4.x csc.exe compiler.' }

$CscArgs = @(
    '/nologo',
    '/target:winexe',
    '/optimize+'
)

$IconCandidates = @(
    (Join-Path $Root 'LyricTV.ico'),
    (Join-Path (Split-Path $Root -Parent) 'Lyric-TV-beta--main\Lyric-TV-beta--main\LyricTV.ico')
)
foreach ($ic in $IconCandidates) {
    if (Test-Path $ic) {
        $CscArgs += "/win32icon:$ic"
        break
    }
}

$CscArgs += @(
    "/out:$OutExe",
    '/r:System.dll',
    '/r:System.Drawing.dll',
    '/r:System.Windows.Forms.dll',
    '/r:System.Web.Extensions.dll',
    $Src
)

& $Csc @CscArgs
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $OutExe" -ForegroundColor Green

if ($DesktopShortcut) {
    $WshShell = New-Object -ComObject WScript.Shell
    $Desktop = [Environment]::GetFolderPath('Desktop')

    $Sc1 = $WshShell.CreateShortcut((Join-Path $Desktop 'Lyric TV Wallpaper.lnk'))
    $Sc1.TargetPath = $OutExe
    $Sc1.WorkingDirectory = $Root
    $Sc1.Description = 'Launch Lyric TV Live Wallpaper Engine'
    $Sc1.Save()

    $Sc2 = $WshShell.CreateShortcut((Join-Path $Desktop 'Lyric TV Wallpaper Console.lnk'))
    $Sc2.TargetPath = $OutExe
    $Sc2.Arguments = '--console'
    $Sc2.WorkingDirectory = $Root
    $Sc2.Description = 'Open Lyric TV Wallpaper Liquid Glass Console'
    $Sc2.Save()

    Write-Host 'Created Desktop shortcuts.' -ForegroundColor Green
}
