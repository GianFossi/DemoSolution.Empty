param(
    [string]$Configuration = "Release"
)

<#
.SYNOPSIS
Runs the test suite of the standalone demo solution.
#>

$root = Split-Path -Parent $PSScriptRoot
$solutionPath = Join-Path $root "DemoSolution.Empty.sln"

# Keep tests solution-wide so new projects join the same command automatically.
dotnet test $solutionPath --configuration $Configuration
