param(
    [string]$Configuration = "Release",
    [string]$OutputPath,
    [string]$VersionSuffix,
    [string]$Source,
    [string]$ApiKey
)

<#
.SYNOPSIS
Packs the standalone demo solution into a NuGet package.

.DESCRIPTION
By default the package is only created under artifacts/nuget so nothing leaves
the machine. Pushing is opt-in: provide -Source (and -ApiKey when the feed
requires one) to publish the produced package explicitly.
#>

$root = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $root "src\DemoSolution.Empty\DemoSolution.Empty.fsproj"

if (-not $OutputPath) {
    $OutputPath = Join-Path $root "artifacts\nuget"
}

if (-not (Test-Path $OutputPath)) {
    New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
}

$packArgs = @(
    "pack", $projectPath,
    "--configuration", $Configuration,
    "--output", $OutputPath
)

if ($VersionSuffix) {
    $packArgs += @("--version-suffix", $VersionSuffix)
}

# Pack is always local: the artifacts folder is the deliverable of this macro.
dotnet @packArgs

if ($LASTEXITCODE -ne 0) {
    throw "dotnet pack failed with exit code $LASTEXITCODE."
}

$package = Get-ChildItem -LiteralPath $OutputPath -Filter *.nupkg -File |
    Where-Object { $_.Name -notlike "*.snupkg" } |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $package) {
    throw "No .nupkg produced in $OutputPath."
}

Write-Host "Package created: $($package.FullName)"

if (-not $Source) {
    Write-Host "No -Source provided: push skipped. Publish manually with:"
    Write-Host "  dotnet nuget push `"$($package.FullName)`" --source <feed> --api-key <key>"
    return
}

# Push only happens when the caller explicitly names a destination feed.
$pushArgs = @(
    "nuget", "push", $package.FullName,
    "--source", $Source
)

if ($ApiKey) {
    $pushArgs += @("--api-key", $ApiKey)
}

dotnet @pushArgs

if ($LASTEXITCODE -ne 0) {
    throw "dotnet nuget push failed with exit code $LASTEXITCODE."
}
