param(
    [string]$Configuration = "Debug"
)

<#
.SYNOPSIS
Runs the WPF shell, the C# user interface over the F# domain.
#>

$root = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $root "src\DemoSolution.Empty.App\DemoSolution.Empty.App.csproj"

# The shell takes no arguments: the window owns its own input.
dotnet run --project $projectPath --configuration $Configuration
