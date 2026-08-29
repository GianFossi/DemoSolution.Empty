# Implementation Notes

The demo solution follows a small top-down pipeline:

1. Read raw JSON input from `inputs/`
2. Convert DTO values into domain records with SI Units of Measure
3. Validate domain input without side effects
4. Run pure pipeline steps
5. Persist JSON output into `results/`
6. Append operational traces into `logs/`

When a new task starts, freeze the pipeline contracts first and only then
implement the atomic functions inside each stage.

Structured logging is implemented with `Serilog` in the infrastructure layer.
The logger records activities, stage timings and destructured object snapshots,
while the pure domain pipeline remains completely unaware of logging concerns.
