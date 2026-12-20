$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$folder = Join-Path $script:RepositoryRoot 'builds/windows'
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$target = Join-Path $folder 'MSUI-Summoners-Legends.exe'
& (Resolve-GodotConsole) --headless --path $script:GodotProject --export-release 'Windows Desktop' $target
if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $target)) { throw 'Windows export failed.' }
. (Join-Path $PSScriptRoot 'launcher-icons.ps1')
Set-WindowsLauncherIcon $target
Write-Output $target
