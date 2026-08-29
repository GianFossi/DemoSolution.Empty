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

### Changed

- The `.ai/` instruction set now describes DemoSolution.Empty. It previously
  held a verbatim copy of the WHB instruction files.
- `macro/clean.ps1` also removes `artifacts/`.

### Fixed

- `FSharp.Core` is declared explicitly in both projects. Central package
  management suppresses the F# SDK implicit reference, which left the assembly
  out of the build output and broke test discovery.

## [0.1.0]

### Added

- Initial scaffold: pure domain pipeline with SI Units of Measure, JSON
  boundary DTOs, Serilog file logging, CLI entry point and xUnit tests.
