param([string]$InstallRoot = 'D:\SDK_HD\kmep')
$ErrorActionPreference = 'Stop'
$buildScript = Join-Path (Split-Path $PSScriptRoot -Parent) 'KMepSupplyRouter2024\build.ps1'
& $buildScript -OutputName 'KMep.Water.dll'
if ($LASTEXITCODE -ne 0) { throw 'Water module build failed.' }
$builtDll = Join-Path (Split-Path $PSScriptRoot -Parent) 'KMepSupplyRouter2024\KMep.Water.dll'
$destination = Join-Path $InstallRoot 'Water\KMep.Water.dll'
if (!(Test-Path (Split-Path $destination -Parent))) {
    throw "KMep Hotloader is not installed at $InstallRoot. Run Install-Revit2024.ps1 first."
}
Copy-Item -LiteralPath $builtDll -Destination $destination -Force
Write-Output "Updated $destination. The next Water command uses this DLL."
