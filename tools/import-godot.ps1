$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")

$godot = Resolve-GodotConsole
Use-WorkspaceGodotUserDirectory
$project = Join-Path $script:GodotProject "ScrollsAndSlots.M0.csproj"
$nugetConfig = Join-Path $script:RepositoryRoot "NuGet.Config"
& dotnet restore $project --configfile $nugetConfig --ignore-failed-sources -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw "Godot C# restore failed with exit code $LASTEXITCODE." }
& dotnet build $project --no-restore
if ($LASTEXITCODE -ne 0) { throw "Godot C# build failed with exit code $LASTEXITCODE." }
& $godot --headless --path $script:GodotProject --editor --import --quit
if ($LASTEXITCODE -ne 0) { throw "Godot import failed with exit code $LASTEXITCODE." }
