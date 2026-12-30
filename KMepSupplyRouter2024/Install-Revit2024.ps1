param([string]$InstallRoot = 'D:\SDK_HD\kmep')
$ErrorActionPreference='Stop'
& (Join-Path (Split-Path $PSScriptRoot -Parent) 'KMepHotloader\Install-Revit2024.ps1') -InstallRoot $InstallRoot
