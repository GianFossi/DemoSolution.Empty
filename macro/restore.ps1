<#
.SYNOPSIS
Restores NuGet packages and local dotnet tools for the demo solution.

.DESCRIPTION
Package versions come from Directory.Packages.props (central package
management); local tools come from .config/dotnet-tools.json.
#>

$root = Split-Path -Parent $PSScriptRoot
$solutionPath = Join-Path $root "DemoSolution.Empty.sln"

dotnet restore $solutionPath

if ($LASTEXITCODE -ne 0) {
    throw "dotnet restore failed with exit code $LASTEXITCODE."
}

# Tools are restored from the same macro so a fresh clone is buildable in one step.
Push-Location $root
try {
    dotnet tool restore
}
finally {
    Pop-Location
}

if ($LASTEXITCODE -ne 0) {
    throw "dotnet tool restore failed with exit code $LASTEXITCODE."
}
