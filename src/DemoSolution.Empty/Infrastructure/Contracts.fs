namespace DemoSolution.Empty.Infrastructure

open DemoSolution.Empty.Domain

/// <summary>
/// Represents the raw JSON input contract used at the I/O boundary.
/// Numeric values stay unitless here and become typed only when entering the domain.
/// </summary>
[<CLIMutable>]
type InputDto =
    { Name: string
      MassFlowKgPerS: float
      SpecificHeatJPerKgK: float
      InletTemperatureK: float
      OutletTemperatureK: float }

/// <summary>
/// Represents the JSON report written by the application shell.
/// It can describe either a successful run or a validation failure.
/// </summary>
[<CLIMutable>]
type RunReportDto =
    { IsSuccess: bool
      Summary: string
      DutyW: float
      DeltaTemperatureK: float
      Errors: string array }

/// <summary>
/// Converts raw transport contracts into typed domain values and back.
/// Keep these adapters small so the pure domain remains independent from JSON shape.
/// </summary>
module Contracts =

    /// <summary>
    /// Converts a raw DTO into a typed domain input using SI Units of Measure.
    /// </summary>
    let toDomainInput (dto: InputDto) : DomainInput =
        // Apply unit constructors only once at the external boundary.
        { Name = dto.Name
          MassFlow = Units.kilogramsPerSecond dto.MassFlowKgPerS
          SpecificHeat = Units.joulesPerKilogramKelvin dto.SpecificHeatJPerKgK
          InletTemperature = Units.kelvin dto.InletTemperatureK
          OutletTemperature = Units.kelvin dto.OutletTemperatureK }

    /// <summary>
    /// Converts a successful domain result into a serializable report.
    /// </summary>
    let ofSuccess (result: DomainResult) : RunReportDto =
        // Flatten measured values only when crossing the persistence boundary.
        { IsSuccess = true
          Summary = result.Summary
          DutyW = Units.toFloat result.Duty
          DeltaTemperatureK = Units.toFloat result.DeltaTemperature
          Errors = [||] }

    /// <summary>
    /// Converts domain validation errors into a serializable failure report.
    /// </summary>
    let ofFailure (errors: DomainError list) : RunReportDto =
        // Preserve every error so callers can fix all invalid fields in one pass.
        { IsSuccess = false
          Summary = "Input validation failed."
          DutyW = 0.0
          DeltaTemperatureK = 0.0
          Errors = errors |> List.map (fun error -> error.Message) |> List.toArray }
