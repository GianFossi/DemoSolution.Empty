namespace DemoSolution.Empty.Tests

open DemoSolution.Empty.Domain
open Xunit

/// <summary>
/// Covers the SI_ASME_Unicode units set: table completeness, the typed
/// converters, and how far the set's own constants sit from the analytical
/// conversion factors.
/// </summary>
module UnitSetTests =

    /// <summary>
    /// Every quantity of the set must appear exactly once in the table.
    /// </summary>
    [<Fact>]
    let ``table declares each quantity exactly once`` () =
        let quantities = UnitSet.table |> List.map (fun row -> row.Quantity)

        Assert.Equal(21, List.length quantities)
        Assert.Equal(21, quantities |> List.distinct |> List.length)

    /// <summary>
    /// A units set with a non-positive multiplier would silently zero or flip
    /// every converted value, so guard the whole table at once.
    /// </summary>
    [<Fact>]
    let ``every constant is strictly positive`` () =
        Assert.All(UnitSet.table, fun row -> Assert.True(row.Constant > 0.0, row.Name))

    /// <summary>
    /// Verifies the typed converters against the constants they are built on.
    /// </summary>
    [<Fact>]
    let ``typed converters apply the declared constants`` () =
        let close (expected: float) (actual: float) =
            Assert.True(
                abs (actual - expected) < 1e-9,
                sprintf "expected %f, got %f" expected actual
            )

        // 3047.99988, not 3048: the set's foot constant is 304.799988.
        close 3047.99988 (Units.toFloat (UnitSet.Convert.feetToMillimetres 10.0<ft>))
        close 254.0 (Units.toFloat (UnitSet.Convert.inchesToMillimetres 10.0<inch>))
        close 44.48 (Units.toFloat (UnitSet.Convert.poundsForceToNewtons 10.0<lbf>))
        close 4.536 (Units.toFloat (UnitSet.Convert.poundsMassToKilograms 10.0<lbm>))

        close
            645.159973
            (Units.toFloat (UnitSet.Convert.squareInchesToSquareMillimetres 1.0<inch^2>))

        close
            1356.300049
            (Units.toFloat (UnitSet.Convert.footPoundsToNewtonMillimetres 1.0<ft * lbf>))

        close 6.895 (Units.toFloat (UnitSet.Convert.stressToMegapascals 1000.0<psi>))
        close 16.093 (Units.toFloat (UnitSet.Convert.milesPerHourToKilometresPerHour 10.0<mi / hr>))

        close
            416231.0
            (Units.toFloat (UnitSet.Convert.quarticInchesToQuarticMillimetres 1.0<inch^4>))

        close 0.47879 (Units.toFloat (UnitSet.Convert.windLoadToKilopascals 10.0<lbf / ft^2>))
        close 0.1639 (Units.toFloat (UnitSet.Convert.cubicInchesToLitres 10.0<inch^3>))

    /// <summary>
    /// The set carries only a scale factor for temperature. An interval keeps
    /// that behaviour; an absolute temperature must also lose the 32 degree
    /// offset, otherwise every reading is wrong by roughly 18 degrees. The two
    /// take different measures, so the compiler refuses to swap them.
    /// </summary>
    [<Fact>]
    let ``temperature distinguishes an interval from an absolute reading`` () =
        let interval =
            Units.toFloat (UnitSet.Convert.fahrenheitIntervalToCelsius 90.0<degFdiff>)

        let absolute = Units.toFloat (UnitSet.Convert.fahrenheitToCelsius 212.0<degF>)

        Assert.True(abs (interval - 50.004) < 1e-9)
        // 212 degF is the boiling point of water: 100 degC within the set's precision.
        Assert.True(abs (absolute - 100.0) < 0.05, sprintf "212 degF converted to %f degC" absolute)

    /// <summary>
    /// Audits the set against the exact definitions. The set rounds its
    /// constants, so a deviation is expected; the worst row sits at 0.12
    /// percent, and anything past 0.2 percent would be a transcription error
    /// rather than rounding.
    /// </summary>
    [<Fact>]
    let ``constants agree with the analytical factors`` () =
        Assert.All(
            UnitSet.table,
            fun row ->
                let deviation = abs (UnitSet.relativeDeviation row.Quantity)

                Assert.True(
                    deviation < 2e-3,
                    sprintf
                        "%s deviates from the exact factor by %.4f%%"
                        row.Name
                        (deviation * 100.0)
                )
        )

    /// <summary>
    /// Pins the rows whose rounding is worth knowing about, so a future edit
    /// of the table cannot quietly change how accurate they are. The two
    /// density rows keep only two significant digits and are the least
    /// accurate of the set; the moment constant is the only one that does not
    /// round its exact factor at all.
    /// </summary>
    [<Fact>]
    let ``known rounding of the least accurate rows is unchanged`` () =
        let inBand low high (value: float) name =
            Assert.True(
                value > low && value < high,
                sprintf "%s deviates by %.5f%%" name (value * 100.0)
            )

        // 1356.300049 against an exact 1355.81795: high by 0.036 percent.
        inBand 3.5e-4 3.6e-4 (UnitSet.relativeDeviation Moments) "Moments"

        // 0.000016 kg/cm^3 truncates 1.6018e-5: low by 0.115 percent.
        inBand -1.2e-3 -1.1e-3 (UnitSet.relativeDeviation InsulationDensity) "Insulation Density"

        // 0.000488 kgs/cm^2 truncates 4.88243e-4: low by 0.050 percent.
        inBand -5.1e-4 -4.9e-4 (UnitSet.relativeDeviation TrayWeight) "Tray Weight"

        Assert.Equal(UnitSet.constantOf InsulationDensity, UnitSet.constantOf FluidDensity)

    /// <summary>
    /// Stress, pressure and elastic modulus share one psi to MPa constant, and
    /// element length and elevation share one foot to millimetre constant.
    /// Keeping them equal is what makes the set internally consistent.
    /// </summary>
    [<Fact>]
    let ``rows that share a unit pair share their constant`` () =
        Assert.Equal(UnitSet.constantOf Stress, UnitSet.constantOf Pressure)
        Assert.Equal(UnitSet.constantOf Stress, UnitSet.constantOf ElasticModulus)
        Assert.Equal(UnitSet.constantOf ElementLength, UnitSet.constantOf Elevation)
        Assert.Equal(UnitSet.constantOf Diameter, UnitSet.constantOf WallThickness)
