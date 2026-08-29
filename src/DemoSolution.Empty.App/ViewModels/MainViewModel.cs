using System.Collections.ObjectModel;
using System.Globalization;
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

        // Opens on the temperature difference, where the distinction between a
        // difference and a reading is easiest to see: 40 K is 40 degrees
        // Celsius, while a reading of 40 K is not.
        SelectedQuantity =
            UnitCatalogue.First(metadata => metadata.Quantity == "TemperatureDifference");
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

    // ── Unit converter ──────────────────────────────────────────────────────
    //
    // Exercises every quantity the solution declares, including the process
    // families the input control's own catalogue does not carry. The units and
    // the arithmetic both come from the domain; this class only picks.

    private UnitFieldMetadata _selectedQuantity = null!;
    public UnitFieldMetadata SelectedQuantity
    {
        get => _selectedQuantity;
        set { if (SetProperty(ref _selectedQuantity, value)) LoadUnits(); }
    }

    private IReadOnlyList<UnitOption> _availableUnits = Array.Empty<UnitOption>();
    public IReadOnlyList<UnitOption> AvailableUnits
    {
        get => _availableUnits;
        private set => SetProperty(ref _availableUnits, value);
    }

    private UnitOption? _fromUnit;
    public UnitOption? FromUnit
    {
        get => _fromUnit;
        set { if (SetProperty(ref _fromUnit, value)) Convert(); }
    }

    private UnitOption? _toUnit;
    public UnitOption? ToUnit
    {
        get => _toUnit;
        set { if (SetProperty(ref _toUnit, value)) Convert(); }
    }

    private double _conversionValue = 1.0;
    public double ConversionValue
    {
        get => _conversionValue;
        set { if (SetProperty(ref _conversionValue, value)) Convert(); }
    }

    private string _conversionResult = string.Empty;
    public string ConversionResult
    {
        get => _conversionResult;
        private set => SetProperty(ref _conversionResult, value);
    }

    /// <summary>
    /// Reloads the unit list after the quantity changes, opening on the unit
    /// the value is stored in and offering the next one as the target.
    /// </summary>
    private void LoadUnits()
    {
        AvailableUnits = UnitInterop.UnitsFor(SelectedQuantity.Id);

        _fromUnit = AvailableUnits.Count > 0 ? AvailableUnits[0] : null;
        _toUnit = AvailableUnits.Count > 1 ? AvailableUnits[1] : _fromUnit;
        OnPropertyChanged(nameof(FromUnit));
        OnPropertyChanged(nameof(ToUnit));

        Convert();
    }

    /// <summary>
    /// Converts through the unit the quantity is stored in, which is the only
    /// pair of conversions the domain guarantees for any two units of a family.
    /// </summary>
    private void Convert()
    {
        if (SelectedQuantity is null || FromUnit is null || ToUnit is null)
        {
            ConversionResult = string.Empty;
            return;
        }

        ConversionOutcome stored =
            UnitInterop.TryConvertToSystemUnit(SelectedQuantity.Id, ConversionValue, FromUnit.Symbol);

        ConversionOutcome target = stored.Success
            ? UnitInterop.TryConvertFromSystemUnit(SelectedQuantity.Id, stored.Value, ToUnit.Symbol)
            : stored;

        ConversionResult = target.Success
            ? string.Format(
                CultureInfo.InvariantCulture,
                "{0:G8} {1}",
                target.Value,
                ToUnit.Display)
            : "Not convertible between those units.";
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
