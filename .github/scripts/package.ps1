# Builds a portable layout that mirrors the installed folder and zips it.
param(
    [Parameter(Mandatory)][string]$Version,
    [string]$OutDir = "dist"
)
$ErrorActionPreference = "Stop"
$name = "NBFC-UpLevel-$Version-win"
$stage = Join-Path $OutDir $name
Remove-Item $OutDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory "$stage\Plugins", "$stage\Configs" -Force | Out-Null

# Application folders: copy everything except symbols
$appDirs = @(
    "Core\NbfcService\bin\ReleaseWindows",
    "Core\NbfcCli\bin\ReleaseWindows",
    "Core\NbfcProbe\bin\Release",
    "Windows\NbfcClient\bin\Release",
    "Windows\ConfigEditor\bin\Release"
)
foreach ($d in $appDirs) {
    if (-not (Test-Path $d)) { throw "Missing build output: $d" }
    Get-ChildItem $d -File | Where-Object { $_.Extension -notin ".pdb", ".xml" } |
        Copy-Item -Destination $stage -Force
}

# Plugins (same set the MSI installs)
$plugins = @(
    "Core\Plugins\StagWare.Plugins.ECWindows\bin\Release\StagWare.Plugins.ECWindows.dll",
    "Core\Plugins\StagWare.Plugins.CpuTemperatureMonitor\bin\Release\StagWare.Plugins.CpuTemperatureMonitor.dll",
    "Core\Plugins\StagWare.Plugins.CpuTemperatureMonitor\bin\Release\OpenHardwareMonitorLib.dll",
    "Core\Plugins\StagWare.Hardware\bin\Release\StagWare.Hardware.dll",
    "Core\Plugins\StagWare.Hardware.LPC\bin\Release\StagWare.Hardware.LPC.dll",
    "Core\Plugins\OpenHardwareMonitor\Hardware\WinRing0x64.sys"
)
foreach ($p in $plugins) {
    if (-not (Test-Path $p)) { throw "Missing plugin file: $p" }
    Copy-Item $p "$stage\Plugins" -Force
}

Copy-Item Configs\*.xml "$stage\Configs" -Force
Copy-Item LICENSE.md, README.md $stage -Force

$zip = Join-Path $OutDir "$name.zip"
Compress-Archive -Path "$stage\*" -DestinationPath $zip -Force
Write-Host "Created $zip"
