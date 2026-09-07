param([switch]$RequireAndroid)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) { throw ".NET SDK not found." }
$godot = Resolve-GodotConsole

Write-Host ".NET: $(& $dotnet.Source --version)"
Write-Host "Godot: $godot"
Write-Host "Project: $script:GodotProject"

if ($RequireAndroid) {
    $sdk = Resolve-AndroidSdk
    $adb = Resolve-Adb
    if (-not $env:JAVA_HOME) { throw "JAVA_HOME is required for Android export." }
    if (-not (Test-Path -LiteralPath $env:JAVA_HOME -PathType Container)) { throw "JAVA_HOME does not exist: $env:JAVA_HOME" }
    Write-Host "Android SDK: $sdk"
    Write-Host "ADB: $adb"
    Write-Host "JDK: $env:JAVA_HOME"
}

