# Theory Notes

This starter currently demonstrates a single pure thermal-duty calculation:

`Q = m * cp * dT`

where:

- `Q` is thermal duty in `J/s`
- `m` is mass flow in `kg/s`
- `cp` is specific heat in `J/(kg*K)`
- `dT` is temperature drop in `K`

The goal is not the formula itself, but the architectural pattern:

- validate input at the boundary
- convert raw values into typed domain quantities
- compose pure functions with explicit intermediate contracts
- keep file I/O and logging outside the calculation pipeline
