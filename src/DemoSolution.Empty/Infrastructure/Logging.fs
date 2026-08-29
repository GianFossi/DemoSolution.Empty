namespace DemoSolution.Empty.Infrastructure

open System
open System.Diagnostics
open System.IO
open Serilog
open Serilog.Core
open Serilog.Events

/// <summary>
/// Provides structured logging for the application shell.
/// The domain stays pure and stateless; operational tracing is handled here.
/// </summary>
module Logging =

    /// <summary>
    /// Ensures that the parent folder of the log file exists.
    /// </summary>
    let private ensureParentDirectory (filePath: string) : unit =
        let directory = Path.GetDirectoryName filePath

        if not (String.IsNullOrWhiteSpace directory) then
            // Create the log folder lazily so callers can choose any target file.
            Directory.CreateDirectory directory |> ignore

    /// <summary>
    /// Creates the structured logger used by the standalone demo shell.
    /// </summary>
    let createLogger (logPath: string) : Logger =
        ensureParentDirectory logPath

        LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.File(
                path = logPath,
                shared = true,
                outputTemplate =
                    "{Timestamp:O} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"
            )
            .CreateLogger()

    /// <summary>
    /// Logs a human-readable activity message describing what the software is doing.
    /// </summary>
    let logActivity (logger: ILogger) (activity: string) : unit =
        // Keep the operational flow readable before and after each technical step.
        logger.Information("Activity: {Activity}", activity)

    /// <summary>
    /// Logs a structured snapshot of an object and its properties.
    /// </summary>
    let logSnapshot<'T> (logger: ILogger) (label: string) (value: 'T) : unit =
        // Destructure records so property values are persisted field by field.
        logger.Information("Snapshot {SnapshotLabel} {@SnapshotValue}", label, value)

    /// <summary>
    /// Executes a shell-stage action and logs its duration.
    /// </summary>
    let runStage<'T>
        (logger: ILogger)
        (stageName: string)
        (activity: string)
        (action: unit -> 'T)
        : 'T =
        // Measure the shell stage outside the pure domain so timing stays an infrastructure concern.
        let stopwatch = Stopwatch.StartNew()
        logActivity logger activity
        logger.Information("Stage {StageName} started", stageName)

        let result = action ()

        stopwatch.Stop()

        logger.Information(
            "Stage {StageName} completed in {ElapsedMilliseconds} ms",
            stageName,
            stopwatch.Elapsed.TotalMilliseconds
        )

        result
