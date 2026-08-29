namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Reflection

/// <summary>
/// Identifies every quantity this solution stores a value for. One case per
/// quantity, independent of any unit: the unit is declared once, in
/// <c>SystemUnits.table</c>.
/// </summary>
type SystemQuantity =
    // --- Quantities the thermal pipeline works with -----------------------
    | MassFlowRate
    | SpecificHeatCapacity
    | AbsoluteTemperature
    | TemperatureDifference
    | ThermalDuty
    // --- Metric side of the SI_ASME_Unicode units set ---------------------
    | Length
    | ForceLoad
    | MassLoad
    | SurfaceArea
    | BendingMoment
    | NormalStress
    | GaugePressure
    | YoungModulus
    | MassDensity
    | ArealDensity
    | AirSpeed
    | SecondMomentOfArea
    | AccelerationFactor
    | DistributedLoad
    | CapacityVolume

/// <summary>
/// Declares the unit each <c>SystemQuantity</c> is stored in.
/// <para>
/// <c>Family</c> and <c>Symbol</c> are plain strings on purpose. The domain
/// must not depend on the presentation library (<c>PRIN-2</c>), so this module
/// names the unit and the physical family, and
/// <c>Infrastructure.UnitInterop</c> is the one place that resolves those names
/// against <c>NumericInput.Core</c>. A test asserts every convertible row
/// resolves, so a typo here fails the build rather than the user interface.
/// </para>
/// </summary>
type SystemUnit =
    {
        /// The quantity this row declares the unit of.
        Quantity: SystemQuantity
        /// Label an operator reads next to the field.
        Description: string
        /// Unit symbol, spelled as a key that
        /// <c>NumericInput.Core.UnitRegistry</c> accepts. Kept ASCII so the
        /// lookup never depends on source-file encoding; the registry supplies
        /// the typeset symbol (mm^2 becomes the squared glyph) for display.
        Symbol: string
        /// Name of the matching <c>NumericInput.Core.PhysicsFamily</c> case.
        Family: string
        /// Decimals the user interface shows by default.
        DecimalPlaces: int
        /// <summary>
        /// Whether the user interface may offer other units for this quantity.
        /// <para>
        /// False means "show the number in this unit and do not convert it",
        /// for one of two reasons: the unit catalogue has no family for the
        /// quantity (mass flow, specific heat), or converting would be wrong
        /// even though a family exists. A temperature <em>difference</em> is
        /// the second case: it is stored in kelvin, and kelvin is a
        /// <c>Temperature</c> unit, but a difference must never pick up the
        /// 273.15 offset that converting a reading to Celsius applies.
        /// </para>
        /// </summary>
        IsConvertible: bool
    }

/// <summary>
/// The system of units of this solution: the single place that says which unit
/// every stored quantity is expressed in. The C# user interface reads this
/// table to pick the default unit of each input and output field, so a value
/// leaving the domain and a value shown on screen cannot disagree.
/// </summary>
module SystemUnits =

    /// <summary>
    /// Name of the unit system this solution stores its values in.
    /// </summary>
    [<Literal>]
    let Name = "SI"

    /// <summary>
    /// The declaration, one row per quantity.
    /// </summary>
    let table: SystemUnit list =
        [
          // --- Thermal pipeline ------------------------------------------
          { Quantity = MassFlowRate
            Description = "Mass flow"
            Symbol = "kg/s"
            // The unit catalogue has no mass-flow family, so the field stays
            // a plain number in kg/s.
            Family = "Unknown"
            DecimalPlaces = 3
            IsConvertible = false }
          { Quantity = SpecificHeatCapacity
            Description = "Specific heat"
            Symbol = "J/(kg*K)"
            // No specific-heat family in the catalogue either.
            Family = "Unknown"
            DecimalPlaces = 1
            IsConvertible = false }
          { Quantity = AbsoluteTemperature
            Description = "Temperature"
            Symbol = "K"
            Family = "Temperature"
            DecimalPlaces = 2
            IsConvertible = true }
          { Quantity = TemperatureDifference
            Description = "Temperature difference"
            Symbol = "K"
            // Deliberately not the Temperature family: a difference converted
            // as if it were a reading would gain the 273.15 offset.
            Family = "Unknown"
            DecimalPlaces = 2
            IsConvertible = false }
          { Quantity = ThermalDuty
            Description = "Thermal duty"
            Symbol = "W"
            Family = "Power"
            DecimalPlaces = 3
            IsConvertible = true }
          // --- Metric side of the SI_ASME_Unicode set ---------------------
          { Quantity = Length
            Description = "Length"
            Symbol = "mm"
            Family = "Length"
            DecimalPlaces = 2
            IsConvertible = true }
          { Quantity = ForceLoad
            Description = "Force"
            Symbol = "N"
            Family = "Force"
            DecimalPlaces = 2
            IsConvertible = true }
          { Quantity = MassLoad
            Description = "Mass"
            Symbol = "kg"
            Family = "Mass"
            DecimalPlaces = 3
            IsConvertible = true }
          { Quantity = SurfaceArea
            Description = "Area"
            Symbol = "mm2"
            Family = "Area"
            DecimalPlaces = 1
            IsConvertible = true }
          { Quantity = BendingMoment
            Description = "Moment"
            Symbol = "N*mm"
            Family = "Moment"
            DecimalPlaces = 1
            IsConvertible = true }
          { Quantity = NormalStress
            Description = "Stress"
            // The "_s" suffix is what selects the Stress family. Every plain
            // pressure symbol resolves to Pressure, because the registry keeps
            // the first alias it sees and Pressure is declared first.
            Symbol = "MPa_s"
            Family = "Stress"
            DecimalPlaces = 2
            IsConvertible = true }
          { Quantity = GaugePressure
            Description = "Pressure"
            Symbol = "MPa"
            Family = "Pressure"
            DecimalPlaces = 4
            IsConvertible = true }
          { Quantity = YoungModulus
            Description = "Elastic modulus"
            Symbol = "MPa_s"
            Family = "Stress"
            DecimalPlaces = 0
            IsConvertible = true }
          { Quantity = MassDensity
            Description = "Density"
            // The set's own kg/cm^3 is not a registered unit; kg/m^3 is the
            // nearest SI member of the family and carries the same dimension.
            Symbol = "kg/m3"
            Family = "VolumeDensity"
            DecimalPlaces = 1
            IsConvertible = true }
          { Quantity = ArealDensity
            Description = "Areal density"
            // Same reasoning as MassDensity: kg/cm^2 is not registered.
            Symbol = "kg/m2"
            Family = "SurfaceDensity"
            DecimalPlaces = 2
            IsConvertible = true }
          { Quantity = AirSpeed
            Description = "Wind speed"
            Symbol = "km/h"
            Family = "Velocity"
            DecimalPlaces = 1
            IsConvertible = true }
          { Quantity = SecondMomentOfArea
            Description = "Second moment of area"
            Symbol = "mm4"
            Family = "SecondMomentOfArea"
            DecimalPlaces = 0
            IsConvertible = true }
          { Quantity = AccelerationFactor
            Description = "Acceleration factor"
            Symbol = "g0"
            Family = "Acceleration"
            DecimalPlaces = 3
            IsConvertible = true }
          { Quantity = DistributedLoad
            Description = "Wind load"
            Symbol = "kPa"
            Family = "Pressure"
            DecimalPlaces = 4
            IsConvertible = true }
          { Quantity = CapacityVolume
            Description = "Volume"
            Symbol = "L"
            Family = "Volume"
            DecimalPlaces = 3
            IsConvertible = true } ]

    /// <summary>
    /// Every case of <c>SystemQuantity</c>, in declaration order.
    /// </summary>
    let quantities: SystemQuantity list =
        FSharpType.GetUnionCases typeof<SystemQuantity>
        |> Array.map (fun case -> FSharpValue.MakeUnion(case, [||]) :?> SystemQuantity)
        |> Array.toList

    /// <summary>
    /// The declaration indexed by quantity, validated while it is built: the
    /// solution must declare exactly one unit for every quantity it stores, so
    /// an undeclared quantity fails here and not at the first conversion.
    /// </summary>
    let private byQuantity: Map<SystemQuantity, SystemUnit> =
        let map = table |> List.map (fun row -> row.Quantity, row) |> Map.ofList

        if List.length table <> Map.count map then
            failwithf "The %s system of units declares the same quantity twice." Name

        match quantities |> List.filter (fun quantity -> not (Map.containsKey quantity map)) with
        | [] -> map
        | missing -> failwithf "The %s system of units declares no unit for %A." Name missing

    /// <summary>
    /// Returns the declared unit of a quantity. Total by construction.
    /// </summary>
    let unitOf (quantity: SystemQuantity) : SystemUnit = byQuantity[quantity]

    /// <summary>
    /// Returns the declared unit of a quantity, or <c>None</c> when it has no
    /// row. Kept for symmetry with <c>UnitSet.tryFind</c>.
    /// </summary>
    let tryFind (quantity: SystemQuantity) : SystemUnit option = Map.tryFind quantity byQuantity

    /// <summary>
    /// Returns the symbol a quantity is stored in.
    /// </summary>
    let symbolOf (quantity: SystemQuantity) : string = (unitOf quantity).Symbol

    /// <summary>
    /// Maps a row of the SI_ASME_Unicode set onto the solution quantity whose
    /// system unit it produces. The set converts an imperial reading into the
    /// metric unit this solution stores, so the set's "user" side and this
    /// module's system unit are the same thing seen from two directions.
    /// </summary>
    let ofSetQuantity (quantity: Quantity) : SystemQuantity =
        match quantity with
        | ElementLength
        | Elevation
        | Diameter
        | WallThickness -> Length
        | Quantity.Force -> ForceLoad
        | MassDynamics -> MassLoad
        | Quantity.Area -> SurfaceArea
        | Moments -> BendingMoment
        | Quantity.Stress -> NormalStress
        | Quantity.Pressure -> GaugePressure
        | ElasticModulus -> YoungModulus
        | MetalDensity
        | InsulationDensity
        | FluidDensity -> MassDensity
        | TrayWeight -> ArealDensity
        | WindSpeed -> AirSpeed
        | Inertia -> SecondMomentOfArea
        | GLoad -> AccelerationFactor
        | WindLoad -> DistributedLoad
        | Quantity.Volume -> CapacityVolume
        | TemperatureScale -> AbsoluteTemperature
