param([Parameter(Mandatory = $true)][string]$PackPath)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "common.ps1")
Use-WorkspaceGodotUserDirectory
$project = Join-Path $PSScriptRoot "PackDoctor\PackDoctor.csproj"
$pack = (Resolve-Path -LiteralPath $PackPath -ErrorAction Stop).Path
& dotnet run --project $project -p:NuGetAudit=false -- $pack
if ($LASTEXITCODE -ne 0) { throw "Pack validation failed." }
