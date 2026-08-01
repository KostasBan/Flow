using System;

namespace KostasBan.Flow;

/// <summary>
/// Configures Flow plan execution.
/// </summary>
public sealed class FlowRunnerOptions
{
    /// <summary>
    /// Creates default runner options.
    /// </summary>
    public static FlowRunnerOptions Default => new FlowRunnerOptions();

    /// <summary>
    /// Gets or sets the optional run timeout.
    /// </summary>
    public TimeSpan? Timeout { get; set; }
}
