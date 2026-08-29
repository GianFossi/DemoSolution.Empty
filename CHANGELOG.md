# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html) (`REL-4`).

## [Unreleased]

### Added

- Central package management: `Directory.Packages.props` is the single source
  of package versions (`REL-3`).
- SDK pin in `global.json` (.NET 10, `latestFeature` roll-forward).
- `.editorconfig` with the shared editor settings and the Fantomas style keys.
- Fantomas as a pinned local tool in `.config/dotnet-tools.json`.
- VS Code tasks `Restore`, `Debug DLL and/or App`, `Format`, `Format Check`,
  `Publish NuGet` and `Clean`, completing the `DOC-6` task set, each backed by
  a macro in `macro/`.
- Launch configurations `Debug DLL`, `Debug App` and `Debug Attach`.
- NuGet packaging metadata on `DemoSolution.Empty` and `macro/publish-nuget.ps1`,
  which packs into `artifacts/nuget` and never pushes unless `-Source` is given.
- `.ai/AI.md` project memory and the root pointers `AGENTS.md`, `CLAUDE.md` and
  `.github/copilot-instructions.md` (`DOC-3`).
- The SI_ASME_Unicode units set: 21 typed quantities in
  `Domain/UnitSets.fs`, the declared constants kept verbatim, an audit
  against the exact conversion factors, and `docs/UNIT_SETS.md`.
- This changelog.
- `Domain/SystemUnits.fs`: the solution's system of units, declaring the one
  unit each stored quantity is expressed in, plus its physics family and
  default decimals. It is the single source the user interface reads.
- `Infrastructure/UnitInterop.fs`: the only place that resolves those
  declarations against `NumericInput.Core`, with C# facing metadata,
  conversion in both directions and an audit of the SI_ASME_Unicode constants
  against the unit catalogue.
- `Infrastructure/DomainApi.fs`: the pipeline as a facade a C# caller can use,
  since F# units of measure are erased before C# sees them.
- `UnitSet.Invert`: the reverse of every conversion in `UnitSet.Convert`, so a
  value edited in the metric unit can be handed back to the domain.
- `degFdiff` and `degCdiff` measures for temperature *differences*, so the
  compiler refuses to convert an interval as if it were a reading.
- `src/DemoSolution.Empty.App`: a C# WPF shell over the same pipeline, MVVM
  with no framework, using `NumericInput.WPF` for unit aware numeric entry.
  Run it with `macro/run-app.ps1` or the "Run App" task.
- `docs/SYSTEM_UNITS.md` describing the declaration, the four traps in the unit
  catalogue and how units reach the user interface.

### Changed

- The `.ai/` instruction set now describes DemoSolution.Empty. It previously
  held a verbatim copy of the WHB instruction files.
- `macro/clean.ps1` also removes `artifacts/`.
- `UnitSet` looks a row up through an indexed map instead of scanning the
  table, and validates the table as it builds it: a missing or duplicated row
  now fails at that point rather than returning a wrong number later.
  `rowOf` and `constantOf` are total as a result.
- `UnitSet.Convert.fahrenheitIntervalToCelsius` takes `degFdiff` and returns
  `degCdiff` rather than reusing the measures of an absolute reading. This is
  a breaking signature change, and the point of it: the old signature accepted
  a reading and silently returned a value wrong by about 18 degrees.
- Every converter is now one typed line over a shared scaling function, so a
  row cannot introduce its own arithmetic.

### Fixed

- `FSharp.Core` is declared explicitly in both projects. Central package
  management suppresses the F# SDK implicit reference, which left the assembly
  out of the build output and broke test discovery.

## [0.1.0]

### Added

- Initial scaffold: pure domain pipeline with SI Units of Measure, JSON
  boundary DTOs, Serilog file logging, CLI entry point and xUnit tests.
