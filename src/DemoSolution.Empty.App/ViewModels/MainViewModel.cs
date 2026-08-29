using System.Collections.ObjectModel;
using System.Windows.Input;
using DemoSolution.Empty.App.Mvvm;
using DemoSolution.Empty.Domain;
using DemoSolution.Empty.Infrastructure;

namespace DemoSolution.Empty.App.ViewModels;

/// <summary>
/// Drives the single window: it holds the inputs, calls the F# pipeline and
/// exposes the outcome.
/// <para>
/// Every numeric property stores its value in the unit
/// <c>Domain.SystemUnits</c> declares for that quantity, and the matching
/// <see cref="UnitFieldMetadata"/> is what the view binds its label, symbol,
/// physics family and decimals to. An operator may switch a field to any other
/// unit of the same family; the control converts back before the value reaches
/// this class, so the domain is only ever handed system units.
/// </para>
/// </summary>
public sealed class MainViewModel : ObservableObject
{
    public MainViewModel()
    {
        CalculateCommand = new RelayCommand(Calculate);
    }

    // ── Unit metadata, read from the domain's system of units ───────────────

    /// <summary>Every quantity the solution stores, with its system unit.</summary>
    public IReadOnlyList<UnitFieldMetadata> UnitCatalogue { get; } = UnitInterop.AllMetadata();

    public UnitFieldMetadata MassFlowUnit { get; } =
        UnitInterop.MetadataOf(SystemQuantity.MassFlowRate);

    public UnitFieldMetadata SpecificHeatUnit { get; } =
        UnitInterop.MetadataOf(SystemQuantity.SpecificHeatCapacity);

    public UnitFieldMetadata TemperatureUnit { get; } =
        UnitInterop.MetadataOf(SystemQuantity.AbsoluteTemperature);

    public UnitFieldMetadata DeltaTemperatureUnit { get; } =
        UnitInterop.MetadataOf(SystemQuantity.TemperatureDifference);

    public UnitFieldMetadata DutyUnit { get; } =
        UnitInterop.MetadataOf(SystemQuantity.ThermalDuty);

    // ── Inputs ──────────────────────────────────────────────────────────────

    private string _name = "Feed cooler";
    public string Name
    {
        get => _name;
        set { if (SetProperty(ref _name, value)) InvalidateResult(); }
    }

    private double _massFlow = 2.5;
    public double MassFlow
    {
        get => _massFlow;
        set { if (SetProperty(ref _massFlow, value)) InvalidateResult(); }
    }

    private double _specificHeat = 4186.0;
    public double SpecificHeat
    {
        get => _specificHeat;
        set { if (SetProperty(ref _specificHeat, value)) InvalidateResult(); }
    }

    // 353.15 K is 80 degrees Celsius; the control shows either on request.
    private double _inletTemperature = 353.15;
    public double InletTemperature
    {
        get => _inletTemperature;
        set { if (SetProperty(ref _inletTemperature, value)) InvalidateResult(); }
    }

    // 313.15 K is 40 degrees Celsius.
    private double _outletTemperature = 313.15;
    public double OutletTemperature
    {
        get => _outletTemperature;
        set { if (SetProperty(ref _outletTemperature, value)) InvalidateResult(); }
    }

    // ── Outputs ─────────────────────────────────────────────────────────────

    private bool _hasResult;
    /// <summary>Whether the values on screen still describe the last run.</summary>
    public bool HasResult
    {
        get => _hasResult;
        private set => SetProperty(ref _hasResult, value);
    }

    private string _summary = string.Empty;
    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    private double _duty;
    public double Duty
    {
        get => _duty;
        private set => SetProperty(ref _duty, value);
    }

    private double _deltaTemperature;
    public double DeltaTemperature
    {
        get => _deltaTemperature;
        private set => SetProperty(ref _deltaTemperature, value);
    }

    /// <summary>One entry per validation failure of the last run.</summary>
    public ObservableCollection<string> Errors { get; } = new();

    private bool _hasErrors;
    public bool HasErrors
    {
        get => _hasErrors;
        private set => SetProperty(ref _hasErrors, value);
    }

    // ── Command ─────────────────────────────────────────────────────────────

    public ICommand CalculateCommand { get; }

    /// <summary>
    /// Hands the inputs to the F# pipeline and publishes what comes back.
    /// The domain owns validation, so this method never decides whether an
    /// input is acceptable: it only displays the verdict.
    /// </summary>
    private void Calculate()
    {
        ThermalDutyResult result =
            DomainApi.Run(Name, MassFlow, SpecificHeat, InletTemperature, OutletTemperature);

        Errors.Clear();
        foreach (string error in result.Errors)
            Errors.Add(error);

        HasErrors = result.Errors.Length > 0;
        Summary = result.Summary;
        Duty = result.DutyWatt;
        DeltaTemperature = result.DeltaTemperatureKelvin;
        HasResult = result.IsSuccess;
    }

    /// <summary>
    /// Drops a result that no longer matches the inputs, so the window never
    /// shows a duty computed from values the operator has since edited.
    /// </summary>
    private void InvalidateResult()
    {
        if (!HasResult && !HasErrors)
            return;

        HasResult = false;
        HasErrors = false;
        Errors.Clear();
        Summary = string.Empty;
    }
}
