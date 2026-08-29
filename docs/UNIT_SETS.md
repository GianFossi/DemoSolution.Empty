# Unit Sets

## SI_ASME_Unicode

A units set maps an imperial *system* unit onto a metric *user* unit through a
single multiplier: `userValue = systemValue * Constant`.

The set is reproduced in [`Domain/UnitSets.fs`](../src/DemoSolution.Empty/Domain/UnitSets.fs)
as `UnitSet.table`, one entry per quantity, in declaration order.

| Name | System unit | Constant | User unit |
|---|---|---|---|
| Element Length | feet | 304.799988 | mm |
| Force | pounds | 4.448000 | N |
| Mass(dynamics) | pounds | 0.453600 | kg |
| Area | sq. inches | 645.159973 | mm^2 |
| Moments | foot-pounds | 1356.300049 | N-mm |
| Stress | lbs./sq.in. | 0.006895 | MPa |
| Temperature Scale | degrees F | 0.555600 | C |
| Pressure | psig | 0.006895 | MPa |
| Elastic Modulus | lbs./sq.in. | 0.006895 | MPa |
| Metal Density | lbs./cu.in. | 0.027680 | kg/cm^3 |
| Insulation Density | lbs./cu.ft. | 0.000016 | kg/cm^3 |
| Fluid Density | lbs./cu.ft. | 0.000016 | kg/cm^3 |
| Wind Speed | miles/hr | 1.609300 | km/hr |
| Tray Weight | lb./sq.ft. | 0.000488 | kgs/cm^2 |
| Inertia | in.^4 | 416231.000000 | mm^4 |
| G Load | g's | 1.000000 | g's |
| Wind Load | lbs./sq.ft | 0.047879 | kPa |
| Elevation | feet | 304.799988 | mm |
| Volume | cubic inches | 0.016390 | ltr |
| Diameter | inches | 25.400000 | mm |
| Wall Thickness | inches | 25.400000 | mm |

## Why the constants are kept verbatim

The table stores the set's own constants, not exact conversion factors, so
results reproduce the source (`REL-6`). `UnitSet.exactConstant` derives the
analytical factor of each row from the exact definitions — 1 in = 25.4 mm,
1 lb = 0.45359237 kg, 1 lbf = 4.4482216152605 N — and
`UnitSet.relativeDeviation` reports the gap. A test audits the whole table and
pins the least accurate rows, so an edit cannot quietly change how accurate the
set is.

Every row is within 0.12 % of its exact factor. The rows worth knowing about:

| Row | Deviation | Cause |
|---|---|---|
| Insulation Density, Fluid Density | −0.115 % | `0.000016` keeps two significant digits of `1.6018e-5` |
| Tray Weight | −0.050 % | `0.000488` truncates `4.88243e-4` |
| Moments | +0.036 % | `1356.300049` against an exact `1355.81795`; the only row that does not round its exact factor |

All other rows are within 0.02 %.

## Three traps in this set

**Temperature is a scale factor, not a conversion.** The set carries one
constant, `0.5556`, which is the 5/9 ratio between a Fahrenheit and a Celsius
*interval*. Applying it to an absolute reading is wrong by about 18 degrees.
`Convert.fahrenheitIntervalToCelsius` uses the constant as declared;
`Convert.fahrenheitToCelsius` subtracts the 32 degree offset first. Pick the one
that matches the quantity.

**"pounds" means two different things.** Force and Moments use pound-*force*;
Mass(dynamics), the densities and Tray Weight use pound-*mass*. They are
separate measures (`lbf`, `lbm`) so the compiler keeps them apart.

**"lbs./sq.ft" means two different things too.** Tray Weight is a mass per unit
area and converts to `kg/cm^2`; Wind Load is a pressure and converts to `kPa`.
Same label in the dialog, different physical quantity.

Also note that Pressure declares its system unit as *psig* — gauge. The
conversion preserves the reference, so the result is gauge MPa, not absolute.

## Typed conversions

Each unit is a distinct F# unit of measure, so the compiler refuses an implicit
mix. Conversions go through `UnitSet.Convert`, which applies the table constant:

```fsharp
open DemoSolution.Empty.Domain

let diameter = UnitSet.Convert.inchesToMillimetres 48.0<inch>       // 1219.2 mm
let allowable = UnitSet.Convert.stressToMegapascals 20000.0<psi>    // 137.9 MPa
let shell = UnitSet.Convert.fahrenheitToCelsius 650.0<degF>         // 343.36 C
```
