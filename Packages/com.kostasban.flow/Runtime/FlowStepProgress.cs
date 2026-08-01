using System;

namespace KostasBan.Flow;

/// <summary>
/// Reports progress for a single Flow step.
/// </summary>
public readonly struct FlowStepProgress
{
    private FlowStepProgress(FlowStepId stepId, float value, string message)
    {
        StepId = stepId;
        Value = Clamp01(value);
        Message = message ?? string.Empty;
    }

    /// <summary>
    /// Gets the reporting step identifier.
    /// </summary>
    public FlowStepId StepId { get; }

    /// <summary>
    /// Gets the step progress in the range 0 to 1.
    /// </summary>
    public float Value { get; }

    /// <summary>
    /// Gets an optional progress message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Creates a progress report.
    /// </summary>
    /// <param name="stepId">The reporting step identifier.</param>
    /// <param name="value">Progress in the range 0 to 1.</param>
    /// <param name="message">Optional progress message.</param>
    public static FlowStepProgress Create(FlowStepId stepId, float value, string message = "")
    {
        return new FlowStepProgress(stepId, value, message);
    }

    private static float Clamp01(float value)
    {
        if (float.IsNaN(value))
        {
            return 0f;
        }

        return Math.Max(0f, Math.Min(1f, value));
    }
}
