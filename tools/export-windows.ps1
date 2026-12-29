param([switch]$Vineyard, [switch]$SoundPass, [switch]$CombatPass, [switch]$Rewards, [switch]$Menus, [switch]$FirstCall)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$folder = Join-Path $script:RepositoryRoot 'builds/windows'
if ($FirstCall) {
    if ($Menus -or $Rewards -or $CombatPass -or $Vineyard -or $SoundPass) { throw 'Choose one Windows export at a time.' }
    $folder = Join-Path $script:RepositoryRoot 'builds/first-call'
}
if ($Menus) {
    if ($Rewards -or $CombatPass -or $Vineyard -or $SoundPass) { throw 'Choose one Windows export at a time.' }
    $folder = Join-Path $script:RepositoryRoot 'builds/menus'
}
if ($Rewards) {
    if ($CombatPass -or $Vineyard -or $SoundPass) { throw 'Choose one Windows export at a time.' }
    $folder = Join-Path $script:RepositoryRoot 'builds/rewards'
}
if ($CombatPass) {
    if ($Vineyard -or $SoundPass) { throw 'Choose one Windows export at a time.' }
    $folder = Join-Path $script:RepositoryRoot 'builds/combat'
}
if ($Vineyard) { $folder = Join-Path $script:RepositoryRoot 'builds/vineyard' }
if ($SoundPass) {
    if ($Vineyard) { throw 'Choose one Windows export at a time.' }
    $folder = Join-Path $script:RepositoryRoot 'builds/phase1'
}
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$target = Join-Path $folder 'MSUI-Summoners-Legends.exe'
if ($Vineyard) { $target = Join-Path $folder 'MSUI-Vineyard.exe' }
& (Resolve-GodotConsole) --headless --path $script:GodotProject --export-release 'Windows Desktop' $target
if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $target)) { throw 'Windows export failed.' }
. (Join-Path $PSScriptRoot 'launcher-icons.ps1')
Set-WindowsLauncherIcon $target
if ($FirstCall) {
    Set-Content -LiteralPath (Join-Path $folder 'Try Arcane Surge.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --summon-preview circle'
    Set-Content -LiteralPath (Join-Path $folder 'Try Campaign Stories.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --tour storybook'
    Set-Content -LiteralPath (Join-Path $folder 'Try The Long Way Home.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --tour storybook --region 11'
    Set-Content -LiteralPath (Join-Path $folder 'Watch The Long Way Home.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --tour storybook --region 11 --play through'
    Set-Content -LiteralPath (Join-Path $folder 'Try The Ending.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --tour storybook --region 40'
    Set-Content -LiteralPath (Join-Path $folder 'Try Growth.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --tour growth --film menu'
    Set-Content -LiteralPath (Join-Path $folder 'Try Opening.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --first-call preview'
}
if ($Menus -or $FirstCall) {
    Set-Content -LiteralPath (Join-Path $folder 'Try Menus.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --menu-preview camp'
}
if ($Rewards -or $Menus -or $FirstCall) {
    Set-Content -LiteralPath (Join-Path $folder 'Try Northshire.cmd') -Encoding ascii -Value '@start "" "%~dp0MSUI-Summoners-Legends.exe" -- --reward-preview northshire'
}
Write-Output $target
