param(
    [switch]$Check
)

<#
.SYNOPSIS
Formats the F# sources with Fantomas, or verifies formatting with -Check.

.DESCRIPTION
Style comes from the fsharp_* keys in .editorconfig. Use -Check in CI or in a
verification gate: it reports unformatted files instead of rewriting them.
#>

$root = Split-Path -Parent $PSScriptRoot
$targets = @(
    (Join-Path $root "src"),
    (Join-Path $root "tests")
)

Push-Location $root
try {
    if ($Check) {
        dotnet fantomas --check @targets
        # Fantomas returns 99 when files need formatting; keep that distinct from a crash.
        if ($LASTEXITCODE -eq 99) {
            throw "Formatting check failed: run .\macro\format.ps1 to fix the files listed above."
        }
    }
    else {
        dotnet fantomas @targets
    }
}
finally {
    Pop-Location
}

if ($LASTEXITCODE -ne 0 -and $LASTEXITCODE -ne 99) {
    throw "fantomas failed with exit code $LASTEXITCODE."
}
