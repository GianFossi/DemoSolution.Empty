namespace DemoSolution.Empty.Tests

open DemoSolution.Empty.Domain
open DemoSolution.Empty.Infrastructure
open NumericInput.Core
open Xunit

/// <summary>
/// Covers the solution's system of units and the bridge that resolves it
/// against the unit catalogue the C# user interface uses. These tests are what
/// turns a wrong unit name into a build failure instead of a wrong number on
/// screen, because nothing else checks the two spellings agree.
/// </summary>
module SystemUnitTests =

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
    /// Every unit the solution declares as convertible must exist in the
    /// catalogue and sit in the family the declaration names. This is the check
    /// that catches a symbol the catalogue does not know: the set's own labels
    /// ("mm^4", "ltr", "kg/cm^3") all fail it, which is why the declaration
    /// uses catalogue keys instead.
    /// </summary>
    [<Fact>]
    let ``every convertible unit resolves in the catalogue with its declared family`` () =
        let convertible = SystemUnits.table |> List.filter (fun row -> row.IsConvertible)

        Assert.NotEmpty convertible

        Assert.All(
            convertible,
            fun row ->
                match UnitInterop.tryGetUnit row.Symbol with
                | None ->
                    Assert.Fail(
                        sprintf "%s: the catalogue has no unit '%s'." row.Description row.Symbol
                    )
                | Some definition ->
                    let declaredFamily =
                        match UnitInterop.tryGetFamily row.Family with
                        | Some family -> family
                        | None ->
                            failwithf "%s: '%s' is not a physics family." row.Description row.Family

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
    /// A temperature difference is stored in kelvin, and kelvin is a
    /// temperature unit, so nothing stops a user interface from offering to
    /// show it in Celsius. Doing so would subtract 273.15 from a difference.
    /// The declaration therefore marks the quantity as not convertible, and
    /// this test pins that decision so it cannot be relaxed by accident.
    /// </summary>
    [<Fact>]
    let ``a temperature difference is never offered a conversion`` () =
        let declared = SystemUnits.unitOf TemperatureDifference
        let metadata = UnitInterop.metadataOf TemperatureDifference

        Assert.False declared.IsConvertible
        Assert.False metadata.IsConvertible
        Assert.Equal(PhysicsFamily.Unknown, metadata.Family)
        Assert.Empty(UnitInterop.unitsFor TemperatureDifference)

        // An absolute reading, by contrast, is safe to convert.
        Assert.True((UnitInterop.metadataOf AbsoluteTemperature).IsConvertible)
        Assert.NotEmpty(UnitInterop.unitsFor AbsoluteTemperature)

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
    /// Converts one system unit through the catalogue and compares the result
    /// against the constant the set declares. This reaches the same factor by a
    /// completely different route, so a wrong symbol in the bindings shows up
    /// here as a large deviation rather than as a wrong number in the user
    /// interface. The bound matches the one the analytical audit uses: the set
    /// rounds its constants, and the worst row is the density pair at 0.11 per
    /// cent.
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
        let close (expected: float) (actual: float) name =
            Assert.True(
                abs (actual - expected) < 1e-9,
                sprintf "%s: expected %f, got %f" name expected actual
            )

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
            60.0
            (Units.toFloat (
                UnitSet.Invert.kilometresPerHourToMilesPerHour (
                    UnitSet.Convert.milesPerHourToKilometresPerHour 60.0<mi / hr>
                )
            ))
            "wind speed"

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
        let original = 212.0<degF>

        let restored =
            UnitSet.Invert.celsiusToFahrenheit (UnitSet.Convert.fahrenheitToCelsius original)

        Assert.True(abs (Units.toFloat restored - 212.0) < 1e-9)

        // An interval keeps the scale factor alone, in both directions.
        let interval = 90.0<degFdiff>

        let restoredInterval =
            UnitSet.Invert.celsiusIntervalToFahrenheit (
                UnitSet.Convert.fahrenheitIntervalToCelsius interval
            )

        Assert.True(abs (Units.toFloat restoredInterval - 90.0) < 1e-9)

    /// <summary>
    /// Converting a value out of its system unit and back must be lossless, so
    /// a value an operator edits in their own unit reaches the domain unchanged.
    /// </summary>
    [<Fact>]
    let ``a value converted out of its system unit converts back unchanged`` () =
        match UnitInterop.tryConvertFromSystemUnit AbsoluteTemperature 353.15 "degC" with
        | false, _ -> Assert.Fail "kelvin did not convert to Celsius."
        | true, celsius ->
            Assert.True(abs (celsius - 80.0) < 1e-9, sprintf "353.15 K became %f degC" celsius)

            match UnitInterop.tryConvertToSystemUnit AbsoluteTemperature celsius "degC" with
            | false, _ -> Assert.Fail "Celsius did not convert back to kelvin."
            | true, kelvin -> Assert.True(abs (kelvin - 353.15) < 1e-9)

    /// <summary>
    /// A quantity the catalogue has no family for must refuse a conversion
    /// rather than return a number that happens to parse.
    /// </summary>
    [<Fact>]
    let ``a quantity with no family refuses to convert`` () =
        let converted, _ = UnitInterop.tryConvertFromSystemUnit MassFlowRate 2.5 "kg"
        Assert.False converted

        // A target in the wrong family is refused for a convertible quantity too.
        let mismatched, _ = UnitInterop.tryConvertFromSystemUnit ThermalDuty 1000.0 "mm"
        Assert.False mismatched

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

        Assert.True(
            abs (success.DutyWatt - 418600.0) < 1e-6,
            sprintf "duty was %f W" success.DutyWatt
        )

        Assert.True(abs (success.DeltaTemperatureKelvin - 40.0) < 1e-9)

        // An empty name, a zero mass flow and an outlet above the inlet are
        // three separate failures, and the domain reports all of them at once.
        let failure: ThermalDutyResult = DomainApi.run "" 0.0 4186.0 313.15 353.15

        Assert.False failure.IsSuccess
        Assert.Equal(0.0, failure.DutyWatt)
        Assert.Equal(3, failure.Errors.Length)
