using System;

namespace KostasBan.Flow;

/// <summary>
/// Describes a structured Flow failure.
/// </summary>
public sealed class FlowFailure
{
    /// <summary>
    /// Creates a new failure.
    /// </summary>
    /// <param name="code">A stable failure code.</param>
    /// <param name="message">A human-readable failure message.</param>
    /// <param name="exception">Optional source exception.</param>
    public FlowFailure(string code, string message, Exception exception = null)
    {
        Code = string.IsNullOrWhiteSpace(code) ? "flow.failure" : code;
        Message = string.IsNullOrWhiteSpace(message) ? "Flow failed." : message;
        Exception = exception;
    }

    /// <summary>
    /// Gets a stable failure code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets a human-readable failure message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the source exception, when one was captured.
    /// </summary>
    public Exception Exception { get; }

    /// <summary>
    /// Creates a failure from an exception.
    /// </summary>
    /// <param name="exception">The source exception.</param>
    public static FlowFailure FromException(Exception exception)
    {
        if (exception == null)
        {
            throw new ArgumentNullException(nameof(exception));
        }

        return new FlowFailure("flow.exception", exception.Message, exception);
    }
}
