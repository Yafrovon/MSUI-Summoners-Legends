param(
    [ValidateSet("start", "hub", "campaign", "battle", "gear")][string]$Screen = "start",
    [ValidateRange(1, 18)][int]$Stage = 1,
    [ValidateSet("Normal", "Hard", "Heroic")][string]$Difficulty = "Normal",
    [string]$PackPath,
    [string]$RegionPackPath,
    [string]$CreaturePackPath,
    [string]$WorldMapPackPath,
    [string]$ContentPath,
    [string]$ProfilePath
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$godot = Resolve-GodotEditor
Use-WorkspaceGodotUserDirectory
$arguments = @(
    "--path", $script:GodotProject,
    "res://scenes/Game.tscn",
    "--", "--screen", $Screen, "--stage", $Stage, "--difficulty", $Difficulty
)
if ($PackPath) {
    $pack = (Resolve-Path -LiteralPath $PackPath -ErrorAction Stop).Path
    $arguments += @("--pack", $pack)
}
if ($RegionPackPath) {
    $regionPack = (Resolve-Path -LiteralPath $RegionPackPath -ErrorAction Stop).Path
    $arguments += @("--region-pack", $regionPack)
}
if ($CreaturePackPath) {
    $creaturePack = (Resolve-Path -LiteralPath $CreaturePackPath -ErrorAction Stop).Path
    $arguments += @("--creature-pack", $creaturePack)
}
if ($WorldMapPackPath) {
    $worldMapPack = (Resolve-Path -LiteralPath $WorldMapPackPath -ErrorAction Stop).Path
    $arguments += @("--worldmap-pack", $worldMapPack)
}
if ($ContentPath) {
    $content = (Resolve-Path -LiteralPath $ContentPath -ErrorAction Stop).Path
    $arguments += @("--content", $content)
}
if ($ProfilePath) {
    $profile = (Resolve-Path -LiteralPath $ProfilePath -ErrorAction Stop).Path
    $arguments += @('--profile', $profile)
}
$quotedArguments = $arguments | ForEach-Object { '"' + ([string]$_).Replace('"', '\"') + '"' }
Start-Process -FilePath $godot -ArgumentList $quotedArguments
