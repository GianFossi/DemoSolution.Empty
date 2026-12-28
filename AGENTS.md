# AGENTS.md

Instructions for AI coding assistants working in this repository.
This is the default development standard for all F# and C# projects,
including auxiliary Python tools. Apply it to new code, maintenance, reviews
and validation. Keep this file short and stable. Language rules: conversation in Italian,
code, comments, XML docs, commit messages and documentation in English.

## 1. Repository map

<!-- Fill in: one line per project/folder with its responsibility. -->
- `src/<Project>.Core` (F#) - domain model, engineering rules, formulas, tables. No I/O.
- `src/<Project>.Infrastructure` - Excel, SQLite, file and report adapters.
- `src/<Project>.App` (C#) - UI, view-models, services. Presentation only.
- `tools/` (Python) - data import pipelines.
- `tests/` - mirrors `src/` one-to-one.
- `docs/adr/` - architecture decision records.
- `.ai/PROJECT_MEMORY.md` - context notes for future sessions.

## 2. Canonical commands

Run the applicable repository-specific commands before declaring any task
finished. Do not guess alternatives. Prefer local execution; see the CI policy
in Section 12. Python checks apply only where Python tooling exists.

```
dotnet build -warnaserror
dotnet test
dotnet fantomas --check src tests
ruff check . && ruff format --check . && mypy --strict tools
pytest
```

<!-- Adjust to the real commands of this repository. -->

## 3. Definition of Done

A change is done only when all of the following hold:

1. Build passes with zero warnings.
2. All tests pass; new or changed behavior has tests.
3. Public symbols have English XML docs (F#/C#) or docstrings (Python).
4. Formatting and lint checks pass.
5. `.ai/PROJECT_MEMORY.md` is updated if the change adds context a future
   session would need (decisions, pitfalls, assumptions).
6. Engineering formula traceability and applicability checks are verified where relevant.
7. The final report states: what changed, what was tested, what was NOT verified.
   If checks cannot run, report the limitation; do not claim completion.

## 4. Working principles

- Make the smallest change that solves the request. Propose unrelated
  refactors separately; do not mix them in.
- Never invent standards, formulas, coefficients or table values. If a
  value is not in the repository or in a provided specification, stop and
  ask, or state the assumption explicitly.
- When a request is ambiguous, list the assumptions and ask before
  choosing silently.
- Do not touch generated files, imported normative tables or DB migrations
  unless the task is explicitly about them.
- Do not add dependencies without a written justification. Pin versions.
- Prefer deleting code over adding code. No dead code, no commented-out blocks.

## 5. Engineering-domain rules

- **Traceability**: every formula cites standard, edition and paragraph in
  its XML doc (e.g. `ASME VIII-1, UG-27(c)(1), 2023 ed.`). Results carry the
  edition used.
- **Units**: no bare floats for physical quantities. Internal system is
  declared in one place (default: mm, N, MPa, degC). Convert only at the
  boundaries. In F# use units of measure.
- **No magic numbers**: constants and coefficients live in named modules or
  data tables with a source reference.
- **Applicability limits**: every formula checks its validity range. Outside
  the range the function returns an explicit error, never a plausible number.
- **Single source of truth**: formulas and tables exist once, in the core.
  UI, reports and scripts never recompute them.
- **Explainable results**: calculations return intermediate steps and the
  inputs used, so a reviewer can verify them by hand.
- **Determinism**: same input gives same output. No `DateTime.Now`, random
  values or global state in the core; pass them as parameters.
- **Reproducibility**: versioned normative data; a result can be reproduced
  after the tables are updated.

## 6. F# golden rules

- Immutability by default. Records with copy-and-update. `mutable` only in a
  tightly scoped local loop.
- Pure core: no I/O, no hidden side effects. Effects live at the boundary.
- Strong types: discriminated unions and single-case wrappers with smart
  constructors instead of primitives and boolean flags. Make illegal states
  unrepresentable.
- Error handling uses the project ROP library (`Ganfoss.ROP`) as the mandatory
  standard. Prefer `Result<'T, DomainError>` with a typed error union;
  convert to text only at the boundary. Avoid exceptions for control flow.
- Total functions: no `List.head`, `Option.get`, `.Value`, `Map.find`,
  `failwith`, `Seq.item` in the core. Use safe alternatives.
- Pattern matches on domain unions are exhaustive and do not use the `_`
  wildcard, so new cases produce compiler warnings.
- Small, composable functions; dependencies passed as parameters. Parameter
  order is pipeline-friendly (data last).
- Prefer functional composition and pipelines over imperative orchestration.
- Public modules with a stable API get a `.fsi` signature file.
- Project settings: `TreatWarningsAsErrors=true`, `WarnOn=3390`.
- Naming: modules `PascalCase`, functions and values `camelCase`.
- Add English XML docs to every public symbol.

## 7. C# golden rules

- `Nullable` enabled, `TreatWarningsAsErrors=true`, analyzers on. No
  `null`-based control flow.
- Thin UI: no engineering rules in views, code-behind or view-models. Call
  the F# core.
- Domain data as immutable `record`s. Small classes, constructor injection.
- Clear separation: views, view-models, services, infrastructure adapters.
- Async is explicit: `CancellationToken` as last parameter; no `async void`
  (except event handlers); never block with `.Result` or `.Wait()`.
- Expected failures come back as results from the core; exceptions are for
  programming and infrastructure errors only.
- At the F#/C# boundary, expose C#-friendly types through an adapter; do not
  leak F# `option`, unions or curried functions into C# code.

## 8. Python golden rules

- Type hints on all public code, checked with `mypy --strict`.
- `ruff` for lint and format. `pytest` for tests.
- Data as `@dataclass(frozen=True)` or validated models; no loose dicts
  crossing module boundaries.
- Pipelines are idempotent: rerunning on the same input yields the same
  output. Writes are atomic (transaction, or temp file then rename).
- Validate imported data (schema, ranges, units, monotonicity) before it
  reaches the database.

## 9. Testing rules

- Add or update tests for any change in rules, formulas, tables or scenario data.
- **Golden tests**: reference cases from the standard's examples or from
  certified software, with the tolerance declared in the test.
- **Property-based tests** (FsCheck / Hypothesis) for invariants: monotonic
  behavior, bounds, symmetry, no NaN or infinity.
- **Boundary tests**: values at the edges of each validity range, and
  explicit errors just outside it.
- **Data tests**: every material or table entry is checked for completeness,
  units and expected trends.
- Before changing legacy code, write characterization tests first.
- A failing test is never deleted or loosened to make the build pass; explain
  and ask instead.

- **Independent validation**: where practical, compare engineering algorithms
  against analytical solutions, independent implementations or suitable external
  tools (e.g. OpenCascade or BRL-CAD for geometry). Record shared-engine
  limitations; do not treat two wrappers of the same engine as independent.
- Assess numerical robustness, accuracy, runtime and memory use with
  representative and difficult cases. Optimize only against measured baselines.

## 10. Architecture and documentation

- Compile-time dependencies point inward: Infrastructure/UI depend on
  Application/Core; Application depends on Domain. The domain references
  no outer layer. Keep the core independent of console, WPF and other UI.
- Use small, cohesive modules and classes. Prefer source files of at most
  approximately 300 lines; justify exceptions instead of splitting arbitrarily.
- Each `.fs` and `.cs` source file has an English header with author, creation
  date, purpose and concise revision history. Preserve existing authorship;
  do not invent missing metadata. Add internal comments for non-obvious logic.
- Record non-trivial decisions as short ADRs in `docs/adr/`
  (context, decision, consequences).
- Append important context to `.ai/PROJECT_MEMORY.md`: decisions,
  assumptions, known limitations, pitfalls.
- Keep logging and error messages actionable: say which input, which limit,
  which value.

## 11. Report format at the end of a task

1. Summary of changes (files and intent).
2. Commands run and their outcome.
3. Assumptions made.
4. Not verified / open points.

## 12. Git and CI policy

- Prefer local build, tests and static checks. Avoid unnecessary paid remote
  CI executions; batch routine changes and target one full remote compilation
  per approximately five CI runs or more, subject to project risk and release gates.
- Run full required validation before merging or releasing when applicable;
  never bypass mandatory checks or branch protection to save CI costs.
- Do not trigger remote CI merely to report progress. Report which checks
  ran locally or remotely and which remain pending.
- Keep commits focused and messages in English.

## 13. Repository-specific instructions

Read the following existing project instruction files before editing. Their concrete paths, commands, domain units and documented project exceptions take precedence over generic examples. Do not silently resolve substantive conflicts. The former pointer-only root policy is replaced by this common baseline plus the existing project-specific references.

# AGENTS.md

Repository-specific AI instructions live in [`.ai/`](.ai/).

Read [`.ai/AGENTS.md`](.ai/AGENTS.md) first. It gives the reading order for the
rest: the project profile, the project memory and the engineering standard.


