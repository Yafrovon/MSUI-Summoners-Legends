# Only routine captures explicitly placed in the disposable folder participate.
[CmdletBinding(SupportsShouldProcess)]
param([switch]$Apply)

$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
$folder = Join-Path $root '_work/review/disposable'
$cutoff = [DateTime]::UtcNow.AddHours(-3)

function Test-CaptureDirectory {
    $path = $root
    foreach ($segment in '_work', 'review', 'disposable') {
        $path = Join-Path $path $segment
        if (-not (Test-Path -LiteralPath $path -PathType Container)) { return $false }
        $directory = Get-Item -LiteralPath $path -Force
        if ($directory.Attributes -band [IO.FileAttributes]::ReparsePoint) {
            throw "Refusing linked directory $path"
        }
        if (Test-Path -LiteralPath (Join-Path $path '.keep')) { return $false }
    }
    return $true
}

if (-not (Test-CaptureDirectory)) {
    Write-Output 'No disposable capture folder or cleanup protected by .keep.'
    return
}
$shots = Get-ChildItem -LiteralPath $folder -File | Where-Object {
    $_.Name -cmatch '^routine-[A-Za-z0-9_-]+\.(png|webp|jpg)$' -and
    -not ($_.Attributes -band [IO.FileAttributes]::ReparsePoint)
} | Sort-Object LastWriteTimeUtc, Name -Descending
$count = 0
$bytes = 0L
foreach ($shot in ($shots | Select-Object -Skip 12)) {
    if ($shot.LastWriteTimeUtc -ge $cutoff) { continue }
    if (-not (Test-CaptureDirectory)) { break }
    if (Test-Path -LiteralPath ($shot.FullName + '.keep')) { continue }
    $current = Get-Item -LiteralPath $shot.FullName
    if ($current.DirectoryName -ne $folder -or $current.PSIsContainer -or
        ($current.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        $current.LastWriteTimeUtc -ne $shot.LastWriteTimeUtc -or
        $current.Length -ne $shot.Length) { continue }
    $size = $current.Length
    if ($Apply) {
        if (-not $PSCmdlet.ShouldProcess($current.FullName, 'Remove disposable capture')) { continue }
        Remove-Item -LiteralPath $current.FullName
    } else {
        Write-Output $current.FullName
    }
    $count++
    $bytes += $size
}
$action = if ($Apply) { 'Removed' } else { 'Eligible' }
Write-Output "$action $count routine images ($bytes bytes)."
