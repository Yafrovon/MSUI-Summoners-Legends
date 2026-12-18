$script:RepositoryRoot = Split-Path -Parent $PSScriptRoot
$script:GodotProject = Join-Path $script:RepositoryRoot "godot"

function Resolve-GodotConsole {
    if ($env:GODOT_CONSOLE -and (Test-Path -LiteralPath $env:GODOT_CONSOLE -PathType Leaf)) {
        return (Resolve-Path -LiteralPath $env:GODOT_CONSOLE).Path
    }
    if ($env:GODOT_EDITOR -and (Test-Path -LiteralPath $env:GODOT_EDITOR -PathType Leaf)) {
        return (Resolve-Path -LiteralPath $env:GODOT_EDITOR).Path
    }
    $command = Get-Command godot -ErrorAction SilentlyContinue
    if ($command) { return $command.Source }
    $localPath = Join-Path $script:RepositoryRoot '_work/godot-console.txt'
    if (Test-Path -LiteralPath $localPath -PathType Leaf) {
        $exe = (Get-Content -LiteralPath $localPath -Raw).Trim()
        if ($exe -and (Test-Path -LiteralPath $exe -PathType Leaf)) {
            return (Resolve-Path -LiteralPath $exe).Path
        }
    }
    throw "Godot 4.6 Mono console executable not found. Set GODOT_CONSOLE."
}

function Resolve-GodotEditor {
    if ($env:GODOT_EDITOR -and (Test-Path -LiteralPath $env:GODOT_EDITOR -PathType Leaf)) {
        return (Resolve-Path -LiteralPath $env:GODOT_EDITOR).Path
    }
    return Resolve-GodotConsole
}

function Use-WorkspaceGodotUserDirectory {
    # Godot's C# SDK is a NuGet SDK. Preserve the existing offline package cache
    # before redirecting AppData into the workspace sandbox.
    if (-not $env:NUGET_PACKAGES) {
        $userPackages = Join-Path $env:USERPROFILE ".nuget\packages"
        $godotSdk = Join-Path $userPackages "godot.net.sdk\4.6.3"
        if (Test-Path -LiteralPath $godotSdk -PathType Container) {
            $env:NUGET_PACKAGES = $userPackages
        }
    }
    $userRoot = Join-Path $script:RepositoryRoot "_work\godot-user"
    $roaming = Join-Path $userRoot "AppData\Roaming"
    $local = Join-Path $userRoot "AppData\Local"
    New-Item -ItemType Directory -Path $roaming -Force | Out-Null
    New-Item -ItemType Directory -Path $local -Force | Out-Null
    $env:APPDATA = $roaming
    $env:LOCALAPPDATA = $local
}

function Resolve-AndroidSdk {
    foreach ($candidate in @($env:ANDROID_HOME, $env:ANDROID_SDK_ROOT, "$env:LOCALAPPDATA\Android\Sdk")) {
        if ($candidate -and (Test-Path -LiteralPath $candidate -PathType Container)) { return $candidate }
    }
    throw "Android SDK not found. Set ANDROID_HOME or ANDROID_SDK_ROOT."
}

function Resolve-Adb {
    $sdk = Resolve-AndroidSdk
    $adb = Join-Path $sdk "platform-tools\adb.exe"
    if (-not (Test-Path -LiteralPath $adb -PathType Leaf)) { throw "adb.exe not found under $sdk" }
    return $adb
}
