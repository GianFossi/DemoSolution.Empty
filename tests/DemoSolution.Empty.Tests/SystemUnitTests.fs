namespace DemoSolution.Empty.Tests

open DemoSolution.Empty.Domain
open DemoSolution.Empty.Infrastructure
open NumericInput.Core
open Xunit

/// <summary>
/// Covers the solution's system of units, its own catalogue of process units,
/// and the bridge that resolves both for the C# user interface. These tests
/// are what turns a wrong unit name or a wrong factor into a build failure
/// instead of a wrong number on screen.
/// </summary>
module SystemUnitTests =

    /// Compares two values relative to their size, so a factor of 1e-6 and one
    /// of 1e6 are held to the same standard.
    let private close (expected: float) (actual: float) (what: string) =
        let tolerance = max 1e-12 (abs expected * 1e-9)

        Assert.True(
            abs (actual - expected) <= tolerance,
            sprintf "%s: expected %.12g, got %.12g" what expected actual
        )

    // -----------------------------------------------------------------------
    // The declaration
    // -----------------------------------------------------------------------

    /// <summary>
    /// The solution must declare exactly one unit for every quantity it stores.
    /// </summary>
    [<Fact>]
    let ``every quantity declares exactly one system unit`` () =
        let declared = SystemUnits.table |> List.map (fun row -> row.Quantity)

        Assert.Equal(List.length SystemUnits.quantities, List.length declared)
        Assert.Equal(List.length declared, declared |> List.distinct |> List.length)

        // unitOf is total by construction; calling it proves the map built.
        Assert.All(SystemUnits.quantities, fun quantity -> SystemUnits.unitOf quantity |> ignore)

    /// <summary>
    /// Every row backed by the presentation catalogue must resolve there, and
    /// land in the family it declares. This catches a symbol the catalogue does
    /// not know: the units set's own labels ("mm^4", "ltr", "kg/cm^3") all fail
    /// it, which is why the declaration uses catalogue keys instead.
    /// </summary>
    [<Fact>]
    let ``every presentation row resolves with its declared family`` () =
        let presentation =
            SystemUnits.table
            |> List.choose (fun row ->
                match row.Source with
                | Presentation family -> Some(row, family)
                | Catalog _ -> None)

        Assert.NotEmpty presentation

        Assert.All(
            presentation,
            fun (row, family) ->
                match UnitInterop.tryGetUnit row.Symbol with
                | None ->
                    Assert.Fail(
                        sprintf "%s: the catalogue has no unit '%s'." row.Description row.Symbol
                    )
                | Some definition ->
                    let declaredFamily =
                        match UnitInterop.tryGetFamily family with
                        | Some resolved -> resolved
                        | None ->
                            failwithf "%s: '%s' is not a physics family." row.Description family

                    Assert.True(
                        definition.Family = declaredFamily,
                        sprintf
                            "%s: '%s' resolves to %A but the solution declares %A."
                            row.Description
                            row.Symbol
                            definition.Family
                            declaredFamily
                    )
        )

    /// <summary>
    /// Every row backed by this solution's catalogue must name a unit that
    /// family actually declares.
    /// </summary>
    [<Fact>]
    let ``every catalogue row names a unit of its family`` () =
        let catalogue =
            SystemUnits.table
            |> List.choose (fun row ->
                match row.Source with
                | Catalog family -> Some(row, family)
                | Presentation _ -> None)

        Assert.NotEmpty catalogue

        Assert.All(
            catalogue,
            fun (row, family) ->
                Assert.True(
                    (UnitCatalog.tryFind family row.Symbol) |> Option.isSome,
                    sprintf
                        "%s is stored in '%s', which %A does not declare."
                        row.Description
                        row.Symbol
                        family
                )
        )

    // -----------------------------------------------------------------------
    // Temperature: a difference is not a reading
    // -----------------------------------------------------------------------

    /// <summary>
    /// A temperature <em>difference</em> is the same number in kelvin and in
    /// degrees Celsius: the two scales share a degree, and only their origins
    /// differ. Converting it to Fahrenheit is the 9/5 ratio alone, with no
    /// offset anywhere. This is why a difference has its own family rather
    /// than borrowing the one a reading uses.
    /// </summary>
    [<Fact>]
    let ``a temperature difference is the same in kelvin and celsius`` () =
        let convert value target =
            match UnitCatalog.tryConvert QuantityFamily.TemperatureInterval value "K" target with
            | Some converted -> converted
            | None -> failwithf "the interval family declares no '%s'." target

        close 40.0 (convert 40.0 "deltaC") "40 K as a difference in degrees Celsius"
        close 72.0 (convert 40.0 "deltaF") "40 K as a difference in degrees Fahrenheit"
        close 72.0 (convert 40.0 "deltaR") "40 K as a difference in degrees Rankine"

        // And back again.
        match UnitCatalog.tryConvert QuantityFamily.TemperatureInterval 72.0 "deltaF" "K" with
        | Some kelvin -> close 40.0 kelvin "72 degF difference back to kelvin"
        | None -> Assert.Fail "the interval family refused a known unit."

    /// <summary>
    /// A reading, by contrast, is affine. 313.15 K is 40 degrees Celsius, not
    /// 313.15, and it is the presentation catalogue that applies the offset.
    /// Running a difference through this path is what the separate family
    /// exists to prevent, and the gap below is exactly the 273.15 at stake.
    /// </summary>
    [<Fact>]
    let ``a temperature reading carries the offset a difference does not`` () =
        let reading = UnitInterop.tryConvertFromSystemUnit AbsoluteTemperature 313.15 "degC"
        Assert.True(reading.Success, "kelvin did not convert to Celsius.")
        close 40.0 reading.Value "313.15 K as a reading in degrees Celsius"

        // The same number, read as a difference, keeps its value. The two
        // answers differ by the offset, which is the whole point.
        let difference =
            UnitInterop.tryConvertFromSystemUnit TemperatureDifference 313.15 "deltaC"

        Assert.True(difference.Success, "a temperature difference refused degrees Celsius.")
        close 313.15 difference.Value "313.15 K as a difference in degrees Celsius"
        close 273.15 (difference.Value - reading.Value) "the gap between a difference and a reading"

    /// <summary>
    /// The input control must not be handed a physics family for a difference:
    /// it would recognise kelvin as a temperature and offer to convert it as a
    /// reading. The field still converts, through this solution's catalogue.
    /// </summary>
    [<Fact>]
    let ``a temperature difference converts without the control's family`` () =
        let metadata = UnitInterop.metadataOf TemperatureDifference

        Assert.Equal(PhysicsFamily.Unknown, metadata.Family)
        Assert.False metadata.UsesPresentationCatalogue
        Assert.True metadata.IsConvertible
        Assert.NotEmpty(UnitInterop.unitsFor TemperatureDifference)

        // A reading does use the control's own family and picker.
        let reading = UnitInterop.metadataOf AbsoluteTemperature
        Assert.Equal(PhysicsFamily.Temperature, reading.Family)
        Assert.True reading.UsesPresentationCatalogue

    // -----------------------------------------------------------------------
    // The catalogue of process units
    // -----------------------------------------------------------------------

    /// <summary>
    /// Every family must carry units, lead with its base unit, and not repeat a
    /// symbol. A family whose first factor is not one would rescale every
    /// conversion that passes through it.
    /// </summary>
    [<Fact>]
    let ``every family leads with a base unit and repeats no symbol`` () =
        Assert.NotEmpty UnitCatalog.families

        Assert.All(
            UnitCatalog.families,
            fun family ->
                let units = UnitCatalog.unitsOf family
                Assert.NotEmpty units

                let baseUnit = UnitCatalog.baseUnitOf family
                Assert.Equal(1.0, baseUnit.Factor)

                let symbols = units |> List.map (fun unit -> unit.Symbol)
                Assert.Equal(List.length symbols, symbols |> List.distinct |> List.length)

                // A non-positive factor would zero or flip every value.
                Assert.All(units, fun unit -> Assert.True(unit.Factor > 0.0, unit.Symbol))
        )

    /// <summary>
    /// Pins each family against a published conversion, so a mistyped constant
    /// cannot pass. The values are the standard ones for process work, and the
    /// factors in the catalogue are built from exact definitions rather than
    /// transcribed, so these agree to full precision.
    /// </summary>
    [<Fact>]
    let ``catalogue factors agree with the published conversions`` () =
        let convert family value fromSymbol toSymbol what =
            match UnitCatalog.tryConvert family value fromSymbol toSymbol with
            | Some converted -> converted
            | None -> failwithf "%s: '%s' or '%s' is not in %A." what fromSymbol toSymbol family

        // Specific heat and entropy: 1 BTU/(lb*F) is 4186.8 J/(kg*K) exactly.
        close
            4186.8
            (convert QuantityFamily.SpecificHeat 1.0 "BTU/(lb*F)" "J/(kg*K)" "specific heat")
            "specific heat"

        close
            4186.8
            (convert QuantityFamily.SpecificEntropy 1.0 "BTU/(lb*F)" "J/(kg*K)" "specific entropy")
            "specific entropy"

        // Specific enthalpy: 1 BTU/lb is 2326 J/kg exactly.
        close
            2326.0
            (convert QuantityFamily.SpecificEnthalpy 1.0 "BTU/lb" "J/kg" "enthalpy")
            "specific enthalpy"

        // Viscosity, dynamic and kinematic.
        close
            1.0e-3
            (convert QuantityFamily.DynamicViscosity 1.0 "cP" "Pa*s" "viscosity")
            "centipoise"

        close
            1.0e-6
            (convert QuantityFamily.KinematicViscosity 1.0 "cSt" "m2/s" "viscosity")
            "centistokes"

        // Thermal diffusivity: 1 ft^2/h is 2.58064e-5 m^2/s exactly.
        close
            2.58064e-5
            (convert QuantityFamily.ThermalDiffusivity 1.0 "ft2/h" "m2/s" "diffusivity")
            "square foot per hour"

        // Frequency: 60 rpm is 1 Hz.
        close 1.0 (convert QuantityFamily.Frequency 60.0 "rpm" "Hz" "frequency") "sixty rpm"

        // Momentum flux: rho-v-squared is dimensionally a pressure.
        close
            1.488163944
            (convert QuantityFamily.MomentumFlux 1.0 "lb/(ft*s2)" "kg/(m*s2)" "rho-v-squared")
            "pound per foot second squared"

        // Flow, mass and volumetric.
        close
            1.0
            (convert QuantityFamily.MassFlow 3600.0 "kg/h" "kg/s" "mass flow")
            "one tonne per hour in kg/s"

        close
            6.30901964e-5
            (convert QuantityFamily.VolumetricFlow 1.0 "gpm" "m3/s" "volumetric flow")
            "US gallon per minute"

        // Thermal conductivity: the familiar 1.163 and 1.730735.
        close
            1.163
            (convert QuantityFamily.ThermalConductivity 1.0 "kcal/(h*m*C)" "W/(m*K)" "conductivity")
            "kilocalorie per hour metre"

        close
            1.730734666
            (convert QuantityFamily.ThermalConductivity 1.0 "BTU/(h*ft*F)" "W/(m*K)" "conductivity")
            "BTU per hour foot"

        // Film coefficient and its reciprocal, fouling resistance.
        close
            5.678263341
            (convert
                QuantityFamily.FilmCoefficient
                1.0
                "BTU/(h*ft2*F)"
                "W/(m2*K)"
                "film coefficient")
            "BTU per hour square foot"

        close
            0.1761101838
            (convert QuantityFamily.FoulingResistance 1.0 "h*ft2*F/BTU" "m2*K/W" "fouling")
            "hour square foot per BTU"

        // Heat transfer rate.
        close
            293071.0702
            (convert QuantityFamily.HeatTransferRate 1.0 "MMBTU/h" "W" "heat rate")
            "million BTU per hour"

        close
            1.163
            (convert QuantityFamily.HeatTransferRate 1.0 "kcal/h" "W" "heat rate")
            "kilocalorie per hour"

    /// <summary>
    /// Fouling resistance is the reciprocal of a film coefficient, so the two
    /// imperial factors must multiply to one. Deriving both from the same
    /// constants is what makes that hold.
    /// </summary>
    [<Fact>]
    let ``fouling resistance is the reciprocal of a film coefficient`` () =
        let coefficient =
            (UnitCatalog.tryFind QuantityFamily.FilmCoefficient "BTU/(h*ft2*F)").Value

        let resistance =
            (UnitCatalog.tryFind QuantityFamily.FoulingResistance "h*ft2*F/BTU").Value

        close 1.0 (coefficient.Factor * resistance.Factor) "the product of the two imperial factors"

    /// <summary>
    /// A symbol belongs to a family, not to the catalogue as a whole.
    /// "J/(kg*K)" names both a specific heat and a specific entropy, and
    /// "BTU/lb" names neither, so asking one family for another's unit has to
    /// be refused rather than silently answered.
    /// </summary>
    [<Fact>]
    let ``a symbol from another family is refused`` () =
        Assert.True(
            (UnitCatalog.tryConvert QuantityFamily.SpecificHeat 1.0 "BTU/lb" "J/(kg*K)")
            |> Option.isNone
        )

        Assert.True(
            (UnitCatalog.tryConvert QuantityFamily.MassFlow 1.0 "m3/h" "kg/s")
            |> Option.isNone
        )

        // The same symbol in two families is fine, and stays independent.
        Assert.True((UnitCatalog.tryFind QuantityFamily.SpecificHeat "J/(kg*K)") |> Option.isSome)

        Assert.True(
            (UnitCatalog.tryFind QuantityFamily.SpecificEntropy "J/(kg*K)") |> Option.isSome
        )

    // -----------------------------------------------------------------------
    // The bridge
    // -----------------------------------------------------------------------

    /// <summary>
    /// Whichever catalogue a quantity draws on, every unit it offers must
    /// convert out of the stored unit and back without drift. This walks every
    /// quantity and every unit of every family in one pass.
    /// </summary>
    [<Fact>]
    let ``every offered unit round trips through the stored unit`` () =
        Assert.All(
            SystemUnits.quantities,
            fun quantity ->
                let options = UnitInterop.unitsFor quantity
                Assert.NotEmpty options

                // The stored unit leads the list, so a picker opens on it. It
                // is shown by its display symbol, which for a stress is "MPa"
                // even though the key that selects it is "MPa_s".
                Assert.Equal((UnitInterop.metadataOf quantity).Symbol, options[0].Display)

                for option in options do
                    let out = UnitInterop.tryConvertFromSystemUnit quantity 12.5 option.Symbol

                    Assert.True(
                        out.Success,
                        sprintf "%A refused its own unit '%s'." quantity option.Symbol
                    )

                    let back = UnitInterop.tryConvertToSystemUnit quantity out.Value option.Symbol

                    Assert.True(
                        back.Success,
                        sprintf "%A could not read '%s' back." quantity option.Symbol
                    )

                    close 12.5 back.Value (sprintf "%A through '%s'" quantity option.Symbol)
        )

    /// <summary>
    /// A presentation unit is only offered when some alias looks it back up.
    /// The alias map is case-insensitive and keeps the first alias it sees, so
    /// a few units are shadowed by an earlier one and cannot be named at all.
    /// This pins the three that matter here, so the day the catalogue fixes
    /// them the test says so rather than the list quietly growing.
    /// </summary>
    [<Fact>]
    let ``a unit no alias can name is not offered`` () =
        // "MPa" always resolves to the pressure, so the stress of the same
        // name is reachable only through its "_s" alias.
        let stress =
            UnitInterop.unitsFor NormalStress |> Seq.find (fun u -> u.Display = "MPa")

        Assert.Equal("MPa_s", stress.Symbol)

        // "kn" is taken by "kN", kilonewton, but the knot answers to "kt".
        let knot = UnitInterop.unitsFor AirSpeed |> Seq.find (fun u -> u.Display = "kn")
        Assert.Equal("kt", knot.Symbol)

        // The galileo has only "Gal", which "gal", the US gallon, already
        // claims. Nothing names it, so it is left out of the list.
        Assert.DoesNotContain(
            UnitInterop.unitsFor AccelerationFactor,
            fun (u: UnitOption) -> u.Display = "Gal"
        )

    /// <summary>
    /// Every quantity the user asked to be able to enter must be declared, and
    /// must offer more than the one unit it is stored in.
    /// </summary>
    [<Fact>]
    let ``the process quantities each offer alternative units`` () =
        let required =
            [ SpecificHeatCapacity
              SpecificEnthalpy
              SpecificEntropy
              DynamicViscosity
              KinematicViscosity
              ThermalDiffusivity
              NaturalFrequency
              MomentumFlux
              MassFlowRate
              VolumetricFlowRate
              ThermalConductivity
              FilmCoefficient
              FoulingResistance
              ThermalDuty ]

        Assert.All(
            required,
            fun quantity ->
                let metadata = UnitInterop.metadataOf quantity

                Assert.True(
                    metadata.IsConvertible,
                    sprintf "%A offers no alternative unit." quantity
                )

                Assert.True(
                    (UnitInterop.unitsFor quantity).Count > 1,
                    sprintf "%A lists only one unit." quantity
                )
        )

    // -----------------------------------------------------------------------
    // The SI_ASME_Unicode set
    // -----------------------------------------------------------------------

    /// <summary>
    /// Each binding must name one row of the set exactly once, so the audit
    /// below cannot silently skip a quantity.
    /// </summary>
    [<Fact>]
    let ``the set bindings cover every row exactly once`` () =
        let bound = UnitInterop.setBindings |> List.map (fun binding -> binding.Quantity)

        Assert.Equal(List.length UnitSet.quantities, List.length bound)
        Assert.Equal(List.length bound, bound |> List.distinct |> List.length)

    /// <summary>
    /// Converts one system unit through the presentation catalogue and compares
    /// the result against the constant the set declares. This reaches the same
    /// factor by a completely different route, so a wrong symbol in the
    /// bindings shows up here as a large deviation rather than as a wrong
    /// number in the user interface. The bound matches the analytical audit:
    /// the set rounds its constants, and the worst row is the density pair at
    /// 0.11 per cent.
    /// </summary>
    [<Fact>]
    let ``the catalogue confirms the constants of the set`` () =
        let factorBased =
            UnitInterop.setBindings |> List.filter (fun binding -> binding.IsFactorBased)

        // Only the temperature row needs an offset, so everything else is here.
        Assert.Equal(List.length UnitSet.quantities - 1, List.length factorBased)

        Assert.All(
            factorBased,
            fun binding ->
                match UnitInterop.tryCatalogueDeviation binding with
                | None ->
                    Assert.Fail(
                        sprintf
                            "%A: '%s' or '%s' did not resolve to one family."
                            binding.Quantity
                            binding.SystemSymbol
                            binding.UserSymbol
                    )
                | Some deviation ->
                    Assert.True(
                        abs deviation < 2e-3,
                        sprintf
                            "%A deviates from the catalogue by %.4f%%"
                            binding.Quantity
                            (deviation * 100.0)
                    )
        )

    /// <summary>
    /// The temperature row carries an offset, so a single multiplier cannot
    /// describe it and the audit has to skip it rather than report a false
    /// agreement.
    /// </summary>
    [<Fact>]
    let ``the temperature row is excluded from the factor audit`` () =
        let binding =
            UnitInterop.setBindings
            |> List.find (fun binding -> binding.Quantity = TemperatureScale)

        Assert.False binding.IsFactorBased
        Assert.True(Option.isNone (UnitInterop.tryCatalogueFactor binding))

    /// <summary>
    /// Converting to the user side and back must return the original value.
    /// The forward direction alone was all the set offered before, which left a
    /// user interface no way to hand an edited metric value back to the domain.
    /// </summary>
    [<Fact>]
    let ``converting to the user unit and back returns the original value`` () =
        close
            10.0
            (Units.toFloat (
                UnitSet.Invert.millimetresToFeet (UnitSet.Convert.feetToMillimetres 10.0<ft>)
            ))
            "length"

        close
            3.5
            (Units.toFloat (
                UnitSet.Invert.millimetresToInches (UnitSet.Convert.inchesToMillimetres 3.5<inch>)
            ))
            "diameter"

        close
            250.0
            (Units.toFloat (
                UnitSet.Invert.newtonsToPoundsForce (
                    UnitSet.Convert.poundsForceToNewtons 250.0<lbf>
                )
            ))
            "force"

        close
            12.0
            (Units.toFloat (
                UnitSet.Invert.megapascalsToStress (UnitSet.Convert.stressToMegapascals 12.0<psi>)
            ))
            "stress"

        close
            4.0
            (Units.toFloat (
                UnitSet.Invert.litresToCubicInches (UnitSet.Convert.cubicInchesToLitres 4.0<inch^3>)
            ))
            "volume"

    /// <summary>
    /// The absolute temperature round trip has to restore the 32 degree offset,
    /// not just divide by the scale factor.
    /// </summary>
    [<Fact>]
    let ``the absolute temperature round trip restores the offset`` () =
        let restored =
            UnitSet.Invert.celsiusToFahrenheit (UnitSet.Convert.fahrenheitToCelsius 212.0<degF>)

        close 212.0 (Units.toFloat restored) "a reading"

        // An interval keeps the scale factor alone, in both directions.
        let restoredInterval =
            UnitSet.Invert.celsiusIntervalToFahrenheit (
                UnitSet.Convert.fahrenheitIntervalToCelsius 90.0<degFdiff>
            )

        close 90.0 (Units.toFloat restoredInterval) "an interval"

    // -----------------------------------------------------------------------
    // The facade
    // -----------------------------------------------------------------------

    /// <summary>
    /// The facade the C# user interface calls must return the duty in watts and
    /// surface the domain's own validation messages.
    /// </summary>
    [<Fact>]
    let ``the facade computes a duty and reports validation failures`` () =
        // 2.5 kg/s * 4186 J/(kg*K) * 40 K = 418600 W. The annotation picks
        // ThermalDutyResult over RunReportDto, which shares three field names.
        let success: ThermalDutyResult =
            DomainApi.run "Feed cooler" 2.5 4186.0 353.15 313.15

        Assert.True success.IsSuccess
        Assert.Empty success.Errors
        close 418600.0 success.DutyWatt "duty"
        close 40.0 success.DeltaTemperatureKelvin "temperature drop"

        // That drop is 40 degrees Celsius too, because it is a difference.
        let asCelsius =
            UnitInterop.tryConvertFromSystemUnit
                TemperatureDifference
                success.DeltaTemperatureKelvin
                "deltaC"

        Assert.True(asCelsius.Success, "the drop refused degrees Celsius.")
        close 40.0 asCelsius.Value "the drop in degrees Celsius"

        // An empty name, a zero mass flow and an outlet above the inlet are
        // three separate failures, and the domain reports all of them at once.
        let failure: ThermalDutyResult = DomainApi.run "" 0.0 4186.0 313.15 353.15

        Assert.False failure.IsSuccess
        Assert.Equal(0.0, failure.DutyWatt)
        Assert.Equal(3, failure.Errors.Length)
