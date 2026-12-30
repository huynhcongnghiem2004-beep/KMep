param([string]$InstallRoot = 'D:\SDK_HD\kmep')
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repoRoot 'KMepSupplyRouter2024\KMep.Water.csproj'
& dotnet msbuild $project /t:Rebuild /p:Configuration=Release /v:minimal
if ($LASTEXITCODE -ne 0) { throw 'Water module build failed.' }
$builtDll = Join-Path $repoRoot 'KMepSupplyRouter2024\bin\Release\KMep.Water.dll'
$destination = Join-Path $InstallRoot 'Water\KMep.Water.dll'
if (!(Test-Path (Split-Path $destination -Parent))) {
    throw "KMep Hotloader is not installed at $InstallRoot. Run Install-Revit2024.ps1 first."
}
Copy-Item -LiteralPath $builtDll -Destination $destination -Force
Write-Output "Updated $destination. The next Water command uses this DLL."
