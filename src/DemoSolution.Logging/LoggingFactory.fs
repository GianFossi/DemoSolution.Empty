/// Serilog-based logging factory wired to Microsoft.Extensions.Logging.
module DemoSolution.Logging.LoggingFactory

open System
open Microsoft.Extensions.Logging
open Serilog
open Serilog.Events

// ─── Log-level mapping ────────────────────────────────────────────────────────

let private toSerilogLevel = function
    | LogLevel.Trace       -> LogEventLevel.Verbose
    | LogLevel.Debug       -> LogEventLevel.Debug
    | LogLevel.Information -> LogEventLevel.Information
    | LogLevel.Warning     -> LogEventLevel.Warning
    | LogLevel.Error       -> LogEventLevel.Error
    | LogLevel.Critical    -> LogEventLevel.Fatal
    | _                    -> LogEventLevel.Information

// ─── Default logger configuration ────────────────────────────────────────────

/// Build a default Serilog logger that writes to the console and a rolling file.
/// <param name="appName">Application name used in the log file path.</param>
/// <param name="minimumLevel">Minimum log event level (default: Debug).</param>
let buildSerilogLogger
        (appName       : string)
        (minimumLevel  : LogEventLevel)
        : Serilog.Core.Logger =

    let logsDir = IO.Path.Combine(AppContext.BaseDirectory, "logs")
    IO.Directory.CreateDirectory(logsDir) |> ignore
    let filePath = IO.Path.Combine(logsDir, $"{appName}-.log")

    LoggerConfiguration()
        .MinimumLevel.Is(minimumLevel)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", appName)
        .WriteTo.Console(
            outputTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{Application}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(
            path            = filePath,
            rollingInterval = RollingInterval.Day,
            outputTemplate  = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Application}] {Message:lj}{NewLine}{Exception}")
        .CreateLogger()

// ─── ILoggerFactory builder ───────────────────────────────────────────────────

/// Create a Microsoft.Extensions.Logging.ILoggerFactory backed by Serilog.
/// Suitable for injecting into any component that depends on ILogger<T>.
let createLoggerFactory
        (appName      : string)
        (minLogLevel  : LogEventLevel option)
        : ILoggerFactory =

    let level = defaultArg minLogLevel LogEventLevel.Debug
    let serilogLogger = buildSerilogLogger appName level

    // Set the static Serilog logger as well (optional, but useful for legacy callers)
    Log.Logger <- serilogLogger

    LoggerFactory.Create(fun builder ->
        builder
            .SetMinimumLevel(LogLevel.Trace)   // let Serilog filter
            .AddSerilog(serilogLogger, dispose = true)
        |> ignore)

// ─── Convenience typed-logger helper ─────────────────────────────────────────

/// Get a typed ILogger<'T> from a factory.
let getLogger<'T> (factory: ILoggerFactory) : ILogger<'T> =
    factory.CreateLogger<'T>()

/// Create a named ILogger directly (no generic parameter needed).
let getLoggerNamed (name: string) (factory: ILoggerFactory) : Microsoft.Extensions.Logging.ILogger =
    factory.CreateLogger(name)
