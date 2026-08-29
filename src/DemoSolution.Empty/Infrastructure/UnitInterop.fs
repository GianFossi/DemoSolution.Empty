namespace DemoSolution.Empty.Infrastructure

open System
open System.Collections.Generic
open System.Globalization
open NumericInput.Core
open DemoSolution.Empty.Domain

/// <summary>
/// Everything a user-interface field needs to show one quantity: the label,
/// the unit it is stored in, the family that decides which other units may be
/// offered, and how many decimals to show.
/// <para>
/// This is the shape the C# view models bind to. It is produced from
/// <c>SystemUnits.table</c>, so the unit on screen is the unit the domain
/// stores, by construction rather than by convention.
/// </para>
/// </summary>
type UnitFieldMetadata =
    {
        /// Name of the <c>SystemQuantity</c> case this describes.
        Quantity: string
        /// Label shown next to the field.
        Description: string
        /// Symbol to display, as the unit catalogue spells it. Falls back to
        /// the symbol declared in <c>SystemUnits</c> when the catalogue has no
        /// entry, which is the case for mass flow and specific heat.
        Symbol: string
        /// Family the control uses to decide which units it may offer.
        /// <c>Unknown</c> means the field is a plain number.
        Family: PhysicsFamily
        /// Decimals shown by default.
        DecimalPlaces: int
        /// Whether the user interface may offer other units for this field.
        IsConvertible: bool
    }

/// <summary>
/// Binds one row of the SI_ASME_Unicode set to the unit catalogue, so the
/// set's own constant can be audited against an independent conversion path.
/// </summary>
type SetUnitBinding =
    {
        /// The set row this binding covers.
        Quantity: Quantity
        /// Catalogue key of the imperial unit the set calls the system unit.
        SystemSymbol: string
        /// Catalogue key of the metric unit this solution stores.
        UserSymbol: string
        /// <summary>
        /// Factor from the set's own user unit to the solution's system unit.
        /// It is 1 for every row whose metric unit the catalogue registers.
        /// The density rows and the tray-weight row are the exception: the set
        /// converts into kg/cm^3 and kg/cm^2, which the catalogue does not
        /// register at all, so the solution stores kg/m^3 and kg/m^2 instead.
        /// </summary>
        UserScale: float
        /// <summary>
        /// False when a single multiplier cannot describe the row, so the
        /// audit below must skip it. Only the temperature row, which needs the
        /// 32 degree offset, is not factor based.
        /// </summary>
        IsFactorBased: bool
    }

/// <summary>
/// The one place that resolves the unit names declared in
/// <c>Domain.SystemUnits</c> against <c>NumericInput.Core</c>.
/// <para>
/// The domain names its units as strings and stays free of the presentation
/// library (<c>PRIN-2</c>); this module turns those names into catalogue
/// entries and hands the C# view models a ready-made description of each
/// field. Nothing here performs I/O, so it stays testable without a shell.
/// </para>
/// </summary>
module UnitInterop =

    // -----------------------------------------------------------------------
    // Resolving a declared unit against the catalogue.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Looks a symbol up in the unit catalogue.
    /// </summary>
    let tryGetUnit (symbol: string) : UnitDefinition option =
        match UnitRegistry.TryGet symbol with
        | true, definition -> Some definition
        | _ -> None

    /// <summary>
    /// Parses the family name a <c>SystemUnit</c> declares.
    /// </summary>
    let tryGetFamily (name: string) : PhysicsFamily option =
        match Enum.TryParse<PhysicsFamily>(name, true) with
        | true, family -> Some family
        | _ -> None

    /// <summary>
    /// Resolves the catalogue entry backing a declared system unit. Returns
    /// <c>None</c> for the quantities the catalogue has no unit for, which the
    /// declaration marks as not convertible.
    /// </summary>
    let tryResolve (declared: SystemUnit) : UnitDefinition option =
        if declared.IsConvertible then
            tryGetUnit declared.Symbol
        else
            None

    // -----------------------------------------------------------------------
    // Metadata for the C# view models.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Builds the field description of a quantity from its declared unit.
    /// </summary>
    [<CompiledName("MetadataOf")>]
    let metadataOf (quantity: SystemQuantity) : UnitFieldMetadata =
        let declared = SystemUnits.unitOf quantity
        let resolved = tryResolve declared

        { Quantity = string quantity
          Description = declared.Description
          // Prefer the catalogue spelling: "mm2" as declared becomes the
          // typeset squared symbol the operator expects to read.
          Symbol =
            resolved
            |> Option.map (fun definition -> definition.Symbol)
            |> Option.defaultValue declared.Symbol
          Family =
            if declared.IsConvertible then
                tryGetFamily declared.Family |> Option.defaultValue PhysicsFamily.Unknown
            else
                // A field that must not be converted is offered no family, so
                // the control cannot propose an alternative unit for it.
                PhysicsFamily.Unknown
          DecimalPlaces = declared.DecimalPlaces
          IsConvertible = declared.IsConvertible && Option.isSome resolved }

    /// <summary>
    /// The field description of every quantity the solution stores.
    /// </summary>
    [<CompiledName("AllMetadata")>]
    let allMetadata () : IReadOnlyList<UnitFieldMetadata> =
        SystemUnits.quantities |> List.map metadataOf |> List.toArray :> IReadOnlyList<_>

    /// <summary>
    /// The units a field may offer, which is every catalogue entry of its
    /// family. Empty when the field must not be converted, so a caller that
    /// builds a unit picker from this shows nothing rather than a wrong list.
    /// </summary>
    [<CompiledName("UnitsFor")>]
    let unitsFor (quantity: SystemQuantity) : IReadOnlyList<UnitDefinition> =
        let metadata = metadataOf quantity

        if metadata.IsConvertible && metadata.Family <> PhysicsFamily.Unknown then
            UnitRegistry.GetFamily metadata.Family
        else
            Array.empty<UnitDefinition> :> IReadOnlyList<_>

    /// <summary>
    /// Converts a value out of the unit a quantity is stored in and into one
    /// of the units its family offers. Returns <c>false</c> when the target is
    /// unknown, belongs to another family, or the quantity must not be
    /// converted at all.
    /// </summary>
    [<CompiledName("TryConvertFromSystemUnit")>]
    let tryConvertFromSystemUnit
        (quantity: SystemQuantity)
        (value: float)
        (targetSymbol: string)
        : bool * float =
        let declared = SystemUnits.unitOf quantity

        match tryResolve declared, tryGetUnit targetSymbol with
        | Some source, Some target when source.Family = target.Family ->
            true, UnitConverter.Convert(value, source, target)
        | _ -> false, nan

    /// <summary>
    /// Converts a value expressed in one of a quantity's alternative units back
    /// into the unit the solution stores it in. This is the direction a user
    /// interface needs once an operator has typed a value in their own unit.
    /// </summary>
    [<CompiledName("TryConvertToSystemUnit")>]
    let tryConvertToSystemUnit
        (quantity: SystemQuantity)
        (value: float)
        (sourceSymbol: string)
        : bool * float =
        let declared = SystemUnits.unitOf quantity

        match tryGetUnit sourceSymbol, tryResolve declared with
        | Some source, Some target when source.Family = target.Family ->
            true, UnitConverter.Convert(value, source, target)
        | _ -> false, nan

    /// <summary>
    /// Formats a value with the decimals its quantity declares, using the
    /// invariant culture so a written report never depends on the machine.
    /// </summary>
    [<CompiledName("Format")>]
    let format (quantity: SystemQuantity) (value: float) : string =
        let metadata = metadataOf quantity

        let options =
            FormatOptions(
                DecimalPlaces = metadata.DecimalPlaces,
                UseInvariant = true,
                GroupDigits = false
            )

        UnitConverter.Format(value, options)

    /// <summary>
    /// Formats a value with its symbol appended, for read-only display.
    /// </summary>
    [<CompiledName("FormatWithUnit")>]
    let formatWithUnit (quantity: SystemQuantity) (value: float) : string =
        let metadata = metadataOf quantity

        String.Format(
            CultureInfo.InvariantCulture,
            "{0} {1}",
            format quantity value,
            metadata.Symbol
        )

    // -----------------------------------------------------------------------
    // Auditing the SI_ASME_Unicode set against the catalogue.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Binds every row of the set to the two catalogue entries it converts
    /// between. The symbols are catalogue keys, which are not the labels the
    /// set itself uses: the set spells its units for a dialog box
    /// ("lbs./sq.in.", "ltr", "mm^4") and the catalogue does not know them.
    /// </summary>
    let setBindings: SetUnitBinding list =
        let row quantity systemSymbol userSymbol =
            { Quantity = quantity
              SystemSymbol = systemSymbol
              UserSymbol = userSymbol
              UserScale = 1.0
              IsFactorBased = true }

        [ row ElementLength "ft" "mm"
          row Elevation "ft" "mm"
          row Diameter "in" "mm"
          row WallThickness "in" "mm"
          row Quantity.Force "lbf" "N"
          row MassDynamics "lb" "kg"
          row Quantity.Area "in2" "mm2"
          row Moments "lb-ft" "N*mm"
          // The "_s" keys are what select the Stress family; the plain symbols
          // would resolve to Pressure and the conversion would then compare two
          // different families.
          row Quantity.Stress "psi_s" "MPa_s"
          row ElasticModulus "psi_s" "MPa_s"
          row Quantity.Pressure "psi" "MPa"
          row WindSpeed "mph" "km/h"
          row Inertia "in4" "mm4"
          row GLoad "g0" "g0"
          row WindLoad "psf" "kPa"
          row Quantity.Volume "in3" "L"
          // kg/cm^3 and kg/cm^2 are not registered anywhere in the catalogue,
          // so these rows land on the nearest SI unit of the same family and
          // carry the remaining decade shift in UserScale.
          { row MetalDensity "lb/in3" "kg/m3" with
              UserScale = 1.0e6 }
          { row InsulationDensity "lb/ft3" "kg/m3" with
              UserScale = 1.0e6 }
          { row FluidDensity "lb/ft3" "kg/m3" with
              UserScale = 1.0e6 }
          { row TrayWeight "lb/ft2" "kg/m2" with
              UserScale = 1.0e4 }
          // A scale factor cannot describe Fahrenheit to Celsius on its own.
          { row TemperatureScale "degF" "degC" with
              IsFactorBased = false } ]

    /// <summary>
    /// The factor the catalogue implies for a row, obtained by converting one
    /// system unit and reading the result in the user unit. Returns <c>None</c>
    /// for a row a single factor cannot describe, or one whose symbols the
    /// catalogue does not resolve.
    /// </summary>
    let tryCatalogueFactor (binding: SetUnitBinding) : float option =
        if not binding.IsFactorBased then
            None
        else
            match tryGetUnit binding.SystemSymbol, tryGetUnit binding.UserSymbol with
            | Some source, Some target when source.Family = target.Family ->
                // Converting exactly one system unit yields the factor itself.
                Some(UnitConverter.Convert(1.0, source, target) / binding.UserScale)
            | _ -> None

    /// <summary>
    /// How far the set's own constant sits from the factor the catalogue
    /// implies, as a relative deviation. This is a second opinion on
    /// <c>UnitSet.relativeDeviation</c>, reached through a different table, so
    /// a wrong symbol in <c>setBindings</c> shows up as a large deviation
    /// rather than as a silently wrong conversion in the user interface.
    /// </summary>
    let tryCatalogueDeviation (binding: SetUnitBinding) : float option =
        tryCatalogueFactor binding
        |> Option.map (fun factor -> (UnitSet.constantOf binding.Quantity - factor) / factor)
