namespace DemoSolution.Empty.Domain

open System
open System.Globalization
open Microsoft.FSharp.Data.UnitSystems.SI.UnitSymbols

/// <summary>
/// Holds the pure/stateless domain pipeline of the demo solution.
/// Every function receives explicit input and returns a new immutable output.
/// </summary>
module Pipeline =

    /// <summary>
    /// Validates domain input before any calculation step is executed.
    /// </summary>
    let validate (input: DomainInput) : Result<DomainInput, DomainError list> =
        let errors =
            [
              // Reject empty identifiers early so later messages stay readable.
              if String.IsNullOrWhiteSpace input.Name then
                  yield EmptyName

              // Keep the first energy-balance factor physically meaningful.
              if input.MassFlow <= 0.0<kg / s> then
                  yield NonPositiveMassFlow input.MassFlow

              // Prevent zero or negative heat capacity from reaching the formula.
              if input.SpecificHeat <= 0.0<J / (kg * K)> then
                  yield NonPositiveSpecificHeat input.SpecificHeat

              // The demo assumes a cooling duty, so outlet cannot exceed inlet.
              if input.OutletTemperature > input.InletTemperature then
                  yield OutletTemperatureAboveInlet(input.InletTemperature, input.OutletTemperature) ]

        if List.isEmpty errors then Ok input else Error errors

    /// <summary>
    /// Builds the first explicit intermediate contract from validated input.
    /// </summary>
    let stepA (input: DomainInput) : StepAResult =
        // Trim boundary noise once so later steps consume a stable identifier.
        let normalizedName = input.Name.Trim()

        // Express the thermal drop explicitly because downstream steps depend on it.
        let deltaTemperature = input.InletTemperature - input.OutletTemperature

        { NormalizedName = normalizedName
          MassFlow = input.MassFlow
          SpecificHeat = input.SpecificHeat
          DeltaTemperature = deltaTemperature }

    /// <summary>
    /// Computes thermal duty from the first intermediate contract.
    /// </summary>
    let stepB (stepAResult: StepAResult) : StepBResult =
        // Apply the SI energy-balance formula with typed quantities only.
        let duty =
            stepAResult.MassFlow * stepAResult.SpecificHeat * stepAResult.DeltaTemperature

        { NormalizedName = stepAResult.NormalizedName
          DeltaTemperature = stepAResult.DeltaTemperature
          Duty = duty }

    /// <summary>
    /// Converts the second intermediate contract into the final domain result.
    /// </summary>
    let finalize (stepBResult: StepBResult) : DomainResult =
        // Keep the final summary as presentation-ready data produced from pure inputs.
        let summary =
            String.Format(
                CultureInfo.InvariantCulture,
                "Thermal duty for {0} = {1:F3} W across {2:F3} K.",
                stepBResult.NormalizedName,
                Units.toFloat stepBResult.Duty,
                Units.toFloat stepBResult.DeltaTemperature
            )

        { Summary = summary
          DeltaTemperature = stepBResult.DeltaTemperature
          Duty = stepBResult.Duty }

    /// <summary>
    /// Runs the whole pure pipeline from validated input to final result.
    /// </summary>
    let run (input: DomainInput) : Result<DomainResult, DomainError list> =
        // Keep orchestration top-down so the macro flow is visible at a glance.
        validate input |> Result.map stepA |> Result.map stepB |> Result.map finalize
