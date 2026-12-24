[CmdletBinding()]
param(
    [Parameter(Mandatory = $false)]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'LeaveContainersOpen.csproj'

dotnet build $project -c $Configuration
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE."
}

$outDll = Join-Path $PSScriptRoot 'artifacts\bin\LeaveContainersOpen.dll'
Get-Item -LiteralPath $outDll
