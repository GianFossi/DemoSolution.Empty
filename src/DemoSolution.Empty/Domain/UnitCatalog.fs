namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Reflection

/// <summary>
/// A family of units that convert among themselves.
/// <para>
/// These are the process quantities the presentation catalogue does not carry.
/// <c>NumericInput.Core.UnitRegistry</c> is a closed static table with no
/// registration API, and of the quantities this solution needs it only knows
/// frequency, thermal conductivity and power. Everything else is declared here,
/// in the domain, where it belongs anyway.
/// </para>
/// <para>
/// Access is qualified so a family never collides with the
/// <c>SystemQuantity</c> case of the same name.
/// </para>
/// </summary>
[<RequireQualifiedAccess>]
type QuantityFamily =
    /// A temperature *difference*. Not the same family as a reading: an
    /// interval is purely multiplicative, a reading is affine.
    | TemperatureInterval
    | SpecificHeat
    | SpecificEnthalpy
    | SpecificEntropy
    | DynamicViscosity
    | KinematicViscosity
    | ThermalDiffusivity
    | Frequency
    /// Momentum flux, the rho-v-squared of exchanger practice, kg/(m*s^2).
    | MomentumFlux
    | MassFlow
    | VolumetricFlow
    | ThermalConductivity
    | FilmCoefficient
    | FoulingResistance
    | HeatTransferRate

/// <summary>
/// One unit of the catalogue. Every unit converts to its family's base unit by
/// a single multiplication: <c>baseValue = value * Factor</c>.
/// <para>
/// None of these families is affine, so no offset is needed. That includes
/// temperature interval, which is exactly why an interval is kept apart from a
/// reading: one kelvin and one degree Celsius are the same interval, while a
/// reading in kelvin and the same reading in Celsius differ by 273.15.
/// </para>
/// </summary>
type CatalogUnit =
    {
        /// The family this unit belongs to.
        Family: QuantityFamily
        /// Symbol shown to the operator.
        Symbol: string
        /// Written-out name.
        Name: string
        /// Multiplier from this unit to the family's base unit.
        Factor: float
    }

/// <summary>
/// The solution's own catalogue of process units.
/// <para>
/// Every factor is derived from the same handful of exact or defined constants
/// declared at the top, rather than transcribed as a decimal, so a reader can
/// check any row against its definition instead of trusting a magic number.
/// </para>
/// </summary>
module UnitCatalog =

    // -----------------------------------------------------------------------
    // Base constants. Every factor below is built from these.
    // -----------------------------------------------------------------------

    /// Pound-mass in kilograms, by definition.
    let private lb = 0.45359237

    /// Foot in metres, by definition.
    let private ft = 0.3048

    /// Square foot in square metres.
    let private ft2 = ft * ft

    /// Cubic foot in cubic metres.
    let private ft3 = ft * ft * ft

    /// Seconds in an hour.
    let private hour = 3600.0

    /// <summary>
    /// The International Table BTU, in joules. Process work uses the IT BTU,
    /// not the thermochemical one; the two differ by about 0.07 percent.
    /// </summary>
    let private btu = 1055.05585262

    /// <summary>
    /// The International Table kilocalorie, in joules. This is the kcal behind
    /// the familiar 1.163 W/(m*K), and it is not the 4184 J thermochemical
    /// kilocalorie the presentation catalogue uses for food energy.
    /// </summary>
    let private kcal = 4186.8

    /// <summary>
    /// One degree Fahrenheit or Rankine, as an interval, in kelvin. This is
    /// the whole of the Fahrenheit-to-Celsius relationship for a difference:
    /// no offset takes part.
    /// </summary>
    let private degFInterval = 5.0 / 9.0

    /// US liquid gallon in cubic metres.
    let private usGallon = 3.785411784e-3

    // -----------------------------------------------------------------------
    // The catalogue.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Every unit, grouped by family. The first unit of each family is its base
    /// unit and always has a factor of one.
    /// </summary>
    let table: CatalogUnit list =
        let unit family symbol name factor =
            { Family = family
              Symbol = symbol
              Name = name
              Factor = factor }

        [
          // --- Temperature interval, base K -----------------------------
          // One kelvin and one degree Celsius are the same interval, so both
          // carry a factor of one. Only a *reading* differs between the two.
          unit QuantityFamily.TemperatureInterval "K" "Kelvin" 1.0
          unit QuantityFamily.TemperatureInterval "deltaC" "Degree Celsius" 1.0
          unit QuantityFamily.TemperatureInterval "deltaF" "Degree Fahrenheit" degFInterval
          unit QuantityFamily.TemperatureInterval "deltaR" "Degree Rankine" degFInterval

          // --- Specific heat, base J/(kg*K) ------------------------------
          unit QuantityFamily.SpecificHeat "J/(kg*K)" "Joule per kilogram kelvin" 1.0
          unit QuantityFamily.SpecificHeat "kJ/(kg*K)" "Kilojoule per kilogram kelvin" 1.0e3
          unit QuantityFamily.SpecificHeat "J/(g*C)" "Joule per gram degree Celsius" 1.0e3
          unit
              QuantityFamily.SpecificHeat
              "kcal/(kg*C)"
              "Kilocalorie per kilogram degree Celsius"
              kcal
          unit QuantityFamily.SpecificHeat "cal/(g*C)" "Calorie per gram degree Celsius" kcal
          unit
              QuantityFamily.SpecificHeat
              "BTU/(lb*F)"
              "BTU per pound degree Fahrenheit"
              (btu / (lb * degFInterval))

          // --- Specific enthalpy, base J/kg ------------------------------
          unit QuantityFamily.SpecificEnthalpy "J/kg" "Joule per kilogram" 1.0
          unit QuantityFamily.SpecificEnthalpy "kJ/kg" "Kilojoule per kilogram" 1.0e3
          unit QuantityFamily.SpecificEnthalpy "MJ/kg" "Megajoule per kilogram" 1.0e6
          unit QuantityFamily.SpecificEnthalpy "kcal/kg" "Kilocalorie per kilogram" kcal
          unit QuantityFamily.SpecificEnthalpy "cal/g" "Calorie per gram" kcal
          unit QuantityFamily.SpecificEnthalpy "BTU/lb" "BTU per pound" (btu / lb)

          // --- Specific entropy, base J/(kg*K) ---------------------------
          // Dimensionally the same as specific heat, kept as its own family so
          // a control cannot offer to read an entropy as a heat capacity.
          unit QuantityFamily.SpecificEntropy "J/(kg*K)" "Joule per kilogram kelvin" 1.0
          unit QuantityFamily.SpecificEntropy "kJ/(kg*K)" "Kilojoule per kilogram kelvin" 1.0e3
          unit
              QuantityFamily.SpecificEntropy
              "kcal/(kg*C)"
              "Kilocalorie per kilogram degree Celsius"
              kcal
          unit
              QuantityFamily.SpecificEntropy
              "BTU/(lb*F)"
              "BTU per pound degree Fahrenheit"
              (btu / (lb * degFInterval))

          // --- Dynamic viscosity, base Pa*s ------------------------------
          unit QuantityFamily.DynamicViscosity "Pa*s" "Pascal second" 1.0
          unit QuantityFamily.DynamicViscosity "mPa*s" "Millipascal second" 1.0e-3
          unit QuantityFamily.DynamicViscosity "cP" "Centipoise" 1.0e-3
          unit QuantityFamily.DynamicViscosity "P" "Poise" 0.1
          unit QuantityFamily.DynamicViscosity "kg/(m*s)" "Kilogram per metre second" 1.0
          unit QuantityFamily.DynamicViscosity "lb/(ft*h)" "Pound per foot hour" (lb / (ft * hour))
          unit QuantityFamily.DynamicViscosity "lb/(ft*s)" "Pound per foot second" (lb / ft)

          // --- Kinematic viscosity, base m^2/s ---------------------------
          unit QuantityFamily.KinematicViscosity "m2/s" "Square metre per second" 1.0
          unit QuantityFamily.KinematicViscosity "mm2/s" "Square millimetre per second" 1.0e-6
          unit QuantityFamily.KinematicViscosity "cSt" "Centistokes" 1.0e-6
          unit QuantityFamily.KinematicViscosity "St" "Stokes" 1.0e-4
          unit QuantityFamily.KinematicViscosity "ft2/s" "Square foot per second" ft2
          unit QuantityFamily.KinematicViscosity "ft2/h" "Square foot per hour" (ft2 / hour)

          // --- Thermal diffusivity, base m^2/s ---------------------------
          unit QuantityFamily.ThermalDiffusivity "m2/s" "Square metre per second" 1.0
          unit QuantityFamily.ThermalDiffusivity "mm2/s" "Square millimetre per second" 1.0e-6
          unit QuantityFamily.ThermalDiffusivity "cm2/s" "Square centimetre per second" 1.0e-4
          unit QuantityFamily.ThermalDiffusivity "m2/h" "Square metre per hour" (1.0 / hour)
          unit QuantityFamily.ThermalDiffusivity "ft2/s" "Square foot per second" ft2
          unit QuantityFamily.ThermalDiffusivity "ft2/h" "Square foot per hour" (ft2 / hour)

          // --- Frequency, base Hz ----------------------------------------
          unit QuantityFamily.Frequency "Hz" "Hertz" 1.0
          unit QuantityFamily.Frequency "cpm" "Cycles per minute" (1.0 / 60.0)
          unit QuantityFamily.Frequency "rpm" "Revolutions per minute" (1.0 / 60.0)
          unit QuantityFamily.Frequency "rad/s" "Radian per second" (1.0 / (2.0 * System.Math.PI))
          unit QuantityFamily.Frequency "kHz" "Kilohertz" 1.0e3

          // --- Momentum flux (rho-v-squared), base Pa --------------------
          // kg/(m*s^2) is dimensionally a pressure, which is why the same
          // number can be read in Pa or in kPa.
          unit QuantityFamily.MomentumFlux "kg/(m*s2)" "Kilogram per metre second squared" 1.0
          unit QuantityFamily.MomentumFlux "Pa" "Pascal" 1.0
          unit QuantityFamily.MomentumFlux "kPa" "Kilopascal" 1.0e3
          unit QuantityFamily.MomentumFlux "bar" "Bar" 1.0e5
          unit QuantityFamily.MomentumFlux "psi" "Pound per square inch" 6894.757293168
          unit QuantityFamily.MomentumFlux "lb/(ft*s2)" "Pound per foot second squared" (lb / ft)

          // --- Mass flow, base kg/s --------------------------------------
          unit QuantityFamily.MassFlow "kg/s" "Kilogram per second" 1.0
          unit QuantityFamily.MassFlow "kg/h" "Kilogram per hour" (1.0 / hour)
          unit QuantityFamily.MassFlow "g/s" "Gram per second" 1.0e-3
          unit QuantityFamily.MassFlow "t/h" "Tonne per hour" (1.0e3 / hour)
          unit QuantityFamily.MassFlow "lb/s" "Pound per second" lb
          unit QuantityFamily.MassFlow "lb/h" "Pound per hour" (lb / hour)

          // --- Volumetric flow, base m^3/s -------------------------------
          unit QuantityFamily.VolumetricFlow "m3/s" "Cubic metre per second" 1.0
          unit QuantityFamily.VolumetricFlow "m3/h" "Cubic metre per hour" (1.0 / hour)
          unit QuantityFamily.VolumetricFlow "L/s" "Litre per second" 1.0e-3
          unit QuantityFamily.VolumetricFlow "L/min" "Litre per minute" (1.0e-3 / 60.0)
          unit QuantityFamily.VolumetricFlow "ft3/s" "Cubic foot per second" ft3
          unit QuantityFamily.VolumetricFlow "ft3/h" "Cubic foot per hour" (ft3 / hour)
          unit QuantityFamily.VolumetricFlow "gpm" "US gallon per minute" (usGallon / 60.0)

          // --- Thermal conductivity, base W/(m*K) ------------------------
          unit QuantityFamily.ThermalConductivity "W/(m*K)" "Watt per metre kelvin" 1.0
          unit QuantityFamily.ThermalConductivity "kW/(m*K)" "Kilowatt per metre kelvin" 1.0e3
          unit
              QuantityFamily.ThermalConductivity
              "kcal/(h*m*C)"
              "Kilocalorie per hour metre degree Celsius"
              (kcal / hour)
          unit
              QuantityFamily.ThermalConductivity
              "cal/(s*cm*C)"
              "Calorie per second centimetre degree Celsius"
              (kcal / 10.0)
          unit
              QuantityFamily.ThermalConductivity
              "BTU/(h*ft*F)"
              "BTU per hour foot degree Fahrenheit"
              (btu / (hour * ft * degFInterval))

          // --- Film coefficient, base W/(m^2*K) --------------------------
          unit QuantityFamily.FilmCoefficient "W/(m2*K)" "Watt per square metre kelvin" 1.0
          unit QuantityFamily.FilmCoefficient "kW/(m2*K)" "Kilowatt per square metre kelvin" 1.0e3
          unit
              QuantityFamily.FilmCoefficient
              "kcal/(h*m2*C)"
              "Kilocalorie per hour square metre degree Celsius"
              (kcal / hour)
          unit
              QuantityFamily.FilmCoefficient
              "cal/(s*cm2*C)"
              "Calorie per second square centimetre degree Celsius"
              (kcal * 10.0)
          unit
              QuantityFamily.FilmCoefficient
              "BTU/(h*ft2*F)"
              "BTU per hour square foot degree Fahrenheit"
              (btu / (hour * ft2 * degFInterval))

          // --- Fouling resistance, base m^2*K/W --------------------------
          // The reciprocal of a film coefficient, so each factor here is the
          // reciprocal of the matching one above.
          unit QuantityFamily.FoulingResistance "m2*K/W" "Square metre kelvin per watt" 1.0
          unit QuantityFamily.FoulingResistance "m2*C/W" "Square metre degree Celsius per watt" 1.0
          unit
              QuantityFamily.FoulingResistance
              "h*m2*C/kcal"
              "Hour square metre degree Celsius per kilocalorie"
              (hour / kcal)
          unit
              QuantityFamily.FoulingResistance
              "h*ft2*F/BTU"
              "Hour square foot degree Fahrenheit per BTU"
              (hour * ft2 * degFInterval / btu)

          // --- Heat transfer rate, base W --------------------------------
          unit QuantityFamily.HeatTransferRate "W" "Watt" 1.0
          unit QuantityFamily.HeatTransferRate "kW" "Kilowatt" 1.0e3
          unit QuantityFamily.HeatTransferRate "MW" "Megawatt" 1.0e6
          unit QuantityFamily.HeatTransferRate "kcal/h" "Kilocalorie per hour" (kcal / hour)
          unit QuantityFamily.HeatTransferRate "BTU/h" "BTU per hour" (btu / hour)
          unit QuantityFamily.HeatTransferRate "MMBTU/h" "Million BTU per hour" (1.0e6 * btu / hour) ]

    /// <summary>
    /// Every family, in declaration order, derived from the union itself.
    /// </summary>
    let families: QuantityFamily list =
        FSharpType.GetUnionCases typeof<QuantityFamily>
        |> Array.map (fun case -> FSharpValue.MakeUnion(case, [||]) :?> QuantityFamily)
        |> Array.toList

    /// <summary>
    /// The catalogue grouped by family, built once and validated as it is
    /// built. Every family must carry units, no family may repeat a symbol, and
    /// the first unit of each family must be its base unit: a family whose base
    /// factor is not one would silently rescale every conversion through it.
    /// </summary>
    let private byFamily: Map<QuantityFamily, CatalogUnit list> =
        let grouped = table |> List.groupBy (fun unit -> unit.Family) |> Map.ofList

        match families |> List.filter (fun family -> not (Map.containsKey family grouped)) with
        | [] -> ()
        | missing -> failwithf "The unit catalogue declares no unit for %A." missing

        grouped
        |> Map.iter (fun family units ->
            let symbols = units |> List.map (fun unit -> unit.Symbol)

            if List.length symbols <> List.length (List.distinct symbols) then
                failwithf "The unit catalogue repeats a symbol within %A." family

            match units with
            | first :: _ when first.Factor = 1.0 -> ()
            | first :: _ ->
                failwithf
                    "%A starts with %s, whose factor is %g and not 1."
                    family
                    first.Symbol
                    first.Factor
            | [] -> failwithf "The unit catalogue declares no unit for %A." family)

        grouped

    /// <summary>
    /// The units of a family, base unit first.
    /// </summary>
    let unitsOf (family: QuantityFamily) : CatalogUnit list = byFamily[family]

    /// <summary>
    /// The base unit of a family, the one every factor is expressed against.
    /// </summary>
    let baseUnitOf (family: QuantityFamily) : CatalogUnit = List.head (unitsOf family)

    /// <summary>
    /// Finds a unit by symbol within a family. Symbols are only unique inside
    /// a family: J/(kg*K) names both a specific heat and a specific entropy,
    /// and the two must not convert into each other.
    /// </summary>
    let tryFind (family: QuantityFamily) (symbol: string) : CatalogUnit option =
        unitsOf family
        |> List.tryFind (fun unit ->
            System.String.Equals(unit.Symbol, symbol, System.StringComparison.OrdinalIgnoreCase))

    /// <summary>
    /// Converts a value between two units of one family. Returns <c>None</c>
    /// when either symbol is unknown to the family, so a caller cannot convert
    /// through a unit that does not belong to it.
    /// </summary>
    let tryConvert
        (family: QuantityFamily)
        (value: float)
        (fromSymbol: string)
        (toSymbol: string)
        : float option =
        match tryFind family fromSymbol, tryFind family toSymbol with
        | Some source, Some target ->
            // Through the base unit, which is what every factor is relative to.
            Some(value * source.Factor / target.Factor)
        | _ -> None
