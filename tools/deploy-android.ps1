param([string]$ApkPath, [switch]$CheckOnly)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

if (-not $ApkPath) {
    $ApkPath = Join-Path $script:RepositoryRoot "builds\android\msui-summoners-legends-debug.apk"
}
$apk = (Resolve-Path -LiteralPath $ApkPath -ErrorAction Stop).Path
$media = Join-Path $script:RepositoryRoot '_work/war-media'
$index = Join-Path $media 'manifest.sha256'
if (-not (Test-Path -LiteralPath $index)) { throw 'Run python tools/prepare-media.py before deployment.' }
$files = foreach ($entry in Get-Content -LiteralPath $index) {
    if ($entry -notmatch '^([a-f0-9]{64})  ([A-Za-z0-9_-]+\.(glb|png|ttf|wav|mp3|json|grid))$') { throw "Bad manifest entry $entry" }
    $item = Get-Item -LiteralPath (Join-Path $media $Matches[2])
    if ($item.LinkType -or (Get-FileHash -LiteralPath $item.FullName).Hash -ne $Matches[1]) { throw "Invalid media $item" }
    $item
}
if (!$files -or $files.Name -notcontains 'friz.ttf') { throw 'Invalid media pack.' }
function Write-WarMediaArchive([System.IO.Stream]$Stream) {
    $writer = [System.Formats.Tar.TarWriter]::new($Stream, [System.Formats.Tar.TarEntryFormat]::Ustar, $true)
    try {
        foreach ($item in $files) { $writer.WriteEntry($item.FullName, $item.Name) }
        $writer.WriteEntry($index, 'manifest.sha256')
    } finally { $writer.Dispose() }
}
if ($CheckOnly) {
    Write-WarMediaArchive ([System.IO.Stream]::Null)
    Write-Output "Verified $($files.Count) local media files and archive generation."
    return
}
$adb = Resolve-Adb
& $adb install -r $apk
if ($LASTEXITCODE -ne 0) { throw "APK install failed." }
$package = 'com.yafrovon.superuiwar'
& $adb shell run-as $package mkdir -p files/war-media
if ($LASTEXITCODE) { throw 'Cannot prepare the private debug data directory.' }
# Stream files to the debug app over USB without placing assets on shared storage.
$process = [Diagnostics.ProcessStartInfo]::new($adb, "exec-in run-as $package tar -xf - -C files/war-media")
$process.UseShellExecute = $false
$process.RedirectStandardInput = $true
$copy = [Diagnostics.Process]::Start($process)
try {
    Write-WarMediaArchive $copy.StandardInput.BaseStream
} finally { $copy.StandardInput.Close() }
$copy.WaitForExit()
if ($copy.ExitCode) { throw "Failed to install private media." }
& $adb shell "run-as $package sh -c 'cd files/war-media && sha256sum -c manifest.sha256'" | Out-Null
if ($LASTEXITCODE) { throw 'Private data verification failed.' }
& $adb shell monkey -p $package -c android.intent.category.LAUNCHER 1
if ($LASTEXITCODE -ne 0) { throw "App launch failed." }
