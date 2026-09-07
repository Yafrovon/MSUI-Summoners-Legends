param(
    [Parameter(Mandatory = $true)][string]$ClientData,
    [string]$PacksRoot = "_work\packs",
    [float]$HalfExtent = 200,
    [switch]$Force
)

<#
.SYNOPSIS
    Build every pack the Northshire slice needs from a player-owned vanilla client.

.DESCRIPTION
    Runs the three PackBuilder commands the desktop game loads by default:
      1. vanilla-region      -> <PacksRoot>\elwynn-northshire   (terrain, abbey, doodads, arenas)
      2. vanilla-creatures   -> <PacksRoot>\northshire-creatures (kobolds, wolves, Hogger)
      3. vanilla-human-male  -> <PacksRoot>\vanilla-human-male  (the summon model with combat clips)
    Nothing client-derived is written anywhere except the pack directories, which are ignored.

.EXAMPLE
    .\tools\build-northshire.ps1 -ClientData "C:\Games\WoW 1.12.1\Data"
#>

$ErrorActionPreference = "Stop"
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$packs = if ([System.IO.Path]::IsPathRooted($PacksRoot)) { $PacksRoot } else { Join-Path $repositoryRoot $PacksRoot }
New-Item -ItemType Directory -Path $packs -Force | Out-Null

$forceArguments = @()
if ($Force) { $forceArguments = @("--force") }

$packBuilder = Join-Path $repositoryRoot "src\PackBuilder"

Write-Host "== Northshire region =="
& dotnet run --project $packBuilder -- vanilla-region `
    --client-data $ClientData `
    --output (Join-Path $packs "elwynn-northshire") `
    --region elwynn-northshire --map Azeroth `
    --world-x -8949.95 --world-y -132.493 --world-z 83.5312 `
    --half-extent $HalfExtent @forceArguments
if ($LASTEXITCODE -ne 0) { throw "vanilla-region failed with exit code $LASTEXITCODE." }

# Every creature display id content references, from _work/authoring/northshire-creatures.tsv.
# ContentDisplayIdsAreAllBuiltByThePackRecipe fails if content grows one this list does not build.
$creatureDisplays = @(
    "10913:kobold-vermin", "10912:kobold-worker", "365:kobold-laborer",
    "447:young-wolf", "604:timber-wolf", "903:mangy-wolf",
    "5035:defias-thug", "2361:defias-cutpurse", "2357:defias-bandit",
    "2359:defias-rogue-wizard", "3341:thuros-lightfingers", "2073:garrick-padfoot",
    "3167:northshire-guard", "3258:stormwind-guard", "2072:deputy-willem", "1859:marshal-mcbride",
    "5556:bombay", "5555:silver-tabby", "5554:orange-tabby", "5586:cornish-rex",
    "328:rabbit", "347:deer", "654:fawn", "1060:cow", "5585:cat",
    "384:hogger"
) -join ","

Write-Host "== Northshire creatures =="
& dotnet run --project $packBuilder --no-build -- vanilla-creatures `
    --client-data $ClientData `
    --output (Join-Path $packs "northshire-creatures") `
    --pack-id northshire `
    --displays $creatureDisplays @forceArguments
if ($LASTEXITCODE -ne 0) { throw "vanilla-creatures failed with exit code $LASTEXITCODE." }

Write-Host "== Human Male summon model =="
& dotnet run --project $packBuilder --no-build -- vanilla-human-male `
    --client-data $ClientData `
    --output (Join-Path $packs "vanilla-human-male") @forceArguments
if ($LASTEXITCODE -ne 0) { throw "vanilla-human-male failed with exit code $LASTEXITCODE." }

Write-Host "== Continent world maps =="
& dotnet run --project $packBuilder --no-build -- vanilla-worldmap `
    --client-data $ClientData `
    --output (Join-Path $packs "vanilla-worldmap") @forceArguments
if ($LASTEXITCODE -ne 0) { throw "vanilla-worldmap failed with exit code $LASTEXITCODE." }

Write-Host "All Northshire packs are current under $packs"
