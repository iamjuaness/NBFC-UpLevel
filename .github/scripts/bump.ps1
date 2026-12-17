# Sets the product version in Common\CommonAssemblyVersion.cs. Does NOT create the tag.
# Usage: .github/scripts/bump.ps1 -Version 1.9.0   (or 1.9.0-beta.1)
param([Parameter(Mandatory)][string]$Version)
$ErrorActionPreference = "Stop"
if ($Version -notmatch '^(\d+\.\d+\.\d+)([-.][0-9A-Za-z.]+)?$') { throw "Invalid version: $Version" }
$numeric = $Matches[1]
$file = Join-Path (Split-Path $PSScriptRoot -Parent | Split-Path -Parent) "Common\CommonAssemblyVersion.cs"
$text = @"
using System.Reflection;

[assembly: AssemblyVersion("$numeric")]
[assembly: AssemblyFileVersion("$numeric")]
[assembly: AssemblyInformationalVersion("$Version")]
"@
[IO.File]::WriteAllText($file, $text + "`r`n", (New-Object Text.UTF8Encoding($true)))
Write-Host "Version set to $Version in $file"
