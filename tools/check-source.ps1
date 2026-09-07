param([switch]$SkipRestore)
$ErrorActionPreference='Stop'
$taskRoot=Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    python scripts/repository-guard.py
    if($LASTEXITCODE -ne 0){throw 'Source boundary check failed.'}
    python scripts/game-catalog.py check
    if($LASTEXITCODE -ne 0){throw 'Refresh and review the catalogue first.'}
    python -m unittest discover -s tests/workflow -v
    if($LASTEXITCODE -ne 0){throw 'Workflow tests failed.'}
    $argsForTests=@('test','ScrollsAndSlots.sln','--verbosity','minimal')
    if($SkipRestore){$argsForTests+='--no-restore'}
    dotnet @argsForTests
    if($LASTEXITCODE -ne 0){throw 'Source tests failed.'}
    New-Item -ItemType Directory -Force -Path _work/source-check|Out-Null
    dotnet run --project tools/Game.Sim -- --content-audit content _work/source-check/content.json
    if($LASTEXITCODE -ne 0){throw 'Game definitions failed semantic validation.'}
    Write-Host 'Source and metadata verified without client files.'
}finally{Pop-Location}
