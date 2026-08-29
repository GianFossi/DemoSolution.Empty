# DemoSolution.Empty

Standalone F# demo solution for experiments, spikes and architecture-first work.

The solution is intentionally outside the WHB repository so it can evolve
freely without affecting the production build graph.

## Goals

- start from a clean and reusable scaffold
- keep the domain pipeline pure and stateless
- use explicit SI units through F# Units of Measure
- separate domain calculation code from I/O and orchestration
- use structured logging for activities, timings and object snapshots
- provide ready-to-use run, debug and test tasks

## Structure

```text
src/                         source projects
  DemoSolution.Empty/        F# domain, system of units and shells
  DemoSolution.Empty.App/    C# WPF user interface (MVVM)
tests/                       test projects
docs/                        general documentation and theory notes
inputs/                      sample and future input files
results/                     generated output files
logs/                        generated log files
artifacts/                   generated NuGet packages
macro/                       PowerShell helper scripts
.ai/                         AI instruction files (see .ai/README.md)
.vscode/                     run/debug/test workspace tasks
```

## Commands

Restore packages and local tools:

```powershell
.\macro\restore.ps1
```

Build:

```powershell
.\macro\build.ps1
```

Run the console app:

```powershell
.\macro\run.ps1
```

Run the WPF user interface:

```powershell
.\macro\run-app.ps1
```

Test:

```powershell
.\macro\test.ps1
```

Build with debug symbols, for both the DLL and the app host:

```powershell
.\macro\debug.ps1
```

Pack the NuGet package into `artifacts/nuget`:

```powershell
.\macro\publish-nuget.ps1
```

Pushing is opt-in and never happens by default:

```powershell
.\macro\publish-nuget.ps1 -Source <feed> -ApiKey <key>
```

Format the F# sources with Fantomas, or verify formatting only:

```powershell
.\macro\format.ps1
.\macro\format.ps1 -Check
```

Clean generated artifacts:

```powershell
.\macro\clean.ps1
```

## VS Code tasks

`Ctrl+Shift+P` &rarr; `Tasks: Run Task`:

- **Restore** &mdash; NuGet packages and local dotnet tools
- **Build** &mdash; solution build in Debug
- **Debug DLL and/or App** &mdash; Debug build with portable symbols, used as
  the pre-launch task of the debug configurations
- **Run** &mdash; default build task, runs the app in Release
- **Test** &mdash; default test task, full suite in Release
- **Format** / **Format Check** &mdash; Fantomas, style from `.editorconfig`
- **Publish NuGet** &mdash; packs into `artifacts/nuget`
- **Clean** &mdash; removes build outputs, artifacts, logs and results

`F5` in the Run and Debug view offers:

- **Debug DLL** &mdash; launches `dotnet DemoSolution.Empty.dll`
- **Debug App** &mdash; launches `DemoSolution.Empty.exe`
- **Debug Attach** &mdash; attaches to an already running process

## Default sample

The sample input file is [inputs/sample-input.json](inputs/sample-input.json).
It drives a minimal thermal-duty calculation:

`duty = massFlow * specificHeat * (inletTemperature - outletTemperature)`

All quantities are expressed in SI units and typed in the domain layer through
F# Units of Measure.

The shell layer uses `Serilog` to write structured execution logs to `logs/`.
Each run records:

- what the software is doing at that moment
- start/end and elapsed time of each shell stage
- snapshots of DTOs, typed domain objects and final report payloads

## Conventions

The repository follows the AI Engineering Project Standard v2.3. The rules, the
project profile, the declared exceptions and the project memory live in
[.ai/](.ai/) — start from [.ai/AGENTS.md](.ai/AGENTS.md).

Package versions are centralised in
[Directory.Packages.props](Directory.Packages.props); the SDK is pinned in
[global.json](global.json). Notable changes are recorded in
[CHANGELOG.md](CHANGELOG.md).
