# The system of units, and the C# user interface

## What declares a unit

`Domain/SystemUnits.fs` is the single place that says which unit this solution
stores each quantity in. Everything else reads it:

```text
Domain/UnitCatalog.fs          declares  the process families and their units
Domain/SystemUnits.fs          declares  SystemQuantity -> unit + where its
        |                                alternatives come from
Infrastructure/UnitInterop.fs  resolves  both sources behind one API
        |
ViewModels/MainViewModel.cs    binds     the resolved metadata to each field
        |
MainWindow.xaml                shows     label, unit, decimals, unit picker
```

No unit symbol is written in the XAML or in the view model. A field's label,
unit and decimal places all arrive as one `UnitFieldMetadata` record, so the
unit on screen is the unit the domain stores, by construction.

## Two places units come from

Each quantity declares a `UnitSource`:

- **`Presentation`** — units come from `NumericInput.Core.UnitRegistry`, named
  by its `PhysicsFamily`. The input control then offers its own unit picker and
  parses a unit typed after the number (`100 bar`). Used for the geometry and
  mechanics quantities it already carries.
- **`Catalog`** — units come from this solution's own `UnitCatalog`. Used for
  the process quantities the presentation catalogue does not carry, and for a
  temperature difference.

`UnitRegistry` is a closed static table with no registration API, so extending
it was not an option. Of the process quantities this solution needs it knows
only frequency, thermal conductivity and power.

Callers do not need to know which source a quantity uses.
`UnitInterop.UnitsFor` and the two conversion functions take a
`SystemQuantity` and a symbol either way.

## A difference is not a reading

**A temperature difference of 40 K is 40 °C.** The two scales share a degree
and differ only in origin, so converting an *interval* between them is the
identity. It is only a *reading* that shifts by 273.15.

That makes temperature the one quantity where the same unit symbol means two
different conversions, which is why the two are separate here:

| | Stored in | Source | 313.15 in °C |
|---|---|---|---|
| `AbsoluteTemperature` | K | `Presentation "Temperature"` | 40 |
| `TemperatureDifference` | K | `Catalog TemperatureInterval` | 313.15 |

The interval family is purely multiplicative — `K` and `deltaC` both carry a
factor of one, `deltaF` and `deltaR` carry 5/9 — so a difference never picks up
an offset. Sending it through the presentation `Temperature` family instead
would subtract 273.15 from a difference, and nothing in that catalogue would
object, because kelvin is a temperature unit to it either way.

The same distinction exists in the units set, where it is enforced in the type
system by the `degFdiff` and `degCdiff` measures. See
[UNIT_SETS.md](UNIT_SETS.md).

## The process families

Declared in `Domain/UnitCatalog.fs`. The first unit of each family is its base
unit, and every factor is derived from a handful of defined constants at the
top of the file rather than transcribed, so any row can be checked against its
definition.

| Family | Units |
|---|---|
| TemperatureInterval | `K`, `deltaC`, `deltaF`, `deltaR` |
| SpecificHeat | `J/(kg*K)`, `kJ/(kg*K)`, `J/(g*C)`, `kcal/(kg*C)`, `cal/(g*C)`, `BTU/(lb*F)` |
| SpecificEnthalpy | `J/kg`, `kJ/kg`, `MJ/kg`, `kcal/kg`, `cal/g`, `BTU/lb` |
| SpecificEntropy | `J/(kg*K)`, `kJ/(kg*K)`, `kcal/(kg*C)`, `BTU/(lb*F)` |
| DynamicViscosity | `Pa*s`, `mPa*s`, `cP`, `P`, `kg/(m*s)`, `lb/(ft*h)`, `lb/(ft*s)` |
| KinematicViscosity | `m2/s`, `mm2/s`, `cSt`, `St`, `ft2/s`, `ft2/h` |
| ThermalDiffusivity | `m2/s`, `mm2/s`, `cm2/s`, `m2/h`, `ft2/s`, `ft2/h` |
| Frequency | `Hz`, `cpm`, `rpm`, `rad/s`, `kHz` |
| MomentumFlux (rho-v-squared) | `kg/(m*s2)`, `Pa`, `kPa`, `bar`, `psi`, `lb/(ft*s2)` |
| MassFlow | `kg/s`, `kg/h`, `g/s`, `t/h`, `lb/s`, `lb/h` |
| VolumetricFlow | `m3/s`, `m3/h`, `L/s`, `L/min`, `ft3/s`, `ft3/h`, `gpm` |
| ThermalConductivity | `W/(m*K)`, `kW/(m*K)`, `kcal/(h*m*C)`, `cal/(s*cm*C)`, `BTU/(h*ft*F)` |
| FilmCoefficient | `W/(m2*K)`, `kW/(m2*K)`, `kcal/(h*m2*C)`, `cal/(s*cm2*C)`, `BTU/(h*ft2*F)` |
| FoulingResistance | `m2*K/W`, `m2*C/W`, `h*m2*C/kcal`, `h*ft2*F/BTU` |
| HeatTransferRate | `W`, `kW`, `MW`, `kcal/h`, `BTU/h`, `MMBTU/h` |

Two notes on the constants:

- The **International Table** BTU (1055.05585262 J) and kcal (4186.8 J) are
  used throughout, not the thermochemical ones. This is what gives the familiar
  1.163 W/(m·K) and 5.678263 W/(m²·K). The presentation catalogue's `kcal` is
  the 4184 J thermochemical calorie, which is a food-energy unit and about
  0.07 % away.
- **Rho-v-squared is dimensionally a pressure.** `kg/(m·s²)` and `Pa` are the
  same unit, which is why both appear in that family.

Specific heat and specific entropy share a dimension, and both use
`J/(kg*K)`. They are kept as separate families anyway, so a control cannot
offer to read an entropy as a heat capacity. A symbol belongs to a family, not
to the catalogue as a whole.

## Four traps in the presentation catalogue

**A symbol can resolve into the wrong family.** `UnitRegistry` keeps the first
alias it sees, and `Pressure` is declared before `Stress`. So
`UnitRegistry.Get("MPa").Family` is `Pressure`, always — pairing that with a
stress target makes `UnitConverter.Convert` throw. The `_s`-suffixed keys
(`MPa_s`, `psi_s`) select the stress family. The same applies to `m³`, which
resolves to `Volume` and never `SectionModulus`.

**Some units cannot be named at all.** The alias map is *case-insensitive* as
well as first-wins, so a few units are shadowed outright:

| Unit | Shadowed by | Reachable as |
|---|---|---|
| `MPa` (Stress) | `MPa` (Pressure) | `MPa_s` |
| `kn` (knot) | `kN` (kilonewton) | `kt` |
| `Gal` (galileo) | `gal` (US gallon) | nothing |

`UnitInterop.tryResolvableKey` therefore searches a unit's aliases for one that
looks that same unit back up, and a unit with no such alias — the galileo — is
not offered at all. A `UnitDefinition.Symbol` is a label, not a key.

**Some units simply are not there.** `kg/cm³` and `kg/cm²` are registered
nowhere, under any spelling, so the density and tray-weight rows of the
SI_ASME set have no counterpart. The solution stores `kg/m³` and `kg/m²`
instead, and `UnitInterop.setBindings` carries the remaining decade shift in
`UserScale`.

**Whole families are missing.** There is no mass-flow, specific-heat,
viscosity, film-coefficient or fouling-resistance family. That is what
`UnitCatalog` is for.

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

What the input control adds, all of it from `NumericInput.WPF`, on the fields
whose units it carries:

- click the unit symbol to switch to any other unit of its family;
- type the unit with the number (`80 degC`) and it converts on entry, or
  refuses if the family does not match;
- start with `=` for an expression, such as `=2.5*1.2`.

The right-hand panel carries a converter that reaches **every** quantity and
every unit, including the process families the control knows nothing about. It
opens on the temperature difference, where 40 K reads as 40 deltaC and 72
deltaF. Below it is the declaration itself, so the tables above and the running
window cannot drift apart.
