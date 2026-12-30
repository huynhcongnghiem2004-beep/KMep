param([string]$InstallRoot = 'D:\SDK_HD\kmep')
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$manifest = Join-Path $env:APPDATA 'Autodesk\Revit\Addins\2024\KMep.PlumbingPro.addin'
$hostDll = Join-Path $PSScriptRoot 'bin\Release\KMep.Hotloader.dll'
$waterDll = Join-Path $repoRoot 'KMepSupplyRouter2024\bin\Release\KMep.Water.dll'
$library = Join-Path $repoRoot 'BinhMinhLibrary\BinhMinh_Parametric_Revit2024_mm'
if (!(Test-Path $hostDll) -or !(Test-Path $waterDll) -or !(Test-Path $library)) {
    throw 'Build the host and Water module before installation.'
}

New-Item -ItemType Directory -Force -Path $InstallRoot | Out-Null
$hostHash = (Get-FileHash -LiteralPath $hostDll -Algorithm SHA256).Hash.Substring(0,12)
$installedHostName = "KMep.Hotloader.$hostHash.dll"
$installedHost = Join-Path $InstallRoot $installedHostName
if (!(Test-Path $installedHost)) { Copy-Item -LiteralPath $hostDll -Destination $installedHost }
$icons = Join-Path $repoRoot 'KMepSupplyRouter2024\Icons'
if (Test-Path $icons) { Copy-Item -LiteralPath $icons -Destination $InstallRoot -Recurse -Force }
$waterRoot = Join-Path $InstallRoot 'Water'
New-Item -ItemType Directory -Force -Path $waterRoot | Out-Null
Copy-Item -LiteralPath $waterDll -Destination (Join-Path $waterRoot 'KMep.Water.dll') -Force
$libraryRoot = Join-Path $InstallRoot 'BinhMinhLibrary\BinhMinh_Parametric_Revit2024_mm'
New-Item -ItemType Directory -Force -Path $libraryRoot | Out-Null
if (!(Test-Path (Join-Path $libraryRoot 'BinhMinh.Parametric2024.dll')) -or
    !(Test-Path (Join-Path $libraryRoot 'catalogue\fittings.csv')) -or
    !(Test-Path (Join-Path $libraryRoot 'output\FamiliesParametric'))) {
    Copy-Item -LiteralPath (Join-Path $library 'BinhMinh.Parametric2024.dll') -Destination $libraryRoot -Force
    Copy-Item -LiteralPath (Join-Path $library 'catalogue') -Destination $libraryRoot -Recurse -Force
    Copy-Item -LiteralPath (Join-Path $library 'output') -Destination $libraryRoot -Recurse -Force
}

New-Item -ItemType Directory -Force -Path (Split-Path $manifest -Parent) | Out-Null
if (Test-Path $manifest) {
    [xml]$previous = Get-Content -LiteralPath $manifest -Raw
    if ($previous.RevitAddIns.AddIn.AddInId -ne '182B8A1E-9045-45D9-B47C-3E619067A2A4') {
        throw 'Existing KMep manifest has an unexpected AddInId.'
    }
    $backup = $manifest + '.before-hotloader.bak'
    if (!(Test-Path $backup) -and $previous.RevitAddIns.AddIn.FullClassName -ne 'KMep.Hotloader.App') {
        Copy-Item -LiteralPath $manifest -Destination $backup
    }
}
$manifestText = @"
<?xml version="1.0" encoding="utf-8"?>
<RevitAddIns>
  <AddIn Type="Application">
    <Name>KMep Hotloader</Name>
    <Assembly>$installedHost</Assembly>
    <AddInId>182B8A1E-9045-45D9-B47C-3E619067A2A4</AddInId>
    <FullClassName>KMep.Hotloader.App</FullClassName>
    <VendorId>KMEP</VendorId>
    <VendorDescription>KMep modular hotloader - Revit 2024</VendorDescription>
  </AddIn>
</RevitAddIns>
"@
[xml]$parsed = $manifestText
$parsed.Save($manifest)
Write-Output "Installed KMep Hotloader at $InstallRoot. Restart Revit once to load the new manifest."
