param(
    [Parameter(Mandatory = $true)][string]$PackPath,
    [string]$AssetId,
    [string]$Animation,
    [ValidateSet("fire", "water", "earth", "light", "dark")][string]$Element
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$pack = (Resolve-Path -LiteralPath $PackPath -ErrorAction Stop).Path
$godot = Resolve-GodotEditor
Use-WorkspaceGodotUserDirectory
$arguments = @("--path", $script:GodotProject, "res://scenes/M0.tscn", "--", "--pack", $pack)
if ($AssetId) { $arguments += @("--asset-id", $AssetId) }
if ($Animation) { $arguments += @("--animation", $Animation) }
if ($Element) { $arguments += @("--element", $Element) }
$quotedArguments = $arguments | ForEach-Object { '"' + ([string]$_).Replace('"', '\"') + '"' }
Start-Process -FilePath $godot -ArgumentList $quotedArguments
