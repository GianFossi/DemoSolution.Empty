namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Data.UnitSystems.SI.UnitSymbols

// ---------------------------------------------------------------------------
// Units of the SI_ASME_Unicode units set.
//
// The set maps an imperial "system" unit onto a metric "user" unit. Each unit
// below is a distinct measure on purpose: F# will not convert between them
// implicitly, so every conversion has to go through UnitSet.Convert and stays
// visible in the code.
// ---------------------------------------------------------------------------

/// <summary>
/// Defines the imperial length unit used for element length and elevation.
/// </summary>
[<Measure>]
type ft

/// <summary>
/// Defines the imperial length unit used for diameter, wall thickness,
/// area, volume and second moment of area.
/// </summary>
[<Measure>]
type inch

/// <summary>
/// Defines the imperial length unit used for wind speed.
/// </summary>
[<Measure>]
type mi

/// <summary>
/// Defines the metric length unit of the user side of the set.
/// </summary>
[<Measure>]
type mm

/// <summary>
/// Defines the metric length unit used by the density and areal-weight rows.
/// </summary>
[<Measure>]
type cm

/// <summary>
/// Defines the metric length unit used for wind speed.
/// </summary>
[<Measure>]
type km

/// <summary>
/// Defines the time unit used for wind speed.
/// </summary>
[<Measure>]
type hr

/// <summary>
/// Defines the imperial force unit (pound-force), used for force, moments
/// and wind load.
/// </summary>
[<Measure>]
type lbf

/// <summary>
/// Defines the imperial mass unit (pound-mass), used for dynamic mass,
/// densities and tray weight. Kept distinct from <c>lbf</c> because the set
/// spells both of them "pounds" while they are different physical quantities.
/// </summary>
[<Measure>]
type lbm

/// <summary>
/// Defines the imperial stress and pressure unit (pounds per square inch).
/// </summary>
[<Measure>]
type psi

/// <summary>
/// Defines the metric stress and pressure unit of the user side of the set.
/// </summary>
[<Measure>]
type MPa

/// <summary>
/// Defines the metric pressure unit used by the wind-load row.
/// </summary>
[<Measure>]
type kPa

/// <summary>
/// Defines the imperial temperature scale of the set (degrees Fahrenheit).
/// </summary>
[<Measure>]
type degF

/// <summary>
/// Defines the metric temperature scale of the set (degrees Celsius).
/// </summary>
[<Measure>]
type degC

/// <summary>
/// Defines a temperature <em>difference</em> in Fahrenheit degrees. Kept apart
/// from <c>degF</c> because an interval converts with the scale factor alone
/// while an absolute reading also needs the 32 degree offset. Separate measures
/// make the compiler refuse one where the other is meant.
/// </summary>
[<Measure>]
type degFdiff

/// <summary>
/// Defines a temperature <em>difference</em> in Celsius degrees. See
/// <c>degFdiff</c> for why intervals carry their own measure.
/// </summary>
[<Measure>]
type degCdiff

/// <summary>
/// Defines the metric volume unit of the user side of the set (litre).
/// </summary>
[<Measure>]
type L

/// <summary>
/// Defines the dimensionless acceleration load factor, expressed in multiples
/// of standard gravity. The set carries it through unchanged.
/// </summary>
[<Measure>]
type gLoad

/// <summary>
/// Provides explicit constructors and converters for measured quantities.
/// Keep raw numeric values at the boundary and typed values in the domain.
/// </summary>
module Units =

    /// <summary>
    /// Converts a raw numeric value into kilograms per second.
    /// </summary>
    let kilogramsPerSecond (value: float) : float<kg / s> =
        // Multiply by the unit marker once so the rest of the domain stays typed.
        value * 1.0<kg / s>

    /// <summary>
    /// Converts a raw numeric value into joules per kilogram-kelvin.
    /// </summary>
    let joulesPerKilogramKelvin (value: float) : float<J / (kg * K)> =
        // Specific heat is stored in the standard SI combination used by the formula.
        value * 1.0<J / (kg * K)>

    /// <summary>
    /// Converts a raw numeric value into kelvin.
    /// </summary>
    let kelvin (value: float) : float<K> =
        // The demo keeps temperatures in absolute SI units to avoid hidden offsets.
        value * 1.0<K>

    /// <summary>
    /// Converts any measured float back to a raw number at the I/O boundary.
    /// </summary>
    let toFloat (value: float<'Measure>) : float =
        // Strip the unit marker only when data leaves the pure domain layer.
        float value
