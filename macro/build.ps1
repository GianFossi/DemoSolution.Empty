param(
    [string]$Configuration = "Debug"
)

<#
.SYNOPSIS
Builds the standalone demo solution.
#>

$root = Split-Path -Parent $PSScriptRoot
$solutionPath = Join-Path $root "DemoSolution.Empty.sln"

# Keep the macro self-contained so VS Code tasks can call it directly.
dotnet build $solutionPath --configuration $Configuration
