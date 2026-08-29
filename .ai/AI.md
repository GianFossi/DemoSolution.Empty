# AI.md — project memory

Append-only memory for **DemoSolution.Empty** (`DOC-3`). Records current
state, non-obvious decisions and pending work, so a new session does not have
to re-derive them.

Rules for this file: newest entry first, ISO date, short (what / why / where).
No rule text, no stack tables, nothing that already lives in the standard or in
the profile.

## Current state

- The scaffold builds, runs and tests clean on .NET 10: 2/2 unit tests pass and
  `macro/run.ps1` reproduces the sample thermal duty of 100000.000 W.
- Domain is pure and stateless; all I/O, JSON and Serilog logging sit in
  `Infrastructure/` and `Program.fs`.
- Build surface is the `macro/` scripts, wrapped by the VS Code tasks.
- The repository is under git locally, with no remote.

## Pending work

- Five F# files are not Fantomas-formatted (`macro/format.ps1 -Check` lists
  them). Formatting them is a whole-file rewrite, so it was deliberately left
  as a separate, explicit change.
- No CI workflow: `.github/` currently holds only the Copilot pointer. Add
  restore + build + test when the repository gets a remote (`REL-2`).
- No `CONTRIBUTING.md`, no ADR folder. Create `docs/decisions/` at the first
  structural decision (`ARCH-5`).

## Log

- **2026-08-28** — Added the SI_ASME_Unicode units set as `Domain/UnitSets.fs`,
  transcribed from the "Edit/Add a Units Set" dialog of a vessel-design tool.
  Deliberate decision: the table stores **the set's own constants verbatim**,
  not exact conversion factors, so a calculation reproduces the source
  (`REL-6`). `exactConstant` and `relativeDeviation` exist to audit the gap and
  are never used to convert. Three traps are encoded in the API rather than
  left to the caller: the temperature row is a *scale factor* (an absolute
  reading also needs the 32 degree offset, so there are two functions);
  "pounds" is force in some rows and mass in others (`lbf` vs `lbm`);
  "lbs./sq.ft" is a mass per area for Tray Weight and a pressure for Wind Load.
  Pressure is declared psig, so its result is gauge MPa.
- **2026-08-28** — Adopted central package management. `Directory.Packages.props`
  holds every version; projects carry version-less `PackageReference`. Non-obvious
  consequence found the hard way: enabling `ManagePackageVersionsCentrally`
  **suppresses the F# SDK implicit `FSharp.Core` reference**, so the assembly
  stopped being copied to the output and the test host failed with
  `FileNotFoundException: FSharp.Core`. Both projects now declare
  `<PackageReference Include="FSharp.Core" />` explicitly. Do not remove those
  lines. `CentralPackageTransitivePinningEnabled` was tried and dropped: it did
  not help and adds resolution surface for three packages.
- **2026-08-28** — Rewrote the `.ai/` instruction set for this repository. It
  previously contained a verbatim copy of the WHB instruction files, describing
  `WhbDesign.sln`, `src/Whb.Core`, a root `build.ps1` and a 40-entry log about
  Claus and sulphur modelling — none of which exists here. Split the `AI.md`
  role out of `AGENTS.md`, so this project needs no `DOC-3` exception.
- **2026-08-28** — Completed the `DOC-6` task set: added `Restore`, `Format`,
  `Format Check` and `Clean` alongside the existing build/debug/run/test/pack
  tasks. Formatting is Fantomas pinned in `.config/dotnet-tools.json`; style
  keys live in `.editorconfig` next to the general editor settings.
- **2026-08-28** — Added the `Publish NuGet` task and `macro/publish-nuget.ps1`.
  Deliberate design: the macro only packs into `artifacts/nuget` and prints the
  push command. `dotnet nuget push` runs only when the caller passes `-Source`
  explicitly, so no VS Code task can publish to a feed by accident.
- **2026-08-28** — Split debugging into `Debug DLL` (runs the managed assembly
  through `dotnet`) and `Debug App` (runs the app host), plus `Debug Attach`.
  All three share the `Debug DLL and/or App` pre-launch task, which builds with
  `DebugType=portable` because the coreclr debugger needs portable PDBs for
  both launch modes.
