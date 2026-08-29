namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Data.UnitSystems.SI.UnitSymbols

/// <summary>
/// Identifies one row of a units set. The cases follow the quantities of the
/// SI_ASME_Unicode set, in the order the set declares them.
/// </summary>
type Quantity =
    | ElementLength
    | Force
    | MassDynamics
    | Area
    | Moments
    | Stress
    | TemperatureScale
    | Pressure
    | ElasticModulus
    | MetalDensity
    | InsulationDensity
    | FluidDensity
    | WindSpeed
    | TrayWeight
    | Inertia
    | GLoad
    | WindLoad
    | Elevation
    | Volume
    | Diameter
    | WallThickness

/// <summary>
/// Describes one row of a units set: the quantity it applies to, the labels
/// of the two unit systems and the multiplier that maps the system unit onto
/// the user unit, as <c>userValue = systemValue * Constant</c>.
/// </summary>
type UnitConversion =
    {
        Quantity: Quantity
        /// Row label exactly as the units set spells it.
        Name: string
        /// Imperial unit the set calls the "system" unit.
        SystemUnit: string
        /// Multiplier from the system unit to the user unit.
        Constant: float
        /// Metric unit the set calls the "user" unit.
        UserUnit: string
    }

/// <summary>
/// Holds the SI_ASME_Unicode units set and its typed converters.
/// The whole module is pure: it only maps numbers between two unit systems.
/// </summary>
module UnitSet =

    /// <summary>
    /// Name of the custom units set this module reproduces.
    /// </summary>
    [<Literal>]
    let Name = "SI_ASME_Unicode"

    /// <summary>
    /// The units set as declared, one entry per quantity, in declaration order.
    /// Constants are the set's own values, kept verbatim rather than replaced
    /// by exact conversion factors, so results stay reproducible against the
    /// source. See <c>exactConstant</c> for the analytical factors.
    /// </summary>
    let table: UnitConversion list =
        [ { Quantity = ElementLength
            Name = "Element Length"
            SystemUnit = "feet"
            Constant = 304.799988
            UserUnit = "mm" }
          { Quantity = Force
            Name = "Force"
            SystemUnit = "pounds"
            Constant = 4.448000
            UserUnit = "N" }
          { Quantity = MassDynamics
            Name = "Mass(dynamics)"
            SystemUnit = "pounds"
            Constant = 0.453600
            UserUnit = "kg" }
          { Quantity = Area
            Name = "Area"
            SystemUnit = "sq. inches"
            Constant = 645.159973
            UserUnit = "mm^2" }
          { Quantity = Moments
            Name = "Moments"
            SystemUnit = "foot-pounds"
            Constant = 1356.300049
            UserUnit = "N-mm" }
          { Quantity = Stress
            Name = "Stress"
            SystemUnit = "lbs./sq.in."
            Constant = 0.006895
            UserUnit = "MPa" }
          { Quantity = TemperatureScale
            Name = "Temperature Scale"
            SystemUnit = "degrees F"
            Constant = 0.555600
            UserUnit = "C" }
          { Quantity = Pressure
            Name = "Pressure"
            SystemUnit = "psig"
            Constant = 0.006895
            UserUnit = "MPa" }
          { Quantity = ElasticModulus
            Name = "Elastic Modulus"
            SystemUnit = "lbs./sq.in."
            Constant = 0.006895
            UserUnit = "MPa" }
          { Quantity = MetalDensity
            Name = "Metal Density"
            SystemUnit = "lbs./cu.in."
            Constant = 0.027680
            UserUnit = "kg/cm^3" }
          { Quantity = InsulationDensity
            Name = "Insulation Density"
            SystemUnit = "lbs./cu.ft."
            Constant = 0.000016
            UserUnit = "kg/cm^3" }
          { Quantity = FluidDensity
            Name = "Fluid Density"
            SystemUnit = "lbs./cu.ft."
            Constant = 0.000016
            UserUnit = "kg/cm^3" }
          { Quantity = WindSpeed
            Name = "Wind Speed"
            SystemUnit = "miles/hr"
            Constant = 1.609300
            UserUnit = "km/hr" }
          { Quantity = TrayWeight
            Name = "Tray Weight"
            SystemUnit = "lb./sq.ft."
            Constant = 0.000488
            UserUnit = "kgs/cm^2" }
          { Quantity = Inertia
            Name = "Inertia"
            SystemUnit = "in.^4"
            Constant = 416231.000000
            UserUnit = "mm^4" }
          { Quantity = GLoad
            Name = "G Load"
            SystemUnit = "g's"
            Constant = 1.000000
            UserUnit = "g's" }
          { Quantity = WindLoad
            Name = "Wind Load"
            SystemUnit = "lbs./sq.ft"
            Constant = 0.047879
            UserUnit = "kPa" }
          { Quantity = Elevation
            Name = "Elevation"
            SystemUnit = "feet"
            Constant = 304.799988
            UserUnit = "mm" }
          { Quantity = Volume
            Name = "Volume"
            SystemUnit = "cubic inches"
            Constant = 0.016390
            UserUnit = "ltr" }
          { Quantity = Diameter
            Name = "Diameter"
            SystemUnit = "inches"
            Constant = 25.400000
            UserUnit = "mm" }
          { Quantity = WallThickness
            Name = "Wall Thickness"
            SystemUnit = "inches"
            Constant = 25.400000
            UserUnit = "mm" } ]

    /// <summary>
    /// Returns the row of a quantity, or <c>None</c> when the set omits it.
    /// </summary>
    let tryFind (quantity: Quantity) : UnitConversion option =
        table |> List.tryFind (fun row -> row.Quantity = quantity)

    /// <summary>
    /// Returns the set's multiplier for a quantity. Every case of
    /// <c>Quantity</c> has a row, so a miss is a programming error and is
    /// reported as one rather than silently defaulting to 1.
    /// </summary>
    let constantOf (quantity: Quantity) : float =
        match tryFind quantity with
        | Some row -> row.Constant
        | None -> failwithf "The %s units set declares no row for %A." Name quantity

    /// <summary>
    /// Returns the analytical conversion factor for a quantity, built from the
    /// exact definitions (1 in = 25.4 mm, 1 lb = 0.45359237 kg,
    /// 1 lbf = 4.4482216152605 N). Use it to audit the set's own constants,
    /// never to replace them.
    /// </summary>
    let exactConstant (quantity: Quantity) : float =
        // Exact base definitions; every factor below is derived from these.
        let mmPerInch = 25.4
        let mmPerFoot = 304.8
        let kgPerPound = 0.45359237
        let newtonPerPoundForce = 4.4482216152605
        let cmPerInch = 2.54
        let cmPerFoot = 30.48

        match quantity with
        | ElementLength
        | Elevation -> mmPerFoot
        | Diameter
        | WallThickness -> mmPerInch
        | Force -> newtonPerPoundForce
        | MassDynamics -> kgPerPound
        | Area -> mmPerInch ** 2.0
        | Moments -> newtonPerPoundForce * mmPerFoot
        | Stress
        | Pressure
        | ElasticModulus ->
            // 1 psi = 1 lbf / in^2, expressed in MPa (= N/mm^2).
            newtonPerPoundForce / (mmPerInch ** 2.0)
        | TemperatureScale ->
            // Scale factor only: 1 degF interval = 5/9 degC interval.
            5.0 / 9.0
        | MetalDensity -> kgPerPound / (cmPerInch ** 3.0)
        | InsulationDensity
        | FluidDensity -> kgPerPound / (cmPerFoot ** 3.0)
        | WindSpeed -> 1.609344
        | TrayWeight -> kgPerPound / (cmPerFoot ** 2.0)
        | Inertia -> mmPerInch ** 4.0
        | GLoad -> 1.0
        | WindLoad ->
            // 1 lbf/ft^2 in kPa: N per square foot converted to square metres.
            newtonPerPoundForce / (0.3048 ** 2.0) / 1000.0
        | Volume ->
            // 1 in^3 in litres: cubic centimetres divided by 1000.
            (cmPerInch ** 3.0) / 1000.0

    /// <summary>
    /// Returns how far the set's constant sits from the analytical factor, as
    /// a relative deviation. A positive value means the set rounds up.
    /// </summary>
    let relativeDeviation (quantity: Quantity) : float =
        let exact = exactConstant quantity
        (constantOf quantity - exact) / exact

    /// <summary>
    /// Converts values from the system (imperial) side of the set to the user
    /// (metric) side. Each function applies the set's own constant, so the
    /// results reproduce the source rather than an idealised conversion.
    /// </summary>
    module Convert =

        /// <summary>
        /// Converts an element length or an elevation from feet to millimetres.
        /// </summary>
        let feetToMillimetres (value: float<ft>) : float<mm> =
            float value * constantOf ElementLength * 1.0<mm>

        /// <summary>
        /// Converts a diameter or a wall thickness from inches to millimetres.
        /// </summary>
        let inchesToMillimetres (value: float<inch>) : float<mm> =
            float value * constantOf Diameter * 1.0<mm>

        /// <summary>
        /// Converts a force from pounds-force to newtons.
        /// </summary>
        let poundsForceToNewtons (value: float<lbf>) : float<N> =
            float value * constantOf Force * 1.0<N>

        /// <summary>
        /// Converts a dynamic mass from pounds-mass to kilograms.
        /// </summary>
        let poundsMassToKilograms (value: float<lbm>) : float<kg> =
            float value * constantOf MassDynamics * 1.0<kg>

        /// <summary>
        /// Converts an area from square inches to square millimetres.
        /// </summary>
        let squareInchesToSquareMillimetres (value: float<inch^2>) : float<mm^2> =
            float value * constantOf Area * 1.0<mm^2>

        /// <summary>
        /// Converts a moment from foot-pounds to newton-millimetres.
        /// </summary>
        let footPoundsToNewtonMillimetres (value: float<ft * lbf>) : float<N * mm> =
            float value * constantOf Moments * 1.0<N * mm>

        /// <summary>
        /// Converts a stress from pounds per square inch to megapascals.
        /// </summary>
        let stressToMegapascals (value: float<psi>) : float<MPa> =
            float value * constantOf Stress * 1.0<MPa>

        /// <summary>
        /// Converts an elastic modulus from pounds per square inch to megapascals.
        /// </summary>
        let elasticModulusToMegapascals (value: float<psi>) : float<MPa> =
            float value * constantOf ElasticModulus * 1.0<MPa>

        /// <summary>
        /// Converts a pressure from psi to megapascals. The set declares the
        /// system unit as psig, so the result carries the same gauge reference
        /// as the input: this is not an absolute pressure.
        /// </summary>
        let pressureToMegapascals (value: float<psi>) : float<MPa> =
            float value * constantOf Pressure * 1.0<MPa>

        /// <summary>
        /// Converts a temperature <em>difference</em> from Fahrenheit degrees to
        /// Celsius degrees. This is what the set's single constant expresses.
        /// </summary>
        let fahrenheitIntervalToCelsius (value: float<degF>) : float<degC> =
            float value * constantOf TemperatureScale * 1.0<degC>

        /// <summary>
        /// Converts an absolute temperature from degrees Fahrenheit to degrees
        /// Celsius. The set stores only the scale factor, so the 32 degree
        /// offset is applied here: a scale factor alone would be wrong for any
        /// temperature that is not a difference.
        /// </summary>
        let fahrenheitToCelsius (value: float<degF>) : float<degC> =
            (float value - 32.0) * constantOf TemperatureScale * 1.0<degC>

        /// <summary>
        /// Converts a metal density from pounds per cubic inch to kilograms per
        /// cubic centimetre.
        /// </summary>
        let metalDensityToKilogramsPerCubicCentimetre
            (value: float<lbm / inch^3>)
            : float<kg / cm^3> =
            float value * constantOf MetalDensity * 1.0<kg / cm^3>

        /// <summary>
        /// Converts an insulation density from pounds per cubic foot to
        /// kilograms per cubic centimetre.
        /// </summary>
        let insulationDensityToKilogramsPerCubicCentimetre
            (value: float<lbm / ft^3>)
            : float<kg / cm^3> =
            float value * constantOf InsulationDensity * 1.0<kg / cm^3>

        /// <summary>
        /// Converts a fluid density from pounds per cubic foot to kilograms per
        /// cubic centimetre.
        /// </summary>
        let fluidDensityToKilogramsPerCubicCentimetre
            (value: float<lbm / ft^3>)
            : float<kg / cm^3> =
            float value * constantOf FluidDensity * 1.0<kg / cm^3>

        /// <summary>
        /// Converts a wind speed from miles per hour to kilometres per hour.
        /// </summary>
        let milesPerHourToKilometresPerHour (value: float<mi / hr>) : float<km / hr> =
            float value * constantOf WindSpeed * 1.0<km / hr>

        /// <summary>
        /// Converts a tray weight from pounds per square foot to kilograms per
        /// square centimetre. Despite sharing the "lb./sq.ft" label with wind
        /// load, this row is a mass per unit area, not a pressure.
        /// </summary>
        let trayWeightToKilogramsPerSquareCentimetre (value: float<lbm / ft^2>) : float<kg / cm^2> =
            float value * constantOf TrayWeight * 1.0<kg / cm^2>

        /// <summary>
        /// Converts a second moment of area from inches to the fourth power to
        /// millimetres to the fourth power.
        /// </summary>
        let quarticInchesToQuarticMillimetres (value: float<inch^4>) : float<mm^4> =
            float value * constantOf Inertia * 1.0<mm^4>

        /// <summary>
        /// Passes an acceleration load factor through unchanged: both sides of
        /// the set express it in multiples of standard gravity.
        /// </summary>
        let gLoad (value: float<gLoad>) : float<gLoad> = value * constantOf GLoad

        /// <summary>
        /// Converts a wind load from pounds-force per square foot to kilopascals.
        /// </summary>
        let windLoadToKilopascals (value: float<lbf / ft^2>) : float<kPa> =
            float value * constantOf WindLoad * 1.0<kPa>

        /// <summary>
        /// Converts a volume from cubic inches to litres.
        /// </summary>
        let cubicInchesToLitres (value: float<inch^3>) : float<L> =
            float value * constantOf Volume * 1.0<L>
