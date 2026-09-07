param(
    [string]$ClientData,
    [string]$TbcClientData,
    [string]$GodotConsole,
    [string]$GodotEditor,
    [switch]$Restore
)
$ErrorActionPreference='Stop'
$taskRoot=Split-Path -Parent $PSScriptRoot
$localFile=Join-Path $taskRoot '_work/machine.json'
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $localFile)|Out-Null
$config=if(Test-Path -LiteralPath $localFile){Get-Content -LiteralPath $localFile -Raw|ConvertFrom-Json -AsHashtable}else{@{}}
foreach($key in @('ClientData','TbcClientData','GodotConsole','GodotEditor')) {
    $value=Get-Variable -Name $key -ValueOnly
    if($value){$config[$key]=(Resolve-Path -LiteralPath $value -ErrorAction Stop).Path}
}
[IO.File]::WriteAllText($localFile,($config|ConvertTo-Json))
Push-Location $taskRoot
try {
    git config --local core.hooksPath .githooks
    if($LASTEXITCODE -ne 0){throw 'Run this from a Git clone of SuperUI-War.'}
    if($Restore) {
        python -m pip install -r requirements-dev.txt
        if($LASTEXITCODE -ne 0){throw 'Python dependency installation failed.'}
        foreach($project in @('ScrollsAndSlots.sln','godot/ScrollsAndSlots.M0.csproj','tools/PackDoctor/PackDoctor.csproj')) {
            dotnet restore $project
            if($LASTEXITCODE -ne 0){throw "Restore failed: $project"}
        }
    }
    Write-Host 'Local paths saved under ignored _work/machine.json; Git source checks enabled.'
    Write-Host 'Inspect/update definitions: python scripts/game-catalog.py refresh'
    Write-Host 'Build local assets and verify: ./tools/build-alpha.ps1'
} finally {Pop-Location}
