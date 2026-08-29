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
- `docs/SYSTEM_UNITS.md` describing the declaration, the traps in the unit
  catalogue and how units reach the user interface.
- `Domain/UnitCatalog.fs`: this solution's own catalogue of process units, for
  the quantities `NumericInput.Core` does not carry. Fifteen families and 83
  units, covering temperature interval, specific heat, specific enthalpy,
  specific entropy, dynamic and kinematic viscosity, thermal diffusivity,
  frequency, rho-v-squared, mass and volumetric flow, thermal conductivity,
  film coefficient, fouling resistance and heat transfer rate. Every factor is
  derived from the defined constants at the top of the file rather than
  transcribed, and a test pins each family against a published conversion.
- `UnitSource` on each row of `SystemUnits`, saying whether a quantity draws
  its alternatives from the presentation catalogue or from `UnitCatalog`.
  `UnitInterop.UnitsFor` and the conversions hide the difference.
- A unit converter in the WPF shell, reaching every quantity and every unit,
  including the process families the input control knows nothing about.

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
- **A temperature difference now converts.** It was declared not convertible on
  the grounds that kelvin and Celsius differ by 273.15, which is true of a
  *reading* and not of a difference: 40 K is 40 °C. It now has its own
  multiplicative family, where `K` and `deltaC` share a factor of one and
  `deltaF` carries 5/9, so it converts correctly instead of not at all.
- `UnitInterop` no longer offers a unit by its own symbol without checking that
  the symbol resolves back to it. The catalogue's alias map is case-insensitive
  and first-wins, so `MPa` (stress) is shadowed by `MPa` (pressure), `kn`
  (knot) by `kN` (kilonewton) and `Gal` (galileo) by `gal` (US gallon).
  Converting through such a symbol silently used the wrong unit; a unit that no
  alias can name is now left out of the list entirely.

## [0.1.0]

### Added

- Initial scaffold: pure domain pipeline with SI Units of Measure, JSON
  boundary DTOs, Serilog file logging, CLI entry point and xUnit tests.
