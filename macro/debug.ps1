param(
    [string]$Configuration = "Debug"
)

<#
.SYNOPSIS
Builds the standalone demo solution with debug symbols so that both the
managed DLL and the native app host can be attached by the VS Code debugger.
#>

$root = Split-Path -Parent $PSScriptRoot
$solutionPath = Join-Path $root "DemoSolution.Empty.sln"

# Portable PDBs are required by the coreclr debugger for both launch modes.
dotnet build $solutionPath `
    --configuration $Configuration `
    -p:DebugType=portable `
    -p:DebugSymbols=true
