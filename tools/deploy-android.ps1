param([string]$ApkPath, [Parameter(Mandatory=$true)][string]$Serial, [switch]$Prepared)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")
$taskArguments = @((Join-Path $PSScriptRoot 'deploy_android.py'), '--adb', (Resolve-Adb), '--serial', $Serial)
if ($ApkPath) { $taskArguments += @('--apk', (Resolve-Path -LiteralPath $ApkPath).Path) }
if ($Prepared) { $taskArguments += '--prepared' }
& python @taskArguments
if ($LASTEXITCODE -ne 0) { throw 'Android deployment failed; existing saves were not cleared.' }
