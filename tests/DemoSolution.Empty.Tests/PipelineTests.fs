namespace DemoSolution.Empty.Tests

open DemoSolution.Empty.Domain
open Xunit

/// <summary>
/// Covers the pure pipeline of the demo solution.
/// Tests stay focused on deterministic domain behavior only.
/// </summary>
module PipelineTests =

    /// <summary>
    /// Verifies that the pipeline computes thermal duty with typed SI units.
    /// </summary>
    [<Fact>]
    let ``run computes thermal duty from SI inputs`` () =
        let input =
            { Name = "SampleCase"
              MassFlow = Units.kilogramsPerSecond 2.0
              SpecificHeat = Units.joulesPerKilogramKelvin 1000.0
              InletTemperature = Units.kelvin 450.0
              OutletTemperature = Units.kelvin 400.0 }

        // Run the pure pipeline end-to-end with deterministic numeric inputs.
        let result = Pipeline.run input

        match result with
        | Ok value ->
            Assert.Equal(
                "Thermal duty for SampleCase = 100000.000 W across 50.000 K.",
                value.Summary
            )

            Assert.True(abs (Units.toFloat value.Duty - 100000.0) < 1e-9)
            Assert.True(abs (Units.toFloat value.DeltaTemperature - 50.0) < 1e-9)
        | Error errors -> failwithf "Expected success, but received errors: %A" errors

    /// <summary>
    /// Verifies that invalid thermal direction is rejected before calculation.
    /// </summary>
    [<Fact>]
    let ``run rejects outlet temperature above inlet`` () =
        let input =
            { Name = "InvalidCase"
              MassFlow = Units.kilogramsPerSecond 1.0
              SpecificHeat = Units.joulesPerKilogramKelvin 900.0
              InletTemperature = Units.kelvin 350.0
              OutletTemperature = Units.kelvin 360.0 }

        // The validation stage must stop the pipeline before any duty is computed.
        let result = Pipeline.run input

        match result with
        | Ok _ -> failwith "Expected validation failure, but the run succeeded."
        | Error errors ->
            Assert.Contains(
                errors,
                fun error ->
                    match error with
                    | OutletTemperatureAboveInlet _ -> true
                    | _ -> false
            )
