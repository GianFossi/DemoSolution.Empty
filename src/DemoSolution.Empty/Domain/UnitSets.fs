namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Data.UnitSystems.SI.UnitSymbols
open Microsoft.FSharp.Reflection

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
    /// Every case of <c>Quantity</c>, in declaration order. Derived from the
    /// union itself so a case cannot be added without the completeness check
    /// below noticing that the table has no row for it.
    /// </summary>
    let quantities: Quantity list =
        FSharpType.GetUnionCases typeof<Quantity>
        |> Array.map (fun case -> FSharpValue.MakeUnion(case, [||]) :?> Quantity)
        |> Array.toList

    /// <summary>
    /// The table indexed by quantity. Built once, so a conversion costs a
    /// lookup instead of a scan of the whole list, and validated while it is
    /// built: a duplicated or missing row is a transcription error in the set
    /// and fails here rather than surfacing later as a wrong number.
    /// </summary>
    let private byQuantity: Map<Quantity, UnitConversion> =
        let map = table |> List.map (fun row -> row.Quantity, row) |> Map.ofList

        if List.length table <> Map.count map then
            failwithf "The %s units set declares the same quantity on more than one row." Name

        match quantities |> List.filter (fun quantity -> not (Map.containsKey quantity map)) with
        | [] -> map
        | missing -> failwithf "The %s units set declares no row for %A." Name missing

    /// <summary>
    /// Returns the row of a quantity, or <c>None</c> when the set omits it.
    /// </summary>
    let tryFind (quantity: Quantity) : UnitConversion option = Map.tryFind quantity byQuantity

    /// <summary>
    /// Returns the row of a quantity. Total by construction: the lookup refuses
    /// to build unless every case of <c>Quantity</c> has a row.
    /// </summary>
    let rowOf (quantity: Quantity) : UnitConversion = byQuantity[quantity]

    /// <summary>
    /// Returns the set's multiplier for a quantity, as
    /// <c>userValue = systemValue * Constant</c>.
    /// </summary>
    let constantOf (quantity: Quantity) : float = (rowOf quantity).Constant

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

    // -----------------------------------------------------------------------
    // Generic scaling. One implementation per direction: the public converters
    // below carry only the typed signature that pins which pair of measures a
    // quantity maps between, so no row can invent its own arithmetic.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Applies the set constant in the system-to-user direction.
    /// </summary>
    let private scaleToUser<[<Measure>] 'System, [<Measure>] 'User>
        (quantity: Quantity)
        (value: float<'System>)
        : float<'User> =
        LanguagePrimitives.FloatWithMeasure<'User>(float value * constantOf quantity)

    /// <summary>
    /// Applies the set constant in the user-to-system direction. Every constant
    /// of the set is strictly positive, which the test suite pins, so the
    /// division is defined for every row.
    /// </summary>
    let private scaleToSystem<[<Measure>] 'System, [<Measure>] 'User>
        (quantity: Quantity)
        (value: float<'User>)
        : float<'System> =
        LanguagePrimitives.FloatWithMeasure<'System>(float value / constantOf quantity)

    /// <summary>
    /// Converts values from the system (imperial) side of the set to the user
    /// (metric) side. Each function applies the set's own constant, so the
    /// results reproduce the source rather than an idealised conversion.
    /// </summary>
    module Convert =

        /// <summary>
        /// Converts an element length or an elevation from feet to millimetres.
        /// </summary>
        let feetToMillimetres (value: float<ft>) : float<mm> = scaleToUser ElementLength value

        /// <summary>
        /// Converts a diameter or a wall thickness from inches to millimetres.
        /// </summary>
        let inchesToMillimetres (value: float<inch>) : float<mm> = scaleToUser Diameter value

        /// <summary>
        /// Converts a force from pounds-force to newtons.
        /// </summary>
        let poundsForceToNewtons (value: float<lbf>) : float<N> = scaleToUser Force value

        /// <summary>
        /// Converts a dynamic mass from pounds-mass to kilograms.
        /// </summary>
        let poundsMassToKilograms (value: float<lbm>) : float<kg> = scaleToUser MassDynamics value

        /// <summary>
        /// Converts an area from square inches to square millimetres.
        /// </summary>
        let squareInchesToSquareMillimetres (value: float<inch^2>) : float<mm^2> =
            scaleToUser Area value

        /// <summary>
        /// Converts a moment from foot-pounds to newton-millimetres.
        /// </summary>
        let footPoundsToNewtonMillimetres (value: float<ft * lbf>) : float<N * mm> =
            scaleToUser Moments value

        /// <summary>
        /// Converts a stress from pounds per square inch to megapascals.
        /// </summary>
        let stressToMegapascals (value: float<psi>) : float<MPa> = scaleToUser Stress value

        /// <summary>
        /// Converts an elastic modulus from pounds per square inch to megapascals.
        /// </summary>
        let elasticModulusToMegapascals (value: float<psi>) : float<MPa> =
            scaleToUser ElasticModulus value

        /// <summary>
        /// Converts a pressure from psi to megapascals. The set declares the
        /// system unit as psig, so the result carries the same gauge reference
        /// as the input: this is not an absolute pressure.
        /// </summary>
        let pressureToMegapascals (value: float<psi>) : float<MPa> = scaleToUser Pressure value

        /// <summary>
        /// Converts a temperature <em>difference</em> from Fahrenheit degrees to
        /// Celsius degrees. This is what the set's single constant expresses;
        /// the interval measures stop it being applied to a reading.
        /// </summary>
        let fahrenheitIntervalToCelsius (value: float<degFdiff>) : float<degCdiff> =
            scaleToUser TemperatureScale value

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
            scaleToUser MetalDensity value

        /// <summary>
        /// Converts an insulation density from pounds per cubic foot to
        /// kilograms per cubic centimetre.
        /// </summary>
        let insulationDensityToKilogramsPerCubicCentimetre
            (value: float<lbm / ft^3>)
            : float<kg / cm^3> =
            scaleToUser InsulationDensity value

        /// <summary>
        /// Converts a fluid density from pounds per cubic foot to kilograms per
        /// cubic centimetre.
        /// </summary>
        let fluidDensityToKilogramsPerCubicCentimetre
            (value: float<lbm / ft^3>)
            : float<kg / cm^3> =
            scaleToUser FluidDensity value

        /// <summary>
        /// Converts a wind speed from miles per hour to kilometres per hour.
        /// </summary>
        let milesPerHourToKilometresPerHour (value: float<mi / hr>) : float<km / hr> =
            scaleToUser WindSpeed value

        /// <summary>
        /// Converts a tray weight from pounds per square foot to kilograms per
        /// square centimetre. Despite sharing the "lb./sq.ft" label with wind
        /// load, this row is a mass per unit area, not a pressure.
        /// </summary>
        let trayWeightToKilogramsPerSquareCentimetre (value: float<lbm / ft^2>) : float<kg / cm^2> =
            scaleToUser TrayWeight value

        /// <summary>
        /// Converts a second moment of area from inches to the fourth power to
        /// millimetres to the fourth power.
        /// </summary>
        let quarticInchesToQuarticMillimetres (value: float<inch^4>) : float<mm^4> =
            scaleToUser Inertia value

        /// <summary>
        /// Passes an acceleration load factor through unchanged: both sides of
        /// the set express it in multiples of standard gravity.
        /// </summary>
        let gLoad (value: float<gLoad>) : float<gLoad> = scaleToUser GLoad value

        /// <summary>
        /// Converts a wind load from pounds-force per square foot to kilopascals.
        /// </summary>
        let windLoadToKilopascals (value: float<lbf / ft^2>) : float<kPa> =
            scaleToUser WindLoad value

        /// <summary>
        /// Converts a volume from cubic inches to litres.
        /// </summary>
        let cubicInchesToLitres (value: float<inch^3>) : float<L> = scaleToUser Volume value

    /// <summary>
    /// Converts values back from the user (metric) side of the set to the
    /// system (imperial) side, dividing by the same constant <c>Convert</c>
    /// multiplies by. A user interface that lets an operator edit the metric
    /// value needs this direction to hand the domain something it can consume.
    /// </summary>
    module Invert =

        /// <summary>
        /// Converts an element length or an elevation from millimetres to feet.
        /// </summary>
        let millimetresToFeet (value: float<mm>) : float<ft> = scaleToSystem ElementLength value

        /// <summary>
        /// Converts a diameter or a wall thickness from millimetres to inches.
        /// </summary>
        let millimetresToInches (value: float<mm>) : float<inch> = scaleToSystem Diameter value

        /// <summary>
        /// Converts a force from newtons to pounds-force.
        /// </summary>
        let newtonsToPoundsForce (value: float<N>) : float<lbf> = scaleToSystem Force value

        /// <summary>
        /// Converts a dynamic mass from kilograms to pounds-mass.
        /// </summary>
        let kilogramsToPoundsMass (value: float<kg>) : float<lbm> = scaleToSystem MassDynamics value

        /// <summary>
        /// Converts an area from square millimetres to square inches.
        /// </summary>
        let squareMillimetresToSquareInches (value: float<mm^2>) : float<inch^2> =
            scaleToSystem Area value

        /// <summary>
        /// Converts a moment from newton-millimetres to foot-pounds.
        /// </summary>
        let newtonMillimetresToFootPounds (value: float<N * mm>) : float<ft * lbf> =
            scaleToSystem Moments value

        /// <summary>
        /// Converts a stress from megapascals to pounds per square inch.
        /// </summary>
        let megapascalsToStress (value: float<MPa>) : float<psi> = scaleToSystem Stress value

        /// <summary>
        /// Converts an elastic modulus from megapascals to pounds per square inch.
        /// </summary>
        let megapascalsToElasticModulus (value: float<MPa>) : float<psi> =
            scaleToSystem ElasticModulus value

        /// <summary>
        /// Converts a pressure from megapascals to psi, keeping the gauge
        /// reference the set declares on the system side.
        /// </summary>
        let megapascalsToPressure (value: float<MPa>) : float<psi> = scaleToSystem Pressure value

        /// <summary>
        /// Converts a temperature <em>difference</em> from Celsius degrees to
        /// Fahrenheit degrees.
        /// </summary>
        let celsiusIntervalToFahrenheit (value: float<degCdiff>) : float<degFdiff> =
            scaleToSystem TemperatureScale value

        /// <summary>
        /// Converts an absolute temperature from degrees Celsius to degrees
        /// Fahrenheit, restoring the 32 degree offset the forward conversion
        /// removes.
        /// </summary>
        let celsiusToFahrenheit (value: float<degC>) : float<degF> =
            (float value / constantOf TemperatureScale + 32.0) * 1.0<degF>

        /// <summary>
        /// Converts a metal density from kilograms per cubic centimetre to
        /// pounds per cubic inch.
        /// </summary>
        let kilogramsPerCubicCentimetreToMetalDensity
            (value: float<kg / cm^3>)
            : float<lbm / inch^3> =
            scaleToSystem MetalDensity value

        /// <summary>
        /// Converts an insulation density from kilograms per cubic centimetre
        /// to pounds per cubic foot.
        /// </summary>
        let kilogramsPerCubicCentimetreToInsulationDensity
            (value: float<kg / cm^3>)
            : float<lbm / ft^3> =
            scaleToSystem InsulationDensity value

        /// <summary>
        /// Converts a fluid density from kilograms per cubic centimetre to
        /// pounds per cubic foot.
        /// </summary>
        let kilogramsPerCubicCentimetreToFluidDensity
            (value: float<kg / cm^3>)
            : float<lbm / ft^3> =
            scaleToSystem FluidDensity value

        /// <summary>
        /// Converts a wind speed from kilometres per hour to miles per hour.
        /// </summary>
        let kilometresPerHourToMilesPerHour (value: float<km / hr>) : float<mi / hr> =
            scaleToSystem WindSpeed value

        /// <summary>
        /// Converts a tray weight from kilograms per square centimetre to
        /// pounds per square foot.
        /// </summary>
        let kilogramsPerSquareCentimetreToTrayWeight (value: float<kg / cm^2>) : float<lbm / ft^2> =
            scaleToSystem TrayWeight value

        /// <summary>
        /// Converts a second moment of area from millimetres to the fourth
        /// power to inches to the fourth power.
        /// </summary>
        let quarticMillimetresToQuarticInches (value: float<mm^4>) : float<inch^4> =
            scaleToSystem Inertia value

        /// <summary>
        /// Passes an acceleration load factor through unchanged.
        /// </summary>
        let gLoad (value: float<gLoad>) : float<gLoad> = scaleToSystem GLoad value

        /// <summary>
        /// Converts a wind load from kilopascals to pounds-force per square foot.
        /// </summary>
        let kilopascalsToWindLoad (value: float<kPa>) : float<lbf / ft^2> =
            scaleToSystem WindLoad value

        /// <summary>
        /// Converts a volume from litres to cubic inches.
        /// </summary>
        let litresToCubicInches (value: float<L>) : float<inch^3> = scaleToSystem Volume value
