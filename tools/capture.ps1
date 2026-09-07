param(
    [Parameter(Mandatory = $true)][string]$PackPath,
    [string]$AssetId,
    [string]$Animation,
    [ValidateSet("fire", "water", "earth", "light", "dark")][string]$Element,
    [string]$Output = "_work\screenshots\vanilla-spike-capture.png"
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$pack = (Resolve-Path -LiteralPath $PackPath -ErrorAction Stop).Path
$capture = if ([System.IO.Path]::IsPathRooted($Output)) {
    [System.IO.Path]::GetFullPath($Output)
} else {
    [System.IO.Path]::GetFullPath((Join-Path $script:RepositoryRoot $Output))
}
$captureDirectory = Split-Path -Parent $capture
New-Item -ItemType Directory -Path $captureDirectory -Force | Out-Null
if (Test-Path -LiteralPath $capture -PathType Leaf) {
    Remove-Item -LiteralPath $capture -Force
}

$arguments = @("--path", $script:GodotProject, "res://scenes/M0.tscn", "--", "--pack", $pack, "--capture", $capture)
if ($AssetId) { $arguments += @("--asset-id", $AssetId) }
if ($Animation) { $arguments += @("--animation", $Animation) }
if ($Element) { $arguments += @("--element", $Element) }

$godot = Resolve-GodotConsole
Use-WorkspaceGodotUserDirectory
& $godot @arguments
if ($LASTEXITCODE -ne 0) { throw "Godot capture failed with exit code $LASTEXITCODE." }
if (-not (Test-Path -LiteralPath $capture -PathType Leaf)) { throw "Godot reported success but did not create $capture" }
Write-Host "Captured: $capture"
