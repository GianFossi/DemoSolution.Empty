/// SI and engineering units of measure definitions for mechanical applications.
module DemoSolution.Core.UnitsOfMeasure

// ─── SI Base Units ────────────────────────────────────────────────────────────

[<Measure>] type m      // metre
[<Measure>] type kg     // kilogram
[<Measure>] type s      // second
[<Measure>] type A      // ampere
[<Measure>] type K      // kelvin
[<Measure>] type mol    // mole
[<Measure>] type cd     // candela

// ─── Derived Units ────────────────────────────────────────────────────────────

[<Measure>] type N  = kg * m / s^2      // newton
[<Measure>] type Pa = N / m^2           // pascal (pressure / stress)
[<Measure>] type J  = N * m             // joule (energy)
[<Measure>] type W  = J / s             // watt (power)
[<Measure>] type Hz = 1 / s             // hertz (frequency)

// ─── Common Engineering Sub-units ────────────────────────────────────────────

[<Measure>] type mm  // millimetre
[<Measure>] type cm  // centimetre
[<Measure>] type km  // kilometre

[<Measure>] type g   // gram
[<Measure>] type t   // metric ton

[<Measure>] type MPa // megapascal (= 10⁶ Pa); use explicit conversions below
[<Measure>] type kN  // kilonewton

[<Measure>] type deg // degree (angle)
[<Measure>] type rad // radian

[<Measure>] type rpm // revolutions per minute

// ─── Conversion Factors ───────────────────────────────────────────────────────

let mmPerM   : float<mm/m>   = 1000.0<mm/m>
let mPerMm   : float<m/mm>   = 0.001<m/mm>
let kgPerG   : float<kg/g>   = 0.001<kg/g>
let gPerKg   : float<g/kg>   = 1000.0<g/kg>
let degPerRad : float<deg/rad> = (180.0 / System.Math.PI) * 1.0<deg/rad>
let radPerDeg : float<rad/deg> = (System.Math.PI / 180.0) * 1.0<rad/deg>
let paPerMPa  : float<Pa/MPa>  = 1_000_000.0<Pa/MPa>
let mpaPerPa  : float<MPa/Pa>  = 0.000001<MPa/Pa>
let nPerKN    : float<N/kN>    = 1_000.0<N/kN>
let knPerN    : float<kN/N>    = 0.001<kN/N>

let toMm (x: float<m>)   : float<mm>  = x * mmPerM
let toM  (x: float<mm>)  : float<m>   = x * mPerMm
let toDeg (x: float<rad>) : float<deg> = x * degPerRad
let toRad (x: float<deg>) : float<rad> = x * radPerDeg
let toMPa (x: float<Pa>)  : float<MPa> = x * mpaPerPa
let toPa  (x: float<MPa>) : float<Pa>  = x * paPerMPa
let toKN  (x: float<N>)   : float<kN>  = x * knPerN
let toN   (x: float<kN>)  : float<N>   = x * nPerKN
