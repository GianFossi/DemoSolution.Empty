# AI.md — project memory

Append-only memory for **DemoSolution.Empty** (`DOC-3`). Records current
state, non-obvious decisions and pending work, so a new session does not have
to re-derive them.

Rules for this file: newest entry first, ISO date, short (what / why / where).
No rule text, no stack tables, nothing that already lives in the standard or in
the profile.

## Current state

- The solution builds and tests clean on .NET 10 in Release: 28/28 unit tests
  pass, and `macro/run.ps1` reproduces the sample thermal duty of 100000.000 W.
- Three projects: the F# domain, its xUnit tests, and `DemoSolution.Empty.App`,
  a C# WPF shell over the same pipeline.
- Domain is pure and stateless; all I/O, JSON and Serilog logging sit in
  `Infrastructure/` and `Program.fs`. `Domain/` does not reference
  `NumericInput.Core`: `Infrastructure/UnitInterop.fs` is the only bridge.
- Build surface is the `macro/` scripts, wrapped by the VS Code tasks.
- `macro/format.ps1 -Check` passes across the repository.
- The repository has a remote, `github.com/GianFossi/DemoSolution.Empty`.

## Pending work

- No CI workflow: `.github/` currently holds only the Copilot pointer. Add
  restore + build + test now that the repository has a remote (`REL-2`).
- The WPF shell has no automated test. The view model is plain C# and the F#
  facade it calls is covered, but nothing exercises the XAML bindings; a
  `net10.0-windows` test project would be needed for that.
- `Ganfoss.ROP` is referenced by the domain project and still unused.
- No `CONTRIBUTING.md`, no ADR folder. Create `docs/decisions/` at the first
  structural decision (`ARCH-5`).

## Log

- **2026-08-29** — **Correction to the entry below.** A temperature
  *difference* was declared not convertible, on the reasoning that kelvin and
  Celsius differ by 273.15. That is true of a **reading** and false of a
  difference: the two scales share a degree, so 40 K is 40 °C, and only the
  origin differs. The fix is not to re-enable the presentation `Temperature`
  family — that one is affine and would subtract the offset — but to give a
  difference its own multiplicative family, where `K` and `deltaC` both carry a
  factor of one and `deltaF` carries 5/9. The lesson generalises: "same
  dimension" does not mean "same conversion rule", and the question to ask of a
  quantity is whether it is a point on a scale or an interval between two.
- **2026-08-29** — Added `Domain/UnitCatalog.fs`, the solution's own catalogue
  of process units: 15 families, 83 units, covering the twelve quantities the
  user asked for. It exists because `NumericInput.Core.UnitRegistry` is a
  **closed static table with no registration API**, and of those twelve it
  carries only frequency, thermal conductivity and power. Factors are derived
  from defined constants at the top of the file, never transcribed, and use the
  **International Table** BTU and kcal (1055.05585262 J, 4186.8 J) rather than
  the thermochemical ones the presentation catalogue uses for food energy —
  that is what yields the familiar 1.163 and 5.678263. Specific heat and
  specific entropy share a dimension but stay separate families so a control
  cannot read one as the other; a symbol belongs to a family, not to the
  catalogue. `SystemUnits` rows now carry a `UnitSource`, either
  `Presentation` or `Catalog`, and `UnitInterop` hides which behind one API.
- **2026-08-29** — A whole-catalogue round-trip test caught a live bug worth
  remembering: **`UnitDefinition.Symbol` is a label, not a key.** The
  presentation alias map is case-insensitive *and* first-wins, so `MPa`
  (stress) is shadowed by `MPa` (pressure), `kn` (knot) by `kN` (kilonewton),
  and `Gal` (galileo) by `gal` (US gallon) — converting through a unit's own
  symbol silently used a different unit. `UnitInterop.tryResolvableKey` now
  searches a unit's aliases for one that looks that same unit back up, and a
  unit no alias can name is not offered at all. Ordering the list also has to
  compare unit **objects**, not spellings, since "mm2" as declared and "mm²" as
  the resolving key are one unit under two names.
- **2026-08-29** — Added `Domain/SystemUnits.fs`, the solution's system of
  units: one row per stored quantity naming its unit, physics family and
  default decimals. It is the single source the C# user interface reads, so no
  unit symbol appears in a view or a view model. The domain names units as
  **strings** and does not reference `NumericInput.Core`, keeping `PRIN-2`
  intact; `Infrastructure/UnitInterop.fs` is the only place the two
  vocabularies meet, and a test fails the build if a declared symbol does not
  resolve to the family it claims. Three catalogue traps drove the design and
  are documented in `docs/SYSTEM_UNITS.md`: `UnitRegistry` keeps the first
  alias it sees, so `MPa` and `psi` always resolve to `Pressure` and the
  `_s` keys are needed for `Stress`; `kg/cm^3` and `kg/cm^2` are not registered
  at all, so the density rows store `kg/m^3` and `kg/m^2` with the decade shift
  held in `UserScale`; and there is no mass-flow or specific-heat family, so
  those fields are declared not convertible rather than forced into a
  neighbouring one. A fourth case is ours, not the catalogue's: a temperature
  **difference** is stored in kelvin and would happily convert to Celsius,
  losing 273.15, so it is marked not convertible and a test pins that.
- **2026-08-29** — Reworked the conversion core of `Domain/UnitSets.fs`. Rows
  are looked up through a validated indexed map instead of a list scan, which
  also makes `rowOf` and `constantOf` total; every converter is now one typed
  line over a shared scaling function; and `UnitSet.Invert` adds the reverse of
  each conversion, which a user interface needs to hand an edited metric value
  back to the domain. `fahrenheitIntervalToCelsius` changed signature to the
  new `degFdiff`/`degCdiff` measures — a deliberate break, since the old one
  accepted an absolute reading and returned a value wrong by about 18 degrees.
  `Infrastructure.UnitInterop` audits the set's constants a second time through
  the unit catalogue, an independent route to the same factors, so a wrong
  interop symbol surfaces as a failing test rather than a wrong number.
- **2026-08-29** — Added `src/DemoSolution.Empty.App`, a C# WPF shell over the
  same pipeline, and `Infrastructure/DomainApi.fs` for it to call. The facade
  exists because F# units of measure are **erased**: `float<kg/s>` reaches C#
  as a bare `double`, so the boundary is where numbers get their units back and
  every result field names its unit. MVVM with no framework, code-behind only
  sets the `DataContext`, and each field binds its label, unit, family and
  decimals from `UnitInterop`. Note for anyone extending the window: a
  `DataGrid` column binds two way by default and throws on the immutable F#
  metadata records, so those columns need an explicit `Mode=OneWay`.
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
