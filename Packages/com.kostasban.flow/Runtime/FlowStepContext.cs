using System;
using System.Collections.Generic;

namespace KostasBan.Flow;

/// <summary>
/// Provides contextual information to a Flow step.
/// </summary>
public sealed class FlowStepContext
{
    /// <summary>
    /// Creates a new step context.
    /// </summary>
    /// <param name="startedAtUtc">The run start time in UTC.</param>
    /// <param name="properties">Optional shared read-only run properties.</param>
    public FlowStepContext(DateTimeOffset startedAtUtc, IReadOnlyDictionary<string, object> properties = null)
    {
        StartedAtUtc = startedAtUtc;
        Properties = properties ?? new Dictionary<string, object>();
    }

    /// <summary>
    /// Gets the run start time in UTC.
    /// </summary>
    public DateTimeOffset StartedAtUtc { get; }

    /// <summary>
    /// Gets shared read-only run properties.
    /// </summary>
    public IReadOnlyDictionary<string, object> Properties { get; }
}
