param(
    [ValidateSet('full','batch','spells','clearance','performance','farm','rooms','infusion','spellkits','frontier','village','library','homes','depths','colors','portraits','models','pace','sculpt','skins','vineyard','sound','combat','rewards','menus','adventure','opening','title')]
    [string[]]$Tours = @('full','batch','spells','clearance'),
    [switch]$Release
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$review = Join-Path $script:RepositoryRoot '_work/review'
$kept = Join-Path $review 'kept'
New-Item -ItemType Directory -Path $kept -Force | Out-Null
if (-not (Test-Path (Join-Path $script:RepositoryRoot '_work/war-media/friz.ttf'))) {
    throw 'Local media missing. Run tools/build-game.ps1 -ClientData <Vanilla Data folder>.'
}
if ($Release) {
    $exe = Join-Path $script:RepositoryRoot 'builds/windows/Summoners-Legend.exe'
} else {
    $exe = Resolve-GodotConsole
    Use-WorkspaceGodotUserDirectory
    dotnet build $script:GodotProject --no-restore
    if ($LASTEXITCODE) { throw 'Client build failed.' }
}
if ($Tours -contains 'depths') {
    $proof = Join-Path $review 'earned-proof'
    dotnet run --project (Join-Path $script:RepositoryRoot 'tools/Game.Sim') -c Release --no-restore -- --ladder 1 1 $proof
    if ($LASTEXITCODE) { throw 'Earned account failed to clear the ladder.' }
    Copy-Item -LiteralPath (Join-Path $proof 'earned.json') -Destination (Join-Path $kept 'earned.json')
}
foreach ($tour in $Tours) {
    $prefix = if ($Release) { 'release' } else { 'editor' }
    $log = Join-Path $review "$prefix-$tour.log"
    $arguments = @('--position','-32000,-32000','--audio-driver','Dummy','--log-file',$log)
    if (-not $Release) { $arguments += @('--path',$script:GodotProject) }
    if ($tour -eq 'spellkits') { $arguments += '--disable-vsync' }
    if ($tour -notin 'performance','farm') {
        $arguments += @('--fixed-fps',$(if ($tour -eq 'batch') { '8' } else { '30' }))
    }
    $arguments += @('--quit-after',$(if ($tour -eq 'sculpt') { '120000' } elseif ($tour -eq 'spellkits') { '30000' } else { '24000' }),'--','--tour',$tour,'--evidence',$kept)
    & $exe @arguments | Out-Null
    if ($LASTEXITCODE) { throw "Client failed. Inspect $log" }
    $expect = switch ($tour) {
        'full' { 'QA JOURNEY complete True' }
        'menus' { 'MENUS PASS' }
        'adventure' { 'ADVENTURE PASS' }
        'title' { 'TITLE PASS' }
        'opening' { 'OPENING PASS' }
        'rewards' { 'REWARDS PASS' }
        'combat' { 'COMBAT PASS' }
        'sound' { 'SOUND PASS casts=712 slots=1520' }
        'vineyard' { 'VINEYARD PASS mode=play .*win=True actions=11 drops=1 gold=856' }
        'batch' { 'BATCH True wins=20 drops=20' }
        'spells' { 'SPELL PASS' }
        'spellkits' { 'KITS PASS 708' }
        'rooms' { 'ROOMS PASS' }
        'infusion' { 'INFUSION PASS' }
        'clearance' { 'CLEARANCE PASS 453 scenes, 1151 formations' }
        'frontier' { 'FRONTIER PASS' }
        'village' { 'VILLAGE PASS' }
        'homes' { 'HOMES PASS' }
        'colors' { 'COLORS PASS 817 tiles' }
        'depths' { 'DEPTHS PASS' }
        'library' { 'LIBRARY PASS' }
        'models' { 'MODELS PASS 300' }
        'portraits' { 'PORTRAITS PASS 100 families, 1000 elemental portraits' }
        'pace' { 'PACE PASS' }
        'sculpt' { 'SCULPT PASS \d+ of \d+' }
        'skins' { 'SKINS PASS \d+' }
        default { 'PERF PASS' }
    }
    $lines = Get-Content -LiteralPath $log
    if ($lines -match 'ERROR:|Unhandled exception|^WARNING:' -or -not ($lines -match $expect)) {
        throw "Verification failed. Inspect $log"
    }
    if ($tour -eq 'portraits') {
        python (Join-Path $PSScriptRoot 'install-portraits.py')
        if ($LASTEXITCODE) { throw 'Portrait installation failed.' }
    }
    Write-Output ($lines -match $expect)
}
