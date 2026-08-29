namespace DemoSolution.Empty

open System
open System.IO
open DemoSolution.Empty.Domain
open DemoSolution.Empty.Infrastructure
open Serilog

/// <summary>
/// Holds the thin application shell of the standalone demo solution.
/// File I/O, logging and console rendering stop here and never enter the domain.
/// </summary>
module Program =

    /// <summary>
    /// Represents the command-line options accepted by the shell layer.
    /// </summary>
    type CliOptions =
        { InputPath: string
          OutputPath: string
          LogPath: string }

    /// <summary>
    /// Creates the default command-line options rooted in the current workspace.
    /// </summary>
    let private defaultOptions () : CliOptions =
        let root = Environment.CurrentDirectory

        // Keep the standard folders explicit so generated files stay organized.
        { InputPath = Path.Combine(root, "inputs", "sample-input.json")
          OutputPath = Path.Combine(root, "results", "sample-output.json")
          LogPath = Path.Combine(root, "logs", "run.log") }

    /// <summary>
    /// Parses supported command-line arguments into a single immutable record.
    /// </summary>
    let private parseArgs (args: string array) : CliOptions =
        let rec loop index options =
            if index >= args.Length then
                options
            else
                match args.[index] with
                | "--input" when index + 1 < args.Length ->
                    // Replace only the targeted path and keep other defaults untouched.
                    loop
                        (index + 2)
                        { options with
                            InputPath = args.[index + 1] }
                | "--output" when index + 1 < args.Length ->
                    // Keep output routing explicit at the shell boundary.
                    loop
                        (index + 2)
                        { options with
                            OutputPath = args.[index + 1] }
                | "--log" when index + 1 < args.Length ->
                    // Allow each run to persist logs in a caller-chosen file.
                    loop
                        (index + 2)
                        { options with
                            LogPath = args.[index + 1] }
                | _ ->
                    // Ignore unknown switches for now so the starter stays permissive.
                    loop (index + 1) options

        loop 0 (defaultOptions ())

    /// <summary>
    /// Executes the application shell and returns an OS exit code.
    /// </summary>
    [<EntryPoint>]
    let main args =
        let options = parseArgs args
        use logger = Logging.createLogger options.LogPath

        try
            // Record the shell configuration once so each run is traceable from the log alone.
            Logging.logSnapshot logger "CliOptions" options

            // Read the external DTO at the I/O boundary and keep the payload traceable.
            let inputDto =
                Logging.runStage
                    logger
                    "ReadInput"
                    $"Reading input JSON from '{options.InputPath}'."
                    (fun () -> FileSystem.readInput options.InputPath)

            Logging.logSnapshot logger "InputDto" inputDto

            // Map raw JSON values into typed SI domain quantities.
            let domainInput =
                Logging.runStage
                    logger
                    "MapToDomain"
                    "Mapping transport data into typed domain input."
                    (fun () -> Contracts.toDomainInput inputDto)

            Logging.logSnapshot logger "DomainInput" domainInput

            // Validate before any numeric step so invalid states never enter the calculation.
            let validationResult =
                Logging.runStage
                    logger
                    "Validate"
                    "Validating domain input before calculation."
                    (fun () -> Pipeline.validate domainInput)

            match validationResult with
            | Ok validatedInput ->
                Logging.logActivity logger "Domain input validated successfully."
                Logging.logSnapshot logger "ValidatedInput" validatedInput

                // Execute the pure pipeline step by step so every intermediate state is observable.
                let stepAResult =
                    Logging.runStage
                        logger
                        "StepA"
                        "Computing the first intermediate domain state."
                        (fun () -> Pipeline.stepA validatedInput)

                Logging.logSnapshot logger "StepAResult" stepAResult

                let stepBResult =
                    Logging.runStage
                        logger
                        "StepB"
                        "Computing the thermal duty from the intermediate state."
                        (fun () -> Pipeline.stepB stepAResult)

                Logging.logSnapshot logger "StepBResult" stepBResult

                let result =
                    Logging.runStage
                        logger
                        "Finalize"
                        "Building the final domain result for output."
                        (fun () -> Pipeline.finalize stepBResult)

                Logging.logSnapshot logger "DomainResult" result

                // Persist the final output and keep the serialized report traceable as well.
                let report =
                    Logging.runStage
                        logger
                        "WriteReport"
                        $"Writing JSON output to '{options.OutputPath}'."
                        (fun () ->
                            let builtReport = Contracts.ofSuccess result
                            FileSystem.writeReport options.OutputPath builtReport
                            builtReport)

                Logging.logSnapshot logger "RunReport" report
                Logging.logActivity logger $"Completed run for '{domainInput.Name}'."
                printfn "%s" result.Summary
                0
            | Error errors ->
                Logging.logActivity logger "Validation failed. Writing error report."
                logger.Warning("Validation produced {ErrorCount} error(s)", errors.Length)

                for error in errors do
                    // Persist each business validation message as a first-class structured event.
                    logger.Warning("Validation error: {ValidationError}", error.Message)
                    eprintfn "%s" error.Message

                let report =
                    Logging.runStage
                        logger
                        "WriteErrorReport"
                        $"Writing validation output to '{options.OutputPath}'."
                        (fun () ->
                            let builtReport = Contracts.ofFailure errors
                            FileSystem.writeReport options.OutputPath builtReport
                            builtReport)

                Logging.logSnapshot logger "RunReport" report
                1
        with ex ->
            // Keep unexpected shell failures visible in structured logs and on the console.
            logger.Error(ex, "Unhandled exception while executing the demo solution")
            eprintfn "Unhandled error: %s" ex.Message
            2
