# Regenerates Configs.wxs so the installer ships every file in Configs\.
$ErrorActionPreference = "Stop"
$here = Split-Path $MyInvocation.MyCommand.Path
$configs = Get-ChildItem (Join-Path $here "..\..\..\Configs") -Filter *.xml | Sort-Object Name

function Get-HexId([string]$prefix, [string]$text) {
    $md5 = [System.Security.Cryptography.MD5]::Create()
    $hash = $md5.ComputeHash([Text.Encoding]::UTF8.GetBytes($text))
    $prefix + (($hash | ForEach-Object { $_.ToString("X2") }) -join "")
}

$sb = New-Object Text.StringBuilder
[void]$sb.AppendLine('<?xml version="1.0" encoding="utf-8"?>')
[void]$sb.AppendLine('<Wix xmlns="http://schemas.microsoft.com/wix/2006/wi">')
[void]$sb.AppendLine('    <Fragment>')
[void]$sb.AppendLine('        <DirectoryRef Id="ConfigsFolder" />')
[void]$sb.AppendLine('    </Fragment>')
[void]$sb.AppendLine('    <Fragment>')
[void]$sb.AppendLine('        <ComponentGroup Id="Configs">')
foreach ($c in $configs) {
    $name = [Security.SecurityElement]::Escape($c.Name)
    [void]$sb.AppendLine("            <Component Id=`"$(Get-HexId 'cmp' $c.Name)`" Directory=`"ConfigsFolder`" Guid=`"*`">")
    [void]$sb.AppendLine("                <File Id=`"$(Get-HexId 'fil' $c.Name)`" KeyPath=`"yes`" Source=`"`$(var.ConfigsDir)\$name`" />")
    [void]$sb.AppendLine('            </Component>')
}
[void]$sb.AppendLine('        </ComponentGroup>')
[void]$sb.AppendLine('    </Fragment>')
[void]$sb.Append('</Wix>')
[IO.File]::WriteAllText((Join-Path $here "Configs.wxs"), $sb.ToString(), (New-Object Text.UTF8Encoding($true)))
Write-Host "Configs.wxs: $($configs.Count) files"
