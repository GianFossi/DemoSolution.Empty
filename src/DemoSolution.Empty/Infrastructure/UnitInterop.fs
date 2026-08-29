namespace DemoSolution.Empty.Infrastructure

open System
open System.Collections.Generic
open System.Globalization
open NumericInput.Core
open DemoSolution.Empty.Domain

/// <summary>
/// One unit a field may be shown in, in the shape a C# picker binds to.
/// </summary>
type UnitOption =
    {
        /// <summary>
        /// The key to pass back when converting. Accepted by whichever
        /// catalogue the quantity draws on, and not always the symbol shown:
        /// a stress is selected by "MPa_s", because a plain "MPa" resolves to
        /// a pressure.
        /// </summary>
        Symbol: string
        /// The symbol to show the operator.
        Display: string
        /// Written-out name, for a tooltip or a wider list.
        Name: string
    }

/// <summary>
/// The result of a conversion. A record rather than a tuple so a C# caller
/// reads <c>Success</c> and <c>Value</c> instead of <c>Item1</c>.
/// </summary>
type ConversionOutcome =
    {
        /// Whether the conversion was defined for the units given.
        Success: bool
        /// The converted value, or NaN when it was not.
        Value: float
    }

/// <summary>
/// Everything a user-interface field needs to show one quantity: the label,
/// the unit it is stored in, how many decimals to show, and where its
/// alternative units come from.
/// <para>
/// This is the shape the C# view models bind to. It is produced from
/// <c>SystemUnits.table</c>, so the unit on screen is the unit the domain
/// stores, by construction rather than by convention.
/// </para>
/// </summary>
type UnitFieldMetadata =
    {
        /// The quantity this describes, for passing back to the conversions.
        Id: SystemQuantity
        /// Name of the <c>SystemQuantity</c> case this describes.
        Quantity: string
        /// Label shown next to the field.
        Description: string
        /// Symbol of the unit the value is stored in, as its catalogue spells
        /// it. The presentation catalogue supplies typeset symbols, so a row
        /// declared "mm2" reaches the screen as the squared glyph.
        Symbol: string
        /// <summary>
        /// Family the input control uses to offer its own unit picker and to
        /// parse a unit typed after the number. <c>Unknown</c> for a quantity
        /// the presentation catalogue does not carry: those still convert, but
        /// through <c>UnitInterop.unitsFor</c> and a picker of your own.
        /// </summary>
        Family: PhysicsFamily
        /// Decimals shown by default.
        DecimalPlaces: int
        /// How many units this field can be shown in, the stored one included.
        UnitCount: int
        /// Whether any alternative unit exists for this field.
        IsConvertible: bool
        /// <summary>
        /// True when the input control's own unit picker and inline unit
        /// parsing apply. False when the units come from this solution's
        /// catalogue, which the control knows nothing about.
        /// </summary>
        UsesPresentationCatalogue: bool
    }

/// <summary>
/// Binds one row of the SI_ASME_Unicode set to the presentation catalogue, so
/// the set's own constant can be audited against an independent path.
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
/// The one place the domain's unit names meet the presentation catalogue.
/// <para>
/// A quantity draws its alternative units from one of two places: the
/// <c>NumericInput.Core</c> catalogue, for the geometry and mechanics families
/// it already carries, or this solution's own <c>UnitCatalog</c>, for the
/// process quantities it does not. Callers do not need to know which: the
/// functions below take a <c>SystemQuantity</c> and a symbol either way.
/// </para>
/// </summary>
module UnitInterop =

    // -----------------------------------------------------------------------
    // Resolving a declared unit.
    // -----------------------------------------------------------------------

    /// <summary>
    /// Looks a symbol up in the presentation catalogue.
    /// </summary>
    let tryGetUnit (symbol: string) : UnitDefinition option =
        match UnitRegistry.TryGet symbol with
        | true, definition -> Some definition
        | _ -> None

    /// <summary>
    /// Parses a <c>PhysicsFamily</c> name declared by a <c>Presentation</c> row.
    /// </summary>
    let tryGetFamily (name: string) : PhysicsFamily option =
        match Enum.TryParse<PhysicsFamily>(name, true) with
        | true, family -> Some family
        | _ -> None

    /// <summary>
    /// Resolves the presentation entry backing a declared system unit. Returns
    /// <c>None</c> for a quantity whose units come from this solution's own
    /// catalogue instead.
    /// </summary>
    let tryResolve (declared: SystemUnit) : UnitDefinition option =
        match declared.Source with
        | Presentation _ -> tryGetUnit declared.Symbol
        | Catalog _ -> None

    // -----------------------------------------------------------------------
    // Metadata for the C# view models.
    // -----------------------------------------------------------------------

    /// <summary>
    /// The first alias of a presentation unit that looks the same unit back up.
    /// <para>
    /// A unit's own symbol is not always such a key. The catalogue's alias map
    /// is case-insensitive and keeps the first alias it sees, so some units are
    /// shadowed by an earlier one: "MPa" resolves to a pressure and never to
    /// the stress of the same name, "kn" (knot) is taken by "kN" (kilonewton),
    /// and "Gal" (galileo) is taken by "gal" (US gallon). Returning a key that
    /// does not resolve back would let a value be converted through the wrong
    /// unit, so a unit with no such key is not offered at all.
    /// </para>
    /// </summary>
    let tryResolvableKey (definition: UnitDefinition) : string option =
        definition.Aliases
        |> Seq.tryFind (fun alias ->
            match tryGetUnit alias with
            | Some found -> obj.ReferenceEquals(found, definition)
            | None -> false)

    /// <summary>
    /// The units a declared row may be shown in, the stored unit first so a
    /// picker opens on it.
    /// </summary>
    let private offeredUnits (declared: SystemUnit) : UnitOption list =
        // Each entry is paired with whether it is the stored unit. For the
        // presentation catalogue that is decided by the unit object, never the
        // spelling: "mm2" as declared and "mm2" with the squared glyph as the
        // key that resolves it are one unit under two names, and comparing the
        // strings would miss.
        let options: (UnitOption * bool) list =
            match declared.Source with
            | Presentation family ->
                match tryGetFamily family with
                | None -> []
                | Some resolved ->
                    let stored = tryGetUnit declared.Symbol

                    UnitRegistry.GetFamily resolved
                    |> Seq.choose (fun definition ->
                        // Offer a unit only when it can be named back.
                        tryResolvableKey definition
                        |> Option.map (fun key ->
                            { Symbol = key
                              Display = definition.Symbol
                              Name = definition.Name },
                            match stored with
                            | Some storedDefinition ->
                                obj.ReferenceEquals(storedDefinition, definition)
                            | None -> false))
                    |> List.ofSeq
            | Catalog family ->
                UnitCatalog.unitsOf family
                |> List.map (fun unit ->
                    { Symbol = unit.Symbol
                      Display = unit.Symbol
                      Name = unit.Name },
                    String.Equals(unit.Symbol, declared.Symbol, StringComparison.OrdinalIgnoreCase))

        let leading, rest = options |> List.partition snd
        (leading @ rest) |> List.map fst

    /// <summary>
    /// Builds the field description of a quantity from its declared unit.
    /// </summary>
    [<CompiledName("MetadataOf")>]
    let metadataOf (quantity: SystemQuantity) : UnitFieldMetadata =
        let declared = SystemUnits.unitOf quantity
        let offered = offeredUnits declared

        let resolved =
            match declared.Source with
            | Presentation _ -> tryGetUnit declared.Symbol
            | Catalog _ -> None

        { Id = quantity
          Quantity = string quantity
          Description = declared.Description
          // Prefer the catalogue spelling: "mm2" as declared becomes the
          // typeset squared symbol the operator expects to read.
          Symbol =
            resolved
            |> Option.map (fun definition -> definition.Symbol)
            |> Option.defaultValue declared.Symbol
          Family =
            match declared.Source with
            | Presentation family when Option.isSome resolved ->
                tryGetFamily family |> Option.defaultValue PhysicsFamily.Unknown
            // A catalogue-backed field is given no family on purpose: the
            // control knows nothing about these units, and a family it does
            // recognise would convert by the wrong rule. A temperature
            // difference is the sharp case, since kelvin looks like a reading.
            | _ -> PhysicsFamily.Unknown
          DecimalPlaces = declared.DecimalPlaces
          UnitCount = List.length offered
          IsConvertible = List.length offered > 1
          UsesPresentationCatalogue =
            match declared.Source with
            | Presentation _ -> Option.isSome resolved
            | Catalog _ -> false }

    /// <summary>
    /// The field description of every quantity the solution stores.
    /// </summary>
    [<CompiledName("AllMetadata")>]
    let allMetadata () : IReadOnlyList<UnitFieldMetadata> =
        SystemUnits.quantities |> List.map metadataOf |> List.toArray :> IReadOnlyList<_>

    /// <summary>
    /// The units a field may be shown in, whichever catalogue it draws on.
    /// The unit the quantity is stored in comes first, so a picker opens on it.
    /// </summary>
    [<CompiledName("UnitsFor")>]
    let unitsFor (quantity: SystemQuantity) : IReadOnlyList<UnitOption> =
        offeredUnits (SystemUnits.unitOf quantity) |> List.toArray :> IReadOnlyList<_>

    /// <summary>
    /// Converts a value out of the unit a quantity is stored in and into one
    /// of the units it offers. Returns <c>false</c> when the target does not
    /// belong to the quantity, so a value can never be converted through a
    /// unit of another family.
    /// </summary>
    [<CompiledName("TryConvertFromSystemUnit")>]
    let tryConvertFromSystemUnit
        (quantity: SystemQuantity)
        (value: float)
        (targetSymbol: string)
        : ConversionOutcome =
        let declared = SystemUnits.unitOf quantity

        match declared.Source with
        | Presentation _ ->
            match tryGetUnit declared.Symbol, tryGetUnit targetSymbol with
            | Some source, Some target when source.Family = target.Family ->
                { Success = true
                  Value = UnitConverter.Convert(value, source, target) }
            | _ -> { Success = false; Value = nan }
        | Catalog family ->
            match UnitCatalog.tryConvert family value declared.Symbol targetSymbol with
            | Some converted -> { Success = true; Value = converted }
            | None -> { Success = false; Value = nan }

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
        : ConversionOutcome =
        let declared = SystemUnits.unitOf quantity

        match declared.Source with
        | Presentation _ ->
            match tryGetUnit sourceSymbol, tryGetUnit declared.Symbol with
            | Some source, Some target when source.Family = target.Family ->
                { Success = true
                  Value = UnitConverter.Convert(value, source, target) }
            | _ -> { Success = false; Value = nan }
        | Catalog family ->
            match UnitCatalog.tryConvert family value sourceSymbol declared.Symbol with
            | Some converted -> { Success = true; Value = converted }
            | None -> { Success = false; Value = nan }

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
    // Auditing the SI_ASME_Unicode set against the presentation catalogue.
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
