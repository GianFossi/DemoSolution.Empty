namespace DemoSolution.Empty.Infrastructure

open DemoSolution.Empty.Domain

/// <summary>
/// The outcome of one pipeline run, in a shape a C# caller can consume without
/// knowing anything about F#. Units of measure are erased at run time, so this
/// contract names the unit of every number in its field names, and
/// <c>UnitInterop</c> supplies the matching symbols for display.
/// </summary>
type ThermalDutyResult =
    {
        /// Whether the input passed validation and the calculation ran.
        IsSuccess: bool
        /// Presentation-ready sentence produced by the domain.
        Summary: string
        /// Thermal duty in watts. Zero when the run failed.
        DutyWatt: float
        /// Temperature drop in kelvin. Zero when the run failed.
        DeltaTemperatureKelvin: float
        /// One message per validation failure; empty on success.
        Errors: string array
    }

/// <summary>
/// The calculation surface offered to callers outside F#.
/// <para>
/// A C# view model cannot see F# units of measure: the compiler erases them,
/// so <c>float&lt;kg/s&gt;</c> reaches C# as a bare <c>double</c>. This module
/// is therefore the boundary where raw numbers are given their units back. It
/// takes values expressed in the units <c>Domain.SystemUnits</c> declares,
/// attaches the measures, runs the pure pipeline and flattens the result.
/// </para>
/// </summary>
module DomainApi =

    /// <summary>
    /// Runs the thermal pipeline on values expressed in the solution's system
    /// units: mass flow in kg/s, specific heat in J/(kg*K) and both
    /// temperatures in kelvin.
    /// </summary>
    [<CompiledName("Run")>]
    let run
        (name: string)
        (massFlowKgPerS: float)
        (specificHeatJPerKgK: float)
        (inletTemperatureK: float)
        (outletTemperatureK: float)
        : ThermalDutyResult =
        // Attach the measures once, here, where the numbers cross into F#.
        let input: DomainInput =
            { Name = name
              MassFlow = Units.kilogramsPerSecond massFlowKgPerS
              SpecificHeat = Units.joulesPerKilogramKelvin specificHeatJPerKgK
              InletTemperature = Units.kelvin inletTemperatureK
              OutletTemperature = Units.kelvin outletTemperatureK }

        match Pipeline.run input with
        | Ok result ->
            { IsSuccess = true
              Summary = result.Summary
              DutyWatt = Units.toFloat result.Duty
              DeltaTemperatureKelvin = Units.toFloat result.DeltaTemperature
              Errors = [||] }
        | Error errors ->
            { IsSuccess = false
              Summary = "Input validation failed."
              DutyWatt = 0.0
              DeltaTemperatureKelvin = 0.0
              Errors = errors |> List.map (fun error -> error.Message) |> List.toArray }
