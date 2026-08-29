<#
.SYNOPSIS
Removes generated build outputs, logs and result files from the demo solution.
#>

$root = Split-Path -Parent $PSScriptRoot
$resolvedRoot = (Resolve-Path $root).Path

$targets = @(
    (Join-Path $resolvedRoot "bin"),
    (Join-Path $resolvedRoot "obj"),
    (Join-Path $resolvedRoot "artifacts"),
    (Join-Path $resolvedRoot "src\DemoSolution.Empty\bin"),
    (Join-Path $resolvedRoot "src\DemoSolution.Empty\obj"),
    (Join-Path $resolvedRoot "tests\DemoSolution.Empty.Tests\bin"),
    (Join-Path $resolvedRoot "tests\DemoSolution.Empty.Tests\obj")
)

foreach ($target in $targets) {
    if (Test-Path $target) {
        # Remove only directories rooted inside this standalone solution.
        Remove-Item -LiteralPath $target -Recurse -Force
    }
}

Get-ChildItem -LiteralPath (Join-Path $resolvedRoot "logs") -Filter *.log -File -ErrorAction SilentlyContinue |
    Remove-Item -Force

Get-ChildItem -LiteralPath (Join-Path $resolvedRoot "results") -Filter *.json -File -ErrorAction SilentlyContinue |
    Remove-Item -Force
