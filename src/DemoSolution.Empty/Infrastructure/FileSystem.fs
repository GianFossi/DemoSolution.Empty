namespace DemoSolution.Empty.Infrastructure

open System
open System.IO
open System.Text.Json

/// <summary>
/// Provides file-system helpers for the thin shell layer.
/// Domain calculations must not depend on anything defined in this module.
/// </summary>
module FileSystem =

    let private jsonOptions =
        let options = JsonSerializerOptions(WriteIndented = true)

        // Accept the common camelCase JSON shape used by the sample input file.
        options.PropertyNameCaseInsensitive <- true
        options

    /// <summary>
    /// Ensures that the parent directory of a target file exists.
    /// </summary>
    let private ensureParentDirectory (filePath: string) : unit =
        let directory = Path.GetDirectoryName filePath

        if not (String.IsNullOrWhiteSpace directory) then
            // Create the folder lazily so callers can pass new output locations.
            Directory.CreateDirectory directory |> ignore

    /// <summary>
    /// Reads and deserializes a JSON input file.
    /// </summary>
    let readInput (filePath: string) : InputDto =
        // Keep deserialization local to the shell boundary.
        let json = File.ReadAllText filePath

        JsonSerializer.Deserialize<InputDto>(json, jsonOptions)

    /// <summary>
    /// Writes a JSON run report to disk.
    /// </summary>
    let writeReport (filePath: string) (report: RunReportDto) : unit =
        ensureParentDirectory filePath

        // Persist a stable, readable JSON artifact for later inspection.
        let json = JsonSerializer.Serialize(report, jsonOptions)
        File.WriteAllText(filePath, json)
