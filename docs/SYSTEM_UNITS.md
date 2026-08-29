# The system of units, and the C# user interface

## What declares a unit

`Domain/SystemUnits.fs` is the single place that says which unit this solution
stores each quantity in. Everything else reads it:

```text
Domain/SystemUnits.fs          declares  SystemQuantity -> unit symbol + family
        |
Infrastructure/UnitInterop.fs  resolves  the symbol against NumericInput.Core
        |
ViewModels/MainViewModel.cs    binds     the resolved metadata to each field
        |
MainWindow.xaml                shows     label, unit, decimals, unit picker
```

No unit symbol is written in the XAML or in the view model. A field's label,
unit, physics family and decimal places all arrive as one `UnitFieldMetadata`
record, so the unit on screen is the unit the domain stores, by construction.

## Why the domain names units as strings

`SystemUnits` records `Family` and `Symbol` as plain strings and depends on
nothing. The domain must not reference the presentation library (`PRIN-2`), so
`Infrastructure/UnitInterop.fs` is the only place that turns those names into
`NumericInput.Core` entries.

That split is safe only because a test enforces it: every row marked
convertible must resolve in the catalogue *and* land in the family it declares.
A typo in a symbol fails the test run, not the user interface.

## The declaration

| Quantity | Unit | Family | Convertible |
|---|---|---|---|
| Mass flow | `kg/s` | — | no |
| Specific heat | `J/(kg*K)` | — | no |
| Temperature | `K` | Temperature | yes |
| Temperature difference | `K` | — | **no, deliberately** |
| Thermal duty | `W` | Power | yes |
| Length | `mm` | Length | yes |
| Force | `N` | Force | yes |
| Mass | `kg` | Mass | yes |
| Area | `mm2` | Area | yes |
| Moment | `N*mm` | Moment | yes |
| Stress | `MPa_s` | Stress | yes |
| Pressure | `MPa` | Pressure | yes |
| Elastic modulus | `MPa_s` | Stress | yes |
| Density | `kg/m3` | VolumeDensity | yes |
| Areal density | `kg/m2` | SurfaceDensity | yes |
| Wind speed | `km/h` | Velocity | yes |
| Second moment of area | `mm4` | SecondMomentOfArea | yes |
| Acceleration factor | `g0` | Acceleration | yes |
| Wind load | `kPa` | Pressure | yes |
| Volume | `L` | Volume | yes |

Symbols are catalogue *keys*, kept ASCII so a lookup never depends on file
encoding. The catalogue returns the typeset symbol for display, so `mm2`
reaches the screen as `mm²` and `g0` as `g₀`.

## Four things the catalogue does not do for you

**A symbol can resolve into the wrong family.** `UnitRegistry` keeps the first
alias it sees, and `Pressure` is declared before `Stress`. So
`UnitRegistry.Get("MPa").Family` is `Pressure`, always — asking for `MPa` and
pairing it with a stress target makes `UnitConverter.Convert` throw. The
`_s`-suffixed keys (`MPa_s`, `psi_s`) are what select the stress family. The
same applies to `m³`, which resolves to `Volume` and never `SectionModulus`.

**Some units simply are not there.** `kg/cm³` and `kg/cm²` are registered
nowhere, under any spelling, so the density and tray-weight rows of the
SI_ASME set have no counterpart. The solution stores `kg/m³` and `kg/m²`
instead, and `UnitInterop.setBindings` carries the remaining decade shift in
`UserScale`.

**A family may not exist at all.** There is no mass-flow and no specific-heat
family. Those fields are declared not convertible: they display as a plain
number with a fixed label, which is honest, rather than being forced into a
neighbouring family.

**A convertible unit is not always safe to convert.** A temperature
*difference* is stored in kelvin, and kelvin is a `Temperature` unit, so
nothing in the catalogue stops a control from offering to show it in Celsius —
which would subtract 273.15 from a difference. The declaration marks
`TemperatureDifference` as not convertible for exactly this reason, and a test
pins the decision. This is the same trap the units set carries, described in
[UNIT_SETS.md](UNIT_SETS.md); here it is closed at the boundary rather than in
the arithmetic.

## Units of measure stop at the boundary

F# units of measure are erased at compile time. A `float<kg/s>` reaches C# as a
bare `double`: the view model gets no unit safety from the domain's types.

That is why `Infrastructure/DomainApi.fs` exists. It takes plain numbers in the
declared system units, attaches the measures once, runs the pure pipeline and
flattens the outcome:

```csharp
ThermalDutyResult result =
    DomainApi.Run(Name, MassFlow, SpecificHeat, InletTemperature, OutletTemperature);
```

Every field name in `ThermalDutyResult` names its unit (`DutyWatt`,
`DeltaTemperatureKelvin`), because the type no longer can.

## The shell

`src/DemoSolution.Empty.App` is a WPF window over the same pipeline the console
app runs. It is MVVM with no framework: `ObservableObject` and `RelayCommand`
are the whole infrastructure, the code-behind only sets the `DataContext`, and
every field is bound in XAML.

```powershell
.\macro\run-app.ps1
```

What the control adds over a text box, all of it from `NumericInput.WPF`:

- click the unit symbol to switch a field to any other unit of its family, the
  value converting as you go;
- type the unit with the number (`80 degC`, `176 degF`) and it converts on
  entry, or refuses if the family does not match;
- start with `=` for an expression, such as `=2.5*1.2`;
- the duty can be read in W, kW, hp or BTU/h without recomputing anything.

The right-hand panel lists the declaration itself, so the table above and the
running window cannot drift apart.
