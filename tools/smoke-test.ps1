$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")
Use-WorkspaceGodotUserDirectory

$fixture = Join-Path ([System.IO.Path]::GetTempPath()) ("scrolls-slots-smoke-" + [guid]::NewGuid().ToString("N"))
try {
    $doctor = Join-Path $PSScriptRoot "PackDoctor\PackDoctor.csproj"
    & dotnet run --project $doctor --no-restore -- --self-test
    if ($LASTEXITCODE -ne 0) { throw "PackDoctor self-test failed." }
    & dotnet run --project $doctor --no-restore -- --create-smoke-pack $fixture
    if ($LASTEXITCODE -ne 0) { throw "Could not create the synthetic smoke pack." }

    $godot = Resolve-GodotConsole
    & $godot --headless --path $script:GodotProject res://scenes/M0.tscn -- --pack $fixture --smoke-test
    if ($LASTEXITCODE -ne 0) { throw "Godot runtime smoke test failed with exit code $LASTEXITCODE." }
}
finally {
    if (Test-Path -LiteralPath $fixture -PathType Container) {
        Remove-Item -LiteralPath $fixture -Recurse -Force
    }
}
