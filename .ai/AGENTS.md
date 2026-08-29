# AGENTS.md — entry point for AI assistants

Persistent entry point for AI coding assistants (Claude, Codex, ChatGPT,
GitHub Copilot, Cursor, and similar) working on **DemoSolution.Empty**.

Per `DOC-3` this file says only *what to read and in what order*, plus the
repository conventions that are not already rules of the standard. It never
restates a rule that lives in `AI_ENGINEERING_PROJECT_STANDARD.md`.

## Reading order for a new session

1. this file;
2. `AI_STARTER_INSTRUCTIONS.md` — the project profile: stack, modules,
   declared exceptions;
3. `AI.md` — append-only project memory: current state, decisions, pending
   work;
4. `AI_ENGINEERING_PROJECT_STANDARD.md` — for any rule referenced by id;
5. `docs/` — for the engineering topic being changed.

## What this repository is

A standalone F# scaffold for experiments, spikes and architecture-first work.
It is deliberately small: one pure domain pipeline, one infrastructure shell,
one test project. Its purpose is to start new work already compliant with the
standard, not to host a production calculation.

Scope, theory and implementation notes live in `docs/`.

## Build, test, run

Use the PowerShell macros in `macro/`, or the VS Code tasks that wrap them.
Do not add new build tooling.

```powershell
.\macro\restore.ps1                # packages + local dotnet tools
.\macro\build.ps1                  # solution build (Debug by default)
.\macro\debug.ps1                  # Debug build with portable symbols
.\macro\run.ps1                    # run the console app on the sample input
.\macro\run-app.ps1                # run the WPF user interface
.\macro\test.ps1                   # full test suite
.\macro\format.ps1                 # Fantomas format (-Check to verify only)
.\macro\publish-nuget.ps1          # pack into artifacts/nuget
.\macro\clean.ps1                  # remove generated outputs
```

Cross-platform equivalent:

```bash
dotnet restore DemoSolution.Empty.sln
dotnet build   DemoSolution.Empty.sln -c Release
dotnet test    DemoSolution.Empty.sln -c Release
dotnet run --project src/DemoSolution.Empty -- --input inputs/sample-input.json --output results/sample-output.json --log logs/run.log
```

Debugging is driven from `.vscode/launch.json`: `Debug DLL` runs the managed
assembly through `dotnet`, `Debug App` runs the app host, `Debug Attach`
attaches to a running process. All three use the `Debug DLL and/or App` task
as their pre-launch step.

## Repository layout (canonical)

```text
src/DemoSolution.Empty/
  Domain/Measures.fs         units of measure, SI and imperial
  Domain/UnitSets.fs         SI_ASME_Unicode units set, both conversion directions
  Domain/UnitCatalog.fs      process unit families the presentation library lacks
  Domain/SystemUnits.fs      the unit each stored quantity is expressed in
  Domain/Types.fs            domain records and typed errors
  Domain/Pipeline.fs         pure calculation pipeline
  Infrastructure/Contracts.fs  DTOs at the process boundary
  Infrastructure/UnitInterop.fs resolves SystemUnits against NumericInput.Core
  Infrastructure/DomainApi.fs  the pipeline as a C# callable facade
  Infrastructure/FileSystem.fs JSON read/write
  Infrastructure/Logging.fs    Serilog structured logging
  Program.fs                 CLI entry point and orchestration

src/DemoSolution.Empty.App/  C# WPF shell, MVVM over the same pipeline
  Mvvm/                      ObservableObject and RelayCommand, no framework
  ViewModels/MainViewModel.cs state, command and the unit metadata it binds
  MainWindow.xaml            every field bound in XAML, code-behind is empty

tests/DemoSolution.Empty.Tests/
  UnitSetTests.fs            the units set and its constants
  SystemUnitTests.fs         the system of units and the NumericInput bridge
  PipelineTests.fs           xUnit tests

macro/                       PowerShell macros, the only build entry points
docs/                        engineering documentation (see DOC-1 exception)
inputs/ results/ logs/       sample inputs, generated outputs, generated logs
artifacts/nuget/             generated packages, never committed
```

F# file compile order matters. When adding a `.fs` file, register it in the
correct position in the `.fsproj`: dependencies before dependents.

## Repository conventions

These are specific to this repository. Everything else follows the standard.

1. **Domain stays pure.** `Domain/` performs no I/O, no logging, no clock or
   environment access. All side effects live in `Infrastructure/` and
   `Program.fs` (`PRIN-2`).
2. **Package versions are central.** Add a `PackageVersion` to
   `Directory.Packages.props` and a version-less `PackageReference` in the
   project. `FSharp.Core` must stay declared explicitly in every F# project:
   central package management suppresses the implicit reference and the
   assembly is then never copied to the output.
3. **Macros are the build surface.** A new reproducible command becomes a
   script in `macro/` and a task in `.vscode/tasks.json`, not an inline
   command in the task definition.
4. **Generated folders.** `results/`, `logs/` and `artifacts/` are outputs.
   Never commit their content and never read from them as if they were inputs.
5. **Formatting.** Fantomas via `macro/format.ps1`; style keys live in
   `.editorconfig`. Do not reformat files a task did not otherwise change.
6. **Minimal and surgical changes.** Modify only what the task requires; do
   not rename identifiers, reorder members or reformat unrelated files.
7. **Sample input is a contract.** `inputs/sample-input.json` and the CLI
   flags `--input`, `--output`, `--log` are referenced by the tasks, the launch
   configurations and the macros. Renaming any of them is a breaking change and
   must be flagged explicitly.

8. **Units are declared once.** The unit a quantity is stored in belongs in
   `Domain/SystemUnits.fs` and nowhere else. Never write a unit symbol in a
   view, a view model or a DTO: read it from `UnitInterop`. `Domain/` must not
   reference `NumericInput.Core`; `Infrastructure/UnitInterop.fs` is the only
   place the two vocabularies meet, and a test enforces that every declared
   symbol resolves to the family it claims.
9. **A difference is not a reading.** Before giving a quantity a
   `Presentation` source, check it is a reading. A temperature *difference* is
   the same number in K and in degrees Celsius, so it belongs to the
   multiplicative `TemperatureInterval` family, not to the affine one a
   reading uses. Process quantities with no presentation family go in
   `Domain/UnitCatalog.fs`. See `docs/SYSTEM_UNITS.md`.

Material decisions and pending work go in `AI.md`, appended at the top with an
ISO date.
