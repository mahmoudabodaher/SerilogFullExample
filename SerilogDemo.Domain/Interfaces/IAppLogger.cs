using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Domain.Interfaces;

/// <summary>
/// Custom application logger interface.
/// 
/// WHY IN DOMAIN LAYER?
/// ====================
/// The Domain layer is the CORE of the application - it has NO dependencies on other layers.
/// By placing IAppLogger here, ALL other layers can reference it:
/// - Infrastructure implements it (with Serilog)
/// - Application uses it (for business logic logging)
/// - API uses it (for request/response logging)
/// 
/// This follows the Dependency Inversion Principle (DIP):
/// High-level modules (Application, API) depend on abstractions (IAppLogger),
/// not on low-level modules (Infrastructure/Serilog implementation).
/// 
/// YOUR 3 LOGGING FUNCTIONS:
/// =========================
/// 1. LogReceivedRequest - For logging incoming HTTP requests (use in middleware/controllers)
/// 2. LogTracker - For tracking code execution flow (use anywhere in your code)
/// 3. LogException - For logging exceptions (use in catch blocks)
/// </summary>
public interface IAppLogger
{
    /// <summary>
    /// Logs received HTTP requests.
    /// Use this in middleware or at the beginning of controller actions.
    /// Writes to: wwwroot/Logs/ReceivedRequests_yyyy_MM_dd.txt
    /// </summary>
    /// <param name="message">Description of the request or custom message</param>
    /// <param name="currentFunction">The function/method name where logging occurs</param>
    /// <param name="additionalData">Optional: Any additional data to log (will be serialized)</param>
    void LogReceivedRequest(string message, string currentFunction, object? additionalData = null);

    /// <summary>
    /// Logs tracking information for code execution flow.
    /// Use this anywhere in your code to track execution path.
    /// Writes to: wwwroot/Logs/Tracker_yyyy_MM_dd.txt
    /// </summary>
    /// <param name="message">What's happening at this point in the code</param>
    /// <param name="currentFunction">The function/method name where logging occurs</param>
    /// <param name="additionalData">Optional: Any additional data to log (will be serialized)</param>
    void LogTracker(string message, string currentFunction, object? additionalData = null);

    /// <summary>
    /// Logs exceptions with full stack trace.
    /// Use this in catch blocks to log errors.
    /// Writes to: wwwroot/Logs/Exceptions_yyyy_MM_dd.txt
    /// </summary>
    /// <param name="message">Description of what was happening when the exception occurred</param>
    /// <param name="currentFunction">The function/method name where the exception was caught</param>
    /// <param name="exception">The exception object to log</param>
    /// <param name="additionalData">Optional: Any additional context data</param>
    void LogException(string message, string currentFunction, Exception exception, object? additionalData = null);
}
