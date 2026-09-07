param(
    [ValidateSet("start", "hub", "campaign", "battle", "gear")][string]$Screen = "start",
    [ValidateRange(1, 18)][int]$Stage = 1,
    [ValidateSet("Normal", "Hard", "Heroic")][string]$Difficulty = "Normal",
    [string]$Output = "_work\screenshots\game-start.png",
    [string]$ContentPath,
    [switch]$Headless
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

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

$arguments = @()
if ($Headless) {
    # Godot's true headless display uses the dummy rasterizer, whose viewport has
    # no readable texture. Keep hardware rendering but place its deterministic
    # capture window well off-screen instead.
    Write-Host "Using off-screen render-window capture (Godot headless has no readable viewport)."
    $arguments += @("--position", "-32000,-32000")
}
$arguments += @(
    "--path", $script:GodotProject,
    "res://scenes/Game.tscn",
    "--", "--screen", $Screen, "--stage", $Stage, "--difficulty", $Difficulty,
    "--capture-game", $capture
)
if ($ContentPath) {
    $content = (Resolve-Path -LiteralPath $ContentPath -ErrorAction Stop).Path
    $arguments += @("--content", $content)
}

$godot = Resolve-GodotConsole
Use-WorkspaceGodotUserDirectory
& $godot @arguments
if ($LASTEXITCODE -ne 0) { throw "Godot game capture failed with exit code $LASTEXITCODE." }
if (-not (Test-Path -LiteralPath $capture -PathType Leaf)) {
    throw "Godot reported success but did not create $capture"
}
Write-Host "Captured game screen: $capture"
