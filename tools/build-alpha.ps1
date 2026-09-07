param(
    [string]$ClientData,
    [string]$TbcClientData,
    [switch]$SkipAssets,
    [switch]$RebuildAssets,
    [switch]$Reauthor,
    [switch]$BalanceAudits
)

# Build/verification only. Never launches Godot, a game, a server or a network listener.
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
$taskPacks = Join-Path $taskRoot '_work/packs'
$machineFile = Join-Path $taskRoot '_work/machine.json'
$machine = if (Test-Path -LiteralPath $machineFile) { Get-Content -LiteralPath $machineFile -Raw | ConvertFrom-Json -AsHashtable } else { @{} }
if (-not $ClientData) { $ClientData = $machine.ClientData }
if (-not $TbcClientData) { $TbcClientData = $machine.TbcClientData }
if (-not $TbcClientData) { $TbcClientData = Join-Path $taskRoot '_work/sources/tbc-client' }
$taskLogs = Join-Path $taskRoot '_work/alpha-build-logs'
New-Item -ItemType Directory -Force -Path $taskLogs | Out-Null
Push-Location $taskRoot
try {
    function Invoke-BuildStep([string]$Name, [string]$Executable, [string[]]$Arguments) {
        $log = Join-Path $taskLogs ($Name + '.log')
        & $Executable @Arguments > $log 2>&1
        if ($LASTEXITCODE -ne 0) { Get-Content -LiteralPath $log -Tail 30; throw "$Name failed. See $log" }
        Write-Host "$Name passed."
    }
    Invoke-BuildStep 'solution-build' 'dotnet' @('build','ScrollsAndSlots.sln','--no-restore','--verbosity','minimal')
    $builder = Join-Path $taskRoot 'src/PackBuilder/bin/Debug/net9.0/ScrollsAndSlots.PackBuilder.dll'
    function Build-Pack([string]$Name, [string[]]$Arguments) {
        $path = Join-Path $taskPacks $Name
        if (-not $RebuildAssets -and (Test-Path -LiteralPath (Join-Path $path 'manifest.json'))) { return }
        if ($Name -in @('vanilla-gear','vanilla-spell-icons')) { $Arguments += @('--tbc-data',$TbcClientData) }
        Invoke-BuildStep ('pack-' + $Name) 'dotnet' (@($builder) + $Arguments + @('--client-data',$ClientData,'--output',$path,'--force'))
    }
    if (-not $SkipAssets) {
        if (-not $ClientData -or -not (Test-Path -LiteralPath $ClientData -PathType Container)) { throw 'Supply the local vanilla client Data directory with -ClientData, or use -SkipAssets.' }
        if (-not (Test-Path -LiteralPath $TbcClientData -PathType Container)) { throw 'Supply the local TBC 2.4.3 Data directory with -TbcClientData (required for imported equipment).' }
        New-Item -ItemType Directory -Force -Path $taskPacks | Out-Null
        Build-Pack 'elwynn-northshire' @('vanilla-region','--region','elwynn-northshire','--map','Azeroth','--world-x','-8949.95','--world-y','-132.493','--world-z','83.5312','--half-extent','200')
        foreach ($file in @('campaign-regions.json','activity-regions.json')) {
            $plan = Get-Content -LiteralPath (Join-Path $taskRoot "content/planning/$file") -Raw | ConvertFrom-Json
            foreach ($region in $plan.regions) {
                $argsForRegion = @('vanilla-region','--region',$region.regionId,'--map',$region.map)
                foreach ($binding in @(@('world-x','worldX'),@('world-y','worldY'),@('world-z','worldZ'),@('half-extent','halfExtent'))) {
                    $argsForRegion += @('--' + $binding[0], ([double]$region.($binding[1])).ToString([Globalization.CultureInfo]::InvariantCulture))
                }
                Build-Pack $region.regionId $argsForRegion
            }
        }
        foreach ($race in @('Human','Orc','Dwarf','Night Elf','Undead','Tauren','Gnome','Troll')) {
            foreach ($sex in @('Male','Female')) {
                $name = 'vanilla-' + $race.ToLowerInvariant().Replace(' ','-') + '-' + $sex.ToLowerInvariant()
                Build-Pack $name @('vanilla-character','--race',$race,'--sex',$sex)
            }
        }
        $creaturePlan = Get-Content content/planning/creature-packs.json -Raw | ConvertFrom-Json
        Build-Pack 'northshire-creatures' @('vanilla-creatures','--pack-id','northshire','--displays',($creaturePlan.northshire -join ','))
        $bosses = Get-Content content/planning/boss-appearances.json -Raw | ConvertFrom-Json
        Build-Pack 'activity-creatures' @('vanilla-creatures','--pack-id','activity-creatures','--displays',(($bosses.bosses.displayId | Sort-Object -Unique) -join ','))
        Build-Pack 'vanilla-worldmap' @('vanilla-worldmap')
        Build-Pack 'vanilla-ui' @('vanilla-ui')
        foreach ($kind in @('appearance','gear','spell-icons','spell-visuals')) {
            Build-Pack ('vanilla-' + $kind) @('vanilla-' + $kind,'--content',(Join-Path $taskRoot 'content'))
        }
    }
    if ($Reauthor) {
        Invoke-BuildStep 'author-alpha' 'python' @('scripts/author-alpha.py','--require-surveys')
        if (-not $SkipAssets) {
            foreach ($kind in @('gear','spell-icons','spell-visuals')) {
                $taskArguments = @($builder,('vanilla-' + $kind),'--client-data',$ClientData,'--content','content','--output',(Join-Path $taskPacks ('vanilla-' + $kind)),'--force')
                if ($kind -in @('gear','spell-icons')) { $taskArguments += @('--tbc-data',$TbcClientData) }
                Invoke-BuildStep ('reauthored-' + $kind) 'dotnet' $taskArguments
            }
        }
    }
    Invoke-BuildStep 'full-tests' 'dotnet' @('test','ScrollsAndSlots.sln','--no-restore','--verbosity','minimal')
    Invoke-BuildStep 'owner-qa-validation' 'dotnet' @('tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll','--validate-owner-qa','content')
    Invoke-BuildStep 'godot-build' 'dotnet' @('build','godot/ScrollsAndSlots.M0.csproj','--no-restore','--verbosity','minimal')
    Invoke-BuildStep 'godot-release-build' 'dotnet' @('build','godot/ScrollsAndSlots.M0.csproj','--no-restore','--configuration','Release','--verbosity','minimal')
    Invoke-BuildStep 'doctor-build' 'dotnet' @('build','tools/PackDoctor/PackDoctor.csproj','--no-restore','--verbosity','quiet')
    Invoke-BuildStep 'doctor-self-test' 'dotnet' @('tools/PackDoctor/bin/Debug/net9.0/PackDoctor.dll','--self-test')
    Invoke-BuildStep 'all-packs' 'dotnet' @('tools/PackDoctor/bin/Debug/net9.0/PackDoctor.dll','--all',$taskPacks)
    Invoke-BuildStep 'content-contract' 'dotnet' @('tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll','--content-audit','content',(Join-Path $taskLogs 'content-contract.json'))
    Invoke-BuildStep 'schemas' 'dotnet' @('tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll','--export-schemas','content/schemas')
    Invoke-BuildStep 'asset-coverage' 'python' @('scripts/audit-alpha-packs.py')
    if (Test-Path -LiteralPath '_work/sources/equipment-source-ledger.json') { Invoke-BuildStep 'source-equipment-coverage' 'python' @('scripts/audit-source-equipment.py') }
    if ($BalanceAudits) {
        foreach ($audit in @('alpha','mode','pacing','inventory')) {
            Invoke-BuildStep ($audit + '-audit') 'dotnet' @('tools/Game.Sim/bin/Debug/net9.0/ScrollsAndSlots.Game.Sim.dll',('--' + $audit + '-audit'),'content',(Join-Path $taskLogs ($audit + '.json')))
        }
    } else {
        Write-Host 'Optional balance/pacing simulations: rerun with -BalanceAudits. Combat losses are documented separately from build integrity.'
    }
    Write-Host 'Alpha source, tests and asset verification complete. See docs/HUB-GEAR-VERIFICATION-2026-09-06.md for the separate live verification status.'
    Write-Host (Join-Path $taskRoot 'godot/.godot/mono/temp/bin/Debug/ScrollsAndSlots.M0.dll')
} finally { Pop-Location }
