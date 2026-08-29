# Logs

This folder stores execution logs produced by the shell layer and helper
scripts.

Recommended use:

- one text log per run or per scenario
- timestamps at the shell boundary
- no domain calculations inside logging helpers
- structured events via `Serilog`, including object snapshots and stage timings
