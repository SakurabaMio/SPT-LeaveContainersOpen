[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'build.ps1') -Configuration $Configuration | Out-Null

$version = '2.0.0'
$binDir = Join-Path $PSScriptRoot 'artifacts\bin'
$dllPath = Join-Path $binDir 'LeaveContainersOpen.dll'
$pdbPath = Join-Path $binDir 'LeaveContainersOpen.pdb'
$stageRoot = Join-Path $PSScriptRoot 'artifacts\package'
$pluginDir = Join-Path $stageRoot 'BepInEx\plugins\LeaveContainersOpen'
$zipPath = Join-Path $PSScriptRoot ('artifacts\dist\LeaveContainersOpen-' + $version + '.zip')

if (Test-Path -LiteralPath $stageRoot) {
    Remove-Item -LiteralPath $stageRoot -Recurse -Force
}
$null = New-Item -ItemType Directory -Path $pluginDir -Force
$null = New-Item -ItemType Directory -Path (Split-Path -Parent $zipPath) -Force

Copy-Item -LiteralPath $dllPath -Destination (Join-Path $pluginDir 'LeaveContainersOpen.dll') -Force
if (Test-Path -LiteralPath $pdbPath -PathType Leaf) {
    Copy-Item -LiteralPath $pdbPath -Destination (Join-Path $pluginDir 'LeaveContainersOpen.pdb') -Force
}

if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}
Compress-Archive -Path (Join-Path $stageRoot 'BepInEx') -DestinationPath $zipPath -CompressionLevel Optimal
Get-Item -LiteralPath $zipPath
