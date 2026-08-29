namespace DemoSolution.Empty.Domain

open Microsoft.FSharp.Data.UnitSystems.SI.UnitSymbols

/// <summary>
/// Represents the validated input consumed by the pure domain pipeline.
/// Every numeric quantity uses explicit SI Units of Measure.
/// </summary>
type DomainInput =
    { Name: string
      MassFlow: float<kg / s>
      SpecificHeat: float<J / (kg * K)>
      InletTemperature: float<K>
      OutletTemperature: float<K> }

/// <summary>
/// Represents the first pure intermediate state of the pipeline.
/// Keep intermediate contracts explicit so later refactors stay traceable.
/// </summary>
type StepAResult =
    { NormalizedName: string
      MassFlow: float<kg / s>
      SpecificHeat: float<J / (kg * K)>
      DeltaTemperature: float<K> }

/// <summary>
/// Represents the second pure intermediate state of the pipeline.
/// </summary>
type StepBResult =
    { NormalizedName: string
      DeltaTemperature: float<K>
      Duty: float<J / s> }

/// <summary>
/// Represents the final output of the pure domain pipeline.
/// </summary>
type DomainResult =
    { Summary: string
      DeltaTemperature: float<K>
      Duty: float<J / s> }

/// <summary>
/// Represents a validation error produced before the calculation proceeds.
/// The shell layer can serialize the message, but the domain owns the meaning.
/// </summary>
type DomainError =
    | EmptyName
    | NonPositiveMassFlow of float<kg / s>
    | NonPositiveSpecificHeat of float<J / (kg * K)>
    | OutletTemperatureAboveInlet of inlet: float<K> * outlet: float<K>

    member this.Message =
        match this with
        | EmptyName -> "Input name must contain at least one non-whitespace character."
        | NonPositiveMassFlow value ->
            $"Mass flow must be strictly positive. Received {Units.toFloat value:F3} kg/s."
        | NonPositiveSpecificHeat value ->
            $"Specific heat must be strictly positive. Received {Units.toFloat value:F3} J/(kg*K)."
        | OutletTemperatureAboveInlet(inlet, outlet) ->
            $"Outlet temperature must be lower than or equal to inlet temperature. Received inlet {Units.toFloat inlet:F3} K and outlet {Units.toFloat outlet:F3} K."
