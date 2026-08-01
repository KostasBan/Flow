using System;
using System.Collections.Generic;
using System.Linq;

namespace KostasBan.Flow;

/// <summary>
/// Thrown when a Flow execution plan cannot be created.
/// </summary>
public sealed class FlowPlanValidationException : Exception
{
    /// <summary>
    /// Creates a validation exception.
    /// </summary>
    /// <param name="errors">Validation errors.</param>
    public FlowPlanValidationException(IEnumerable<string> errors)
        : base(CreateMessage(errors))
    {
        Errors = errors?.ToArray() ?? Array.Empty<string>();
    }

    /// <summary>
    /// Gets validation errors.
    /// </summary>
    public IReadOnlyList<string> Errors { get; }

    private static string CreateMessage(IEnumerable<string> errors)
    {
        string[] errorArray = errors?.ToArray() ?? Array.Empty<string>();
        return errorArray.Length == 0 ? "Flow execution plan validation failed." : string.Join(Environment.NewLine, errorArray);
    }
}
