#Requires -Version 7.3
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ClientData,
    [ValidateRange(1,4)][int]$Jobs=2,
    [switch]$Rebuild,
    [switch]$SkipGameMedia,
    [switch]$Android
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$client = (Resolve-Path -LiteralPath $ClientData).Path
$original = @{}
function Restore-WarVariable([string]$Name) {
    # SetEnvironmentVariable coerces a missing value to an empty string in
    # PowerShell. An empty WAR_MEDIA would mask the runtime's default path.
    if ($null -eq $original[$Name]) {
        Remove-Item -LiteralPath "Env:$Name" -ErrorAction SilentlyContinue
    } else {
        [Environment]::SetEnvironmentVariable($Name,$original[$Name])
    }
}
foreach ($key in 'APPDATA','LOCALAPPDATA','NUGET_PACKAGES','PYTHONUTF8','WAR_MEDIA') {
    $original[$key]=[Environment]::GetEnvironmentVariable($key)
}
Push-Location $script:RepositoryRoot
try {
    $env:PYTHONUTF8='1'
    $env:WAR_MEDIA=Join-Path $script:RepositoryRoot '_work/war-media'
    & ./tools/doctor.ps1 -RequireAndroid:$Android
    if (-not (Get-ChildItem -LiteralPath $client -File -Filter '*.mpq')) {
        throw 'Supply the Vanilla 1.12.1 Data directory containing the client MPQs.'
    }
    python -c "import sys, numpy, PIL; assert sys.version_info >= (3,11)"
    if ($LASTEXITCODE) { throw 'Install Python 3.11+ and the dependencies in requirements.txt.' }
    dotnet restore ScrollsAndSlots.sln
    if ($LASTEXITCODE) { throw 'Solution restore failed.' }
    dotnet test ScrollsAndSlots.sln --no-restore
    if ($LASTEXITCODE) { throw 'Tests failed.' }
    dotnet build tools/extractor/Arpg.PackBuilder -c Release
    if ($LASTEXITCODE) { throw 'Extractor build failed.' }
    $options = @('--client-data',$client,'--jobs',$Jobs)
    if ($Rebuild) { $options += '--rebuild' }
    python tools/extract.py @options
    if ($LASTEXITCODE) { throw 'Extraction failed. Check _work/extracted/logs.' }
    if (-not $SkipGameMedia) {
        python tools/game_media.py
        if ($LASTEXITCODE) { throw 'Original game media installation failed. See INSTALL-AGENT.md.' }
    }
    $mediaArgs = @('--client-data',$client)
    if ($Rebuild) { $mediaArgs += '--rebuild' }
    python tools/prepare-media.py @mediaArgs
    if ($LASTEXITCODE) { throw 'Media assembly failed.' }
    python tools/check_camp_maps.py
    if ($LASTEXITCODE) { throw 'Camp map validation failed.' }
    # Import and QA redirect AppData. Keep SDK, templates and signing settings
    # in the user's normal locations for exports.
    try {
        & ./tools/import-godot.ps1
        & ./tools/verify-war.ps1 -Tours portraits
    } finally {
        foreach ($key in 'APPDATA','LOCALAPPDATA') {
            Restore-WarVariable $key
        }
    }
    & ./tools/export-windows.ps1
    & ./tools/verify-war.ps1 -Release -Tours library
    if ($Android) {
        & ./tools/export-android.ps1
        & ./tools/deploy-android.ps1 -CheckOnly
    }
} finally {
    Pop-Location
    foreach ($key in $original.Keys) {
        Restore-WarVariable $key
    }
}
