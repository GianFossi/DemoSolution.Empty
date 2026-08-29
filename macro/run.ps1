param(
    [string]$Configuration = "Release",
    [string]$InputPath,
    [string]$OutputPath,
    [string]$LogPath
)

<#
.SYNOPSIS
Runs the standalone demo solution with default folders.
#>

$root = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $root "src\DemoSolution.Empty\DemoSolution.Empty.fsproj"

if (-not $InputPath) {
    $InputPath = Join-Path $root "inputs\sample-input.json"
}

if (-not $OutputPath) {
    $OutputPath = Join-Path $root "results\sample-output.json"
}

if (-not $LogPath) {
    $LogPath = Join-Path $root "logs\run.log"
}

# Pass explicit file paths so the application stays deterministic.
dotnet run --project $projectPath --configuration $Configuration -- `
    --input $InputPath `
    --output $OutputPath `
    --log $LogPath
