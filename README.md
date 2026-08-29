# DemoSolution.Empty

> Empty starter solution for **Mechanical / Engineering** applications in **F#**, pre-wired with
> structured logging, Railway-Oriented Programming (ROP) helpers, SI units of measure, and AI-friendly
> coding conventions.

---

## Solution Structure

```
DemoSolution.Empty/
├── src/
│   ├── DemoSolution.Core/          # Domain primitives
│   │   ├── UnitsOfMeasure.fs       # SI units, derived units, conversion helpers
│   │   ├── Result.fs               # ROP: Result type, bind/map/tee, CE, operators
│   │   └── Validation.fs           # Applicative validation (error accumulation)
│   │
│   └── DemoSolution.Logging/       # Logging infrastructure
│       └── LoggingFactory.fs       # Serilog → Microsoft.Extensions.Logging bridge
│
└── tests/
    └── DemoSolution.Tests/         # MSTest unit tests
        ├── UnitsOfMeasureTests.fs
        ├── ResultTests.fs
        └── ValidationTests.fs
```

---

## Key Features

### Railway-Oriented Programming (`DemoSolution.Core.Result`)

Compose fallible operations safely without exceptions:

```fsharp
open DemoSolution.Core.Result

let divide x y =
    if y = 0.0 then fail "division by zero"
    else succeed (x / y)

let compute x y =
    result {
        let! q = divide x y          // short-circuits on Error
        let! v = succeed (q * 2.0)
        return v
    }

compute 10.0 2.0  // Ok 10.0
compute 10.0 0.0  // Error "division by zero"
```

### Units of Measure (`DemoSolution.Core.UnitsOfMeasure`)

Type-safe mechanical quantities – the compiler rejects accidental unit mixing:

```fsharp
open DemoSolution.Core.UnitsOfMeasure

let force : float<N>  = 1000.0<N>
let area  : float<m^2> = 0.05<m^2>
let stress : float<Pa> = force / area   // 20 000 Pa – compiler-verified

let lengthMm = 250.0<mm>
let lengthM  = toM lengthMm             // 0.25 m
let angle    = toRad 90.0<deg>          // π/2 rad
```

### Applicative Validation (`DemoSolution.Core.Validation`)

Collect *all* errors in one pass instead of stopping at the first:

```fsharp
open DemoSolution.Core.Validation

let validateInput name diameter length =
    (validateNotEmpty "Name" name, validatePositive "Diameter" diameter)
    ||> andAlso
    |> Result.bind (fun _ -> validateRange "Length" 1.0 10000.0 length)
```

### Structured Logging (`DemoSolution.Logging.LoggingFactory`)

Serilog-backed `ILoggerFactory` that writes to the console **and** a daily rolling file:

```fsharp
open DemoSolution.Logging.LoggingFactory
open Serilog.Events

let factory = createLoggerFactory "MyApp" (Some LogEventLevel.Information)
let logger  = getLoggerNamed "Startup" factory

logger.LogInformation("Application started on {Date}", System.DateTime.UtcNow)
// → [10:30:00 INF] [MyApp] Application started on 2026-08-29T10:30:00Z
// + written to  logs/MyApp-20260829.log
```

---

## Building & Testing

```bash
# Build
dotnet build

# Test
dotnet test

# Run a specific test class
dotnet test --filter "FullyQualifiedName~ResultTests"
```

---

## AI-Assisted Development Notes

This solution is designed to be AI-tool-friendly:

- **Explicit module names** on every file → easy to reference by path or module.
- **ROP pattern** makes control flow visible and explicit (no hidden exceptions).
- **Units of measure** prevent entire classes of physical-quantity bugs that AI tools may otherwise overlook.
- **Applicative validation** produces rich error lists that are easy for an AI tool to inspect and act on.
- **Serilog structured logging** emits JSON-parseable key/value properties, which AI tools can consume programmatically.

---

## License

MIT

