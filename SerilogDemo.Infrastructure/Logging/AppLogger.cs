using System.Text.Json;
using Serilog;
using Serilog.Core;
using SerilogDemo.Domain.Interfaces;

namespace SerilogDemo.Infrastructure.Logging;

/// <summary>
/// SERILOG IMPLEMENTATION OF IAppLogger
/// =====================================
/// 
/// This is where the magic happens! This class implements your 3 logging functions
/// using Serilog's powerful features.
/// 
/// KEY SERILOG CONCEPTS YOU NEED TO UNDERSTAND:
/// ============================================
/// 
/// 1. LOGGER vs LOG (Static)
///    - Logger: Instance-based, can be injected via DI
///    - Log: Static class, available anywhere (Log.Information(), Log.Error())
///    - We use SEPARATE Logger instances for each file type
/// 
/// 2. SINKS
///    - A "sink" is a destination for your logs
///    - File sink writes to files
///    - Console sink writes to console
///    - You can have multiple sinks
/// 
/// 3. ROLLING FILES
///    - Serilog can automatically create new files based on date/size
///    - rollingInterval: RollingInterval.Day creates new file each day
///    - The {Date} placeholder is automatically replaced
/// 
/// 4. OUTPUT TEMPLATE
///    - Defines the format of each log line
///    - Built-in properties: {Timestamp}, {Level}, {Message}, {Exception}
///    - Custom properties: {CurrentFunction}, {AdditionalData}
/// 
/// 5. LOG LEVELS (in order of severity)
///    - Verbose: Most detailed, usually disabled in production
///    - Debug: Debugging information
///    - Information: General information (we use this for requests/tracking)
///    - Warning: Something unexpected but not an error
///    - Error: An error occurred (we use this for exceptions)
///    - Fatal: Application is crashing
/// </summary>
public class AppLogger : IAppLogger, IDisposable
{
    // Three separate loggers - one for each file type
    private readonly Logger _requestLogger;
    private readonly Logger _trackerLogger;
    private readonly Logger _exceptionLogger;

    // JSON serializer options for formatting additional data
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Constructor - Sets up three separate Serilog loggers.
    /// 
    /// WHY THREE SEPARATE LOGGERS?
    /// ===========================
    /// Each logger writes to a different file. This is cleaner than using
    /// a single logger with filters because:
    /// 1. Each file has its own rolling policy
    /// 2. Each file can have its own format
    /// 3. No complex filtering logic needed
    /// 4. Better performance (no filter evaluation)
    /// </summary>
    /// <param name="logPath">Base path for log files (wwwroot/Logs)</param>
    public AppLogger(string logPath)
    {
        // Ensure the log directory exists
        Directory.CreateDirectory(logPath);

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // Pretty print JSON
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        /*
         * YOUR CUSTOM OUTPUT TEMPLATE EXPLAINED:
         * ======================================
         * 
         * Time : {Timestamp:yyyy-MM-dd HH:mm:ss.fff}
         *   - {Timestamp} is a built-in Serilog property
         *   - :yyyy-MM-dd HH:mm:ss.fff is the format string
         *   - .fff adds milliseconds for precision
         * 
         * Message : {Message}
         *   - {Message} contains what you pass to the log method
         *   - Serilog automatically formats objects
         * 
         * CurrentFunction : {CurrentFunction}
         *   - This is a CUSTOM property we add using .ForContext()
         * 
         * The dashes (---) are just visual separators as you requested
         */

        const string outputTemplate =
            "Time : {Timestamp:yyyy-MM-dd HH:mm:ss.fff}\n" +
            "Message : {Message}\n" +
            "CurrentFunction : {CurrentFunction}\n" +
            "{AdditionalData}" +
            "--------------------------------------------------------------------------------------------------\n" +
            "--------------------------------------------------------------------------------------------------\n";

        const string exceptionTemplate =
            "Time : {Timestamp:yyyy-MM-dd HH:mm:ss.fff}\n" +
            "Message : {Message}\n" +
            "CurrentFunction : {CurrentFunction}\n" +
            "{AdditionalData}" +
            "Exception : {ExceptionDetail}\n" +
            "--------------------------------------------------------------------------------------------------\n" +
            "--------------------------------------------------------------------------------------------------\n";

        /*
         * LOGGER CONFIGURATION BREAKDOWN:
         * ================================
         * 
         * new LoggerConfiguration()     - Start building a logger
         *   .MinimumLevel.Verbose()     - Accept all log levels
         *   .WriteTo.File(...)          - Add a file sink
         *   .CreateLogger()             - Build the final logger
         * 
         * FILE SINK OPTIONS:
         * ==================
         * path: The file path with date placeholder
         *   - ReceivedRequests_.txt becomes ReceivedRequests_20250115.txt
         *   - Combined with rollingInterval creates daily files
         * 
         * rollingInterval: RollingInterval.Day
         *   - Creates new file at midnight each day
         *   - Options: Minute, Hour, Day, Month, Year, Infinite
         * 
         * outputTemplate: Your custom format string
         *   - Defines how each log entry looks
         * 
         * rollOnFileSizeLimit: true
         *   - Creates new file if size limit reached
         *   - Default limit is 1GB
         * 
         * retainedFileCountLimit: 90
         *   - Keeps last 90 files, deletes older ones
         *   - Prevents disk space issues
         *   - null = keep all files forever
         * 
         * shared: true
         *   - Allows multiple processes to write to same file
         *   - Important for web farms or multiple instances
         * 
         * flushToDiskInterval: TimeSpan.FromSeconds(1)
         *   - How often to flush buffer to disk
         *   - Lower = more immediate but slightly slower
         */

        // Logger for ReceivedRequests
        _requestLogger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.File(
                path: Path.Combine(logPath, "ReceivedRequests_.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: outputTemplate,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 90,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();

        // Logger for Tracker
        _trackerLogger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.File(
                path: Path.Combine(logPath, "Tracker_.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: outputTemplate,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 90,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();

        // Logger for Exceptions (with exception detail in template)
        _exceptionLogger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.File(
                path: Path.Combine(logPath, "Exceptions_.txt"),
                rollingInterval: RollingInterval.Day,
                outputTemplate: exceptionTemplate,
                rollOnFileSizeLimit: true,
                retainedFileCountLimit: 90,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();
    }

    /// <summary>
    /// Logs received HTTP requests.
    /// 
    /// HOW TO USE:
    /// ===========
    /// _logger.LogReceivedRequest(
    ///     "POST /api/products - Creating new product",
    ///     nameof(Create),
    ///     new { ProductName = "iPhone", Price = 999.99 }
    /// );
    /// 
    /// OUTPUT:
    /// =======
    /// Time : 2025-01-15 14:30:45.123
    /// Message : POST /api/products - Creating new product
    /// CurrentFunction : Create
    /// AdditionalData : { "productName": "iPhone", "price": 999.99 }
    /// --------------------------------------------------------------------------------------------------
    /// </summary>
    public void LogReceivedRequest(string message, string currentFunction, object? additionalData = null)
    {
        /*
         * FORCONTEXT EXPLAINED:
         * =====================
         * ForContext adds a property to a single log entry.
         * 
         * _requestLogger.ForContext("CurrentFunction", currentFunction)
         *   - Adds CurrentFunction property with the value you pass
         *   - This property is then available in the output template as {CurrentFunction}
         * 
         * You can chain multiple ForContext calls:
         * _logger.ForContext("A", 1).ForContext("B", 2).Information("...");
         */

        var additionalDataStr = additionalData != null
            ? $"AdditionalData : {JsonSerializer.Serialize(additionalData, _jsonOptions)}\n"
            : "";

        _requestLogger
            .ForContext("CurrentFunction", currentFunction)
            .ForContext("AdditionalData", additionalDataStr)
            .Information("{Message}", message);
    }

    /// <summary>
    /// Logs tracking information for code flow.
    /// 
    /// HOW TO USE:
    /// ===========
    /// _logger.LogTracker(
    ///     "Validating product data before save",
    ///     nameof(ValidateProduct),
    ///     new { ValidationRules = new[] { "NameRequired", "PricePositive" } }
    /// );
    /// </summary>
    public void LogTracker(string message, string currentFunction, object? additionalData = null)
    {
        var additionalDataStr = additionalData != null
            ? $"AdditionalData : {JsonSerializer.Serialize(additionalData, _jsonOptions)}\n"
            : "";

        _trackerLogger
            .ForContext("CurrentFunction", currentFunction)
            .ForContext("AdditionalData", additionalDataStr)
            .Information("{Message}", message);
    }

    /// <summary>
    /// Logs exceptions with full details.
    /// 
    /// HOW TO USE:
    /// ===========
    /// try
    /// {
    ///     // Some code that might throw
    /// }
    /// catch (Exception ex)
    /// {
    ///     _logger.LogException(
    ///         "Failed to save product to database",
    ///         nameof(SaveProduct),
    ///         ex,
    ///         new { ProductId = 123, AttemptNumber = 3 }
    ///     );
    ///     throw; // Re-throw if needed
    /// }
    /// </summary>
    public void LogException(string message, string currentFunction, Exception exception, object? additionalData = null)
    {
        var additionalDataStr = additionalData != null
            ? $"AdditionalData : {JsonSerializer.Serialize(additionalData, _jsonOptions)}\n"
            : "";

        // Format exception with stack trace
        var exceptionDetail = FormatException(exception);

        _exceptionLogger
            .ForContext("CurrentFunction", currentFunction)
            .ForContext("AdditionalData", additionalDataStr)
            .ForContext("ExceptionDetail", exceptionDetail)
            .Error("{Message}", message);
    }

    /// <summary>
    /// Formats an exception with all inner exceptions and stack traces.
    /// </summary>
    private string FormatException(Exception ex)
    {
        var result = new System.Text.StringBuilder();
        var currentEx = ex;
        var level = 0;

        while (currentEx != null)
        {
            var indent = new string(' ', level * 2);

            if (level > 0)
            {
                result.AppendLine($"{indent}--- Inner Exception ---");
            }

            result.AppendLine($"{indent}Type: {currentEx.GetType().FullName}");
            result.AppendLine($"{indent}Message: {currentEx.Message}");

            if (!string.IsNullOrWhiteSpace(currentEx.StackTrace))
            {
                result.AppendLine($"{indent}StackTrace:");
                foreach (var line in currentEx.StackTrace.Split('\n'))
                {
                    result.AppendLine($"{indent}  {line.Trim()}");
                }
            }

            currentEx = currentEx.InnerException;
            level++;
        }

        return result.ToString();
    }

    /// <summary>
    /// Disposes all three loggers.
    /// Important: Always dispose Serilog loggers to flush remaining logs to disk.
    /// </summary>
    public void Dispose()
    {
        _requestLogger.Dispose();
        _trackerLogger.Dispose();
        _exceptionLogger.Dispose();
    }
}
