param(
    [ValidateSet("start", "hub", "campaign", "battle", "gear", "glyphs", "roster", "summon", "modes", "chronicle")][string]$Screen = "start",
    [ValidateRange(1, 7)][int]$Stage = 1,
    [ValidateSet("Normal", "Hard", "Heroic")][string]$Difficulty = "Normal",
    [string]$MediaPath,
    [string]$ImportProfile
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$godot = Resolve-GodotEditor
if ($MediaPath) { $env:WAR_MEDIA = (Resolve-Path -LiteralPath $MediaPath).Path }
$arguments = @(
    "--path", $script:GodotProject,
    "res://scenes/Game.tscn",
    "--", "--screen", $Screen, "--stage", $Stage, "--difficulty", $Difficulty
)
if ($ImportProfile) {
    $arguments += @("--import-profile", (Resolve-Path -LiteralPath $ImportProfile).Path)
}
$quotedArguments = $arguments | ForEach-Object { '"' + ([string]$_).Replace('"', '\"') + '"' }
Start-Process -FilePath $godot -ArgumentList $quotedArguments
