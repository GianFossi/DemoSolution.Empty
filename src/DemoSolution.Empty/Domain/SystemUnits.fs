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
    // --- Process quantities ----------------------------------------------
    | SpecificEnthalpy
    | SpecificEntropy
    | DynamicViscosity
    | KinematicViscosity
    | ThermalDiffusivity
    | NaturalFrequency
    | MomentumFlux
    | VolumetricFlowRate
    | ThermalConductivity
    | FilmCoefficient
    | FoulingResistance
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
/// Where the alternative units of a quantity come from.
/// </summary>
type UnitSource =
    /// <summary>
    /// From the presentation catalogue, named by its <c>PhysicsFamily</c> case.
    /// The input control then offers its own unit picker and parses a unit
    /// typed after the number. Named as a string so the domain keeps no
    /// reference to the presentation library.
    /// </summary>
    | Presentation of family: string
    /// <summary>
    /// From the solution's own catalogue, for the process quantities the
    /// presentation catalogue does not carry.
    /// </summary>
    | Catalog of family: QuantityFamily

/// <summary>
/// Declares the unit each <c>SystemQuantity</c> is stored in, and where its
/// alternatives come from. A test asserts every row resolves, so a typo here
/// fails the build rather than the user interface.
/// </summary>
type SystemUnit =
    {
        /// The quantity this row declares the unit of.
        Quantity: SystemQuantity
        /// Label an operator reads next to the field.
        Description: string
        /// <summary>
        /// Unit symbol the value is stored in. For a <c>Presentation</c> row
        /// it is a key the presentation catalogue accepts, kept ASCII so the
        /// lookup never depends on source-file encoding. For a <c>Catalog</c>
        /// row it is the symbol as this solution's catalogue spells it.
        /// </summary>
        Symbol: string
        /// Where the alternative units come from.
        Source: UnitSource
        /// Decimals the user interface shows by default.
        DecimalPlaces: int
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
    /// The declaration, one row per quantity. Every quantity is stored in its
    /// SI unit; the alternatives exist for the operator, not for the domain.
    /// </summary>
    let table: SystemUnit list =
        [
          // --- Thermal pipeline ------------------------------------------
          { Quantity = MassFlowRate
            Description = "Mass flow"
            Symbol = "kg/s"
            Source = Catalog QuantityFamily.MassFlow
            DecimalPlaces = 3 }
          { Quantity = SpecificHeatCapacity
            Description = "Specific heat"
            Symbol = "J/(kg*K)"
            Source = Catalog QuantityFamily.SpecificHeat
            DecimalPlaces = 1 }
          { Quantity = AbsoluteTemperature
            Description = "Temperature"
            Symbol = "K"
            // A reading is affine: converting it to Celsius subtracts 273.15.
            Source = Presentation "Temperature"
            DecimalPlaces = 2 }
          { Quantity = TemperatureDifference
            Description = "Temperature difference"
            Symbol = "K"
            // A difference is *not* the same family as a reading. One kelvin
            // and one degree Celsius are the same interval, so the conversion
            // between them is the identity and no offset takes part. Sending
            // this through the presentation Temperature family would subtract
            // 273.15 from a difference, which is why it has its own family.
            Source = Catalog QuantityFamily.TemperatureInterval
            DecimalPlaces = 2 }
          { Quantity = ThermalDuty
            Description = "Thermal duty"
            Symbol = "W"
            // The heat-transfer-rate family, which adds kcal/h and MMBTU/h to
            // the watts and BTU/h the presentation catalogue already knows.
            Source = Catalog QuantityFamily.HeatTransferRate
            DecimalPlaces = 3 }
          // --- Process quantities -----------------------------------------
          { Quantity = SpecificEnthalpy
            Description = "Specific enthalpy"
            Symbol = "J/kg"
            Source = Catalog QuantityFamily.SpecificEnthalpy
            DecimalPlaces = 1 }
          { Quantity = SpecificEntropy
            Description = "Specific entropy"
            Symbol = "J/(kg*K)"
            Source = Catalog QuantityFamily.SpecificEntropy
            DecimalPlaces = 2 }
          { Quantity = DynamicViscosity
            Description = "Dynamic viscosity"
            Symbol = "Pa*s"
            Source = Catalog QuantityFamily.DynamicViscosity
            DecimalPlaces = 6 }
          { Quantity = KinematicViscosity
            Description = "Kinematic viscosity"
            Symbol = "m2/s"
            Source = Catalog QuantityFamily.KinematicViscosity
            DecimalPlaces = 8 }
          { Quantity = ThermalDiffusivity
            Description = "Thermal diffusivity"
            Symbol = "m2/s"
            Source = Catalog QuantityFamily.ThermalDiffusivity
            DecimalPlaces = 9 }
          { Quantity = NaturalFrequency
            Description = "Natural frequency"
            Symbol = "Hz"
            Source = Catalog QuantityFamily.Frequency
            DecimalPlaces = 3 }
          { Quantity = MomentumFlux
            Description = "Rho-v-squared"
            Symbol = "kg/(m*s2)"
            Source = Catalog QuantityFamily.MomentumFlux
            DecimalPlaces = 1 }
          { Quantity = VolumetricFlowRate
            Description = "Volumetric flow"
            Symbol = "m3/s"
            Source = Catalog QuantityFamily.VolumetricFlow
            DecimalPlaces = 6 }
          { Quantity = ThermalConductivity
            Description = "Thermal conductivity"
            Symbol = "W/(m*K)"
            Source = Catalog QuantityFamily.ThermalConductivity
            DecimalPlaces = 4 }
          { Quantity = FilmCoefficient
            Description = "Film coefficient"
            Symbol = "W/(m2*K)"
            Source = Catalog QuantityFamily.FilmCoefficient
            DecimalPlaces = 2 }
          { Quantity = FoulingResistance
            Description = "Fouling resistance"
            Symbol = "m2*K/W"
            Source = Catalog QuantityFamily.FoulingResistance
            DecimalPlaces = 6 }
          // --- Metric side of the SI_ASME_Unicode set ---------------------
          { Quantity = Length
            Description = "Length"
            Symbol = "mm"
            Source = Presentation "Length"
            DecimalPlaces = 2 }
          { Quantity = ForceLoad
            Description = "Force"
            Symbol = "N"
            Source = Presentation "Force"
            DecimalPlaces = 2 }
          { Quantity = MassLoad
            Description = "Mass"
            Symbol = "kg"
            Source = Presentation "Mass"
            DecimalPlaces = 3 }
          { Quantity = SurfaceArea
            Description = "Area"
            Symbol = "mm2"
            Source = Presentation "Area"
            DecimalPlaces = 1 }
          { Quantity = BendingMoment
            Description = "Moment"
            Symbol = "N*mm"
            Source = Presentation "Moment"
            DecimalPlaces = 1 }
          { Quantity = NormalStress
            Description = "Stress"
            // The "_s" suffix is what selects the Stress family. Every plain
            // pressure symbol resolves to Pressure, because the catalogue keeps
            // the first alias it sees and Pressure is declared first.
            Symbol = "MPa_s"
            Source = Presentation "Stress"
            DecimalPlaces = 2 }
          { Quantity = GaugePressure
            Description = "Pressure"
            Symbol = "MPa"
            Source = Presentation "Pressure"
            DecimalPlaces = 4 }
          { Quantity = YoungModulus
            Description = "Elastic modulus"
            Symbol = "MPa_s"
            Source = Presentation "Stress"
            DecimalPlaces = 0 }
          { Quantity = MassDensity
            Description = "Density"
            // The set's own kg/cm^3 is not a registered unit; kg/m^3 is the
            // nearest SI member of the family and carries the same dimension.
            Symbol = "kg/m3"
            Source = Presentation "VolumeDensity"
            DecimalPlaces = 1 }
          { Quantity = ArealDensity
            Description = "Areal density"
            // Same reasoning as MassDensity: kg/cm^2 is not registered.
            Symbol = "kg/m2"
            Source = Presentation "SurfaceDensity"
            DecimalPlaces = 2 }
          { Quantity = AirSpeed
            Description = "Wind speed"
            Symbol = "km/h"
            Source = Presentation "Velocity"
            DecimalPlaces = 1 }
          { Quantity = SecondMomentOfArea
            Description = "Second moment of area"
            Symbol = "mm4"
            Source = Presentation "SecondMomentOfArea"
            DecimalPlaces = 0 }
          { Quantity = AccelerationFactor
            Description = "Acceleration factor"
            Symbol = "g0"
            Source = Presentation "Acceleration"
            DecimalPlaces = 3 }
          { Quantity = DistributedLoad
            Description = "Wind load"
            Symbol = "kPa"
            Source = Presentation "Pressure"
            DecimalPlaces = 4 }
          { Quantity = CapacityVolume
            Description = "Volume"
            Symbol = "L"
            Source = Presentation "Volume"
            DecimalPlaces = 3 } ]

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
    /// an undeclared quantity fails here and not at the first conversion. A
    /// catalogue-backed row is checked against the catalogue at the same time.
    /// </summary>
    let private byQuantity: Map<SystemQuantity, SystemUnit> =
        let map = table |> List.map (fun row -> row.Quantity, row) |> Map.ofList

        if List.length table <> Map.count map then
            failwithf "The %s system of units declares the same quantity twice." Name

        match quantities |> List.filter (fun quantity -> not (Map.containsKey quantity map)) with
        | [] -> ()
        | missing -> failwithf "The %s system of units declares no unit for %A." Name missing

        for row in table do
            match row.Source with
            | Catalog family when (UnitCatalog.tryFind family row.Symbol) |> Option.isNone ->
                failwithf
                    "%s is stored in '%s', which %A does not declare."
                    row.Description
                    row.Symbol
                    family
            | _ -> ()

        map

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
