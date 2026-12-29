param([string]$OutputPath)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")
& (Join-Path $PSScriptRoot "doctor.ps1") -RequireAndroid

if (-not $OutputPath) {
    $OutputPath = Join-Path $script:RepositoryRoot "builds\android\msui-summoners-legends-debug.apk"
}
$resolvedOutput = [System.IO.Path]::GetFullPath($OutputPath)
$outputDirectory = Split-Path -Parent $resolvedOutput
New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
if (Test-Path -LiteralPath $resolvedOutput -PathType Leaf) {
    Remove-Item -LiteralPath $resolvedOutput -Force
}

$godot = Resolve-GodotConsole
. (Join-Path $PSScriptRoot 'launcher-icons.ps1')
New-AndroidLauncherIcons
$logPath = Join-Path ([System.IO.Path]::GetTempPath()) ("scrolls-slots-android-export-" + [guid]::NewGuid().ToString("N") + ".log")
try {
    & $godot --headless --path $script:GodotProject --log-file $logPath --export-debug "Android Debug" $resolvedOutput
    if ($LASTEXITCODE -ne 0) { throw "Android export failed with exit code $LASTEXITCODE." }
    $engineErrors = Select-String -LiteralPath $logPath -Pattern '^ERROR:' -ErrorAction SilentlyContinue |
        Where-Object { $_.Line -notmatch 'EditorSettings not instantiated yet' }
    if ($engineErrors) {
        $engineErrors | ForEach-Object { Write-Error $_.Line }
        throw "Godot reported $($engineErrors.Count) export error(s)."
    }
    if (-not (Test-Path -LiteralPath $resolvedOutput -PathType Leaf)) { throw "Godot did not create $resolvedOutput" }
    $zip = [IO.Compression.ZipFile]::OpenRead($resolvedOutput)
    try {
        foreach ($part in 'scenes/Game.tscn.remap','shaders/ability.gdshader','shaders/circle_seal.gdshader','shaders/circle_scroll.gdshader','shaders/circle_light.gdshader','shaders/circle_orb.gdshader','shaders/muster.gdshader','shaders/circle_stream.gdshader','shaders/growth_spirit.gdshader','shaders/skill_halo.gdshader','shaders/sculpt_glow.gdshader','shaders/sculpt_solid.gdshader','shaders/sculpt_mask.gdshader','shaders/vfx/fx_surface.gdshaderinc','shaders/vfx/fx_common.gdshaderinc','shaders/infuse.gdshader','shaders/spell_trail.gdshader','.godot/mono/publish/arm64/ScrollsAndSlots.Game.Core.dll') {
            if (-not $zip.GetEntry("assets/$part")) { throw "Missing APK entry $part" }
        }
        foreach ($n in 0..22) {
            $file = 'abilities-{0:D2}.png' -f $n
            if (-not $zip.GetEntry("assets/art/abilities/$file.import") -or
                -not ($zip.Entries.FullName -like "assets/.godot/imported/$file-*.ctex")) {
                throw "Missing packaged ability sheet $file"
            }
        }
    } finally { $zip.Dispose() }
    Write-Host "Exported: $resolvedOutput"
}
finally {
    $resolvedLog = [System.IO.Path]::GetFullPath($logPath)
    $resolvedTemp = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath()).TrimEnd([System.IO.Path]::DirectorySeparatorChar) + [System.IO.Path]::DirectorySeparatorChar
    if ($resolvedLog.StartsWith($resolvedTemp, [System.StringComparison]::OrdinalIgnoreCase) -and (Test-Path -LiteralPath $resolvedLog -PathType Leaf)) {
        Remove-Item -LiteralPath $resolvedLog -Force
    }
}
