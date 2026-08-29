# Project Profile — DemoSolution.Empty

Companion to `AI_ENGINEERING_PROJECT_STANDARD.md` (same folder). The standard
holds the rules; this file holds only what is specific to *this* project.

**Maintenance rule:** if a line here merely repeats a rule of the standard,
delete it. If this project cannot satisfy a rule, do not edit the standard —
add a row to "Declared exceptions" below.

**Applied standard:** AI Engineering Project Standard **v2.3**.

---

## 1. Identity

| | |
|---|---|
| Product | DemoSolution.Empty |
| Purpose | standalone F# scaffold for experiments, spikes and architecture-first work |
| Repository | local, not yet published to a remote |
| Solution | `DemoSolution.Empty.sln` |
| Entry point | `dotnet run --project src/DemoSolution.Empty -- --input <file> --output <file> --log <file>` |

## 2. Stack decisions (fills `ARCH-1`)

| Concern | Decision |
|---|---|
| Calculation core | F# |
| Target framework | **.NET 10**, single target, SDK pinned in `global.json` |
| Application shell | CLI (`Program.fs`) — JSON input, JSON report, file log |
| Serialization | `System.Text.Json` |
| Logging | `Serilog` with the file sink, at the infrastructure boundary only |
| Tests | xUnit |
| Package versions | central, `Directory.Packages.props` (`REL-3`) |
| Formatting | Fantomas, pinned in `.config/dotnet-tools.json`, style in `.editorconfig` |

### Declared packages

| Package | Version | Where | Role |
|---|---|---|---|
| `FSharp.Core` | 10.1.301 | both projects | F# core library; must be declared explicitly, see `AGENTS.md` convention 2 |
| `Serilog` | 4.3.0 | `DemoSolution.Empty` | structured logging at the shell boundary |
| `Serilog.Sinks.File` | 7.0.0 | `DemoSolution.Empty` | file sink for `logs/` |
| `xunit` | 2.9.3 | tests | test framework |
| `xunit.runner.visualstudio` | 3.1.4 | tests | test adapter |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | tests | test host |
| `coverlet.collector` | 6.0.4 | tests | coverage collection |
| `fantomas` (tool) | 7.0.6 | repository | F# formatter |

## 3. Modules (fills `ARCH-4`)

`DemoSolution.Empty` is a single assembly whose folders carry the standard's
module boundaries:

| Standard module | Here |
|---|---|
| Domain / Calculations | `Domain/Pipeline.fs`, `Domain/Types.fs` |
| Units | `Domain/Measures.fs`, `Domain/UnitSets.fs` |
| Application / Orchestration | `Program.fs` |
| Persistence / Infrastructure | `Infrastructure/Contracts.fs`, `Infrastructure/FileSystem.fs` |
| Reporting | the JSON report written by `Infrastructure/FileSystem.fs` |
| Logging | `Infrastructure/Logging.fs` |

Not created, and not needed at this scale: `Validation` as a separate module,
`Optimization`, `Sizing`, `Desktop`, `Configuration`, `registry/`.

## 4. Engineering scope

A single pure thermal-duty calculation, `Q = m · cp · ΔT`, used as a worked
example of the architecture rather than as an engineering deliverable. Theory
and implementation notes are in `docs/THEORY.md` and
`docs/IMPLEMENTATION_NOTES.md`.

The pipeline itself is the point: validate at the boundary, convert raw values
into typed quantities, compose pure functions through explicit intermediate
contracts, keep I/O and logging outside the calculation.

## 5. Architecture baseline

No formal freeze declared. Until one is recorded, `ARCH-5` applies only to its
ADR requirement for structural changes; the structural conventions in force are
those in `AGENTS.md` under "Repository layout (canonical)" and "Repository
conventions".

## 6. Declared exceptions to the standard

Format: rule id, what is done instead, why, and when it will be resolved.

| Rule | Exception | Reason | Review |
|---|---|---|---|
| `ARCH-4` | one assembly instead of separate module projects | scaffold-sized codebase; boundaries kept as folders (section 3) | when a second consumer or a UI is added |
| `DOC-1` | documentation tree is `docs/`, not `doc/` | pre-existing convention of this repository | not planned |
| `DOC-2` | no `registry/`; no generated documentation | no normative rules, features or interpretations are implemented | when a normative rule is implemented |
| `PERS-2` | the input JSON carries no schema version | the sample input is a hand-written demo case, not a persisted project format | before a saved project format exists |
| `PERS-3` | outputs are written directly, not through the atomic temp-file sequence | results are regenerable demo artifacts, not official records | if the solution ever produces official results |
| `RULE-2`/`RULE-3`/`RULE-4` | no `EngineeringRule` metadata, `CheckResult` or interpretation registry | the demo calculation implements no normative rule | when a normative check is implemented |
| `VER-1` | only the unit layer of the test campaign exists | there is no normative clause, published reference or accepted result to protect yet | when the scaffold hosts a real calculation |
| `REL-1` | git repository initialised but no remote and no protected `main` | local scaffold, not yet published | when the repository is pushed to a remote |
| `REL-2`/`REL-5`/`REL-6`/`REL-7` | no CI, no build profiles, no SBOM, no release bundle | nothing is released from this repository yet | before the first published release |
| `EXEC-6` | no `MessageCode` catalog; messages are inline English strings | single-language demo CLI with a handful of validation messages | if the scaffold gains a UI or a second language |
| `DOC-6` | no validation-test, benchmark or release-verification task | those test layers and the release pipeline do not exist yet (`VER-1`, `REL-2` above) | together with the rules they depend on |

## 7. File map (fills `DOC-3`)

All AI instruction files live in `.ai/`. Everything outside it is either a
tool-discovery pointer or engineering documentation.

| File | Role here |
|---|---|
| `.ai/AGENTS.md` | entry point: reading order, layout, build surface, repository conventions |
| `.ai/AI_STARTER_INSTRUCTIONS.md` | this file: project-specific choices and exceptions |
| `.ai/AI.md` | append-only project memory: state, decisions, pending work |
| `.ai/AI_ENGINEERING_PROJECT_STANDARD.md` | the rules |
| `.ai/README.md` | index of the folder |
| `AGENTS.md`, `CLAUDE.md`, `.github/copilot-instructions.md` | root pointers to `.ai/AGENTS.md`, no independent rule text |
| `README.md` | capabilities, commands, tasks, sample case |
| `CHANGELOG.md` | released and unreleased changes, Keep a Changelog format |
| `docs/` | engineering scope, theory, implementation notes |

## 8. Reading order for a new session

See `AGENTS.md`.

## Changelog

- **2026-08-28** — Profile rewritten for DemoSolution.Empty. The `.ai/` folder
  previously held a verbatim copy of the WHB instruction set, whose identity,
  layout, build commands and Modification Memory Log did not describe this
  repository at all. Same session: central package management, `global.json`,
  `.editorconfig`, `CHANGELOG.md`, Fantomas and the missing `DOC-6` editor
  tasks were added, and the `AI.md` role was split out of `AGENTS.md` so no
  `DOC-3` exception is needed here.
