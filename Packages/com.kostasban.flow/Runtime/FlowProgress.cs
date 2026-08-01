namespace KostasBan.Flow;

/// <summary>
/// Reports aggregated Flow progress across a running plan.
/// </summary>
public readonly struct FlowProgress
{
    /// <summary>
    /// Creates an aggregate progress report.
    /// </summary>
    /// <param name="overallProgress">Overall progress in the range 0 to 1.</param>
    /// <param name="activeStepId">The step that most recently reported progress.</param>
    /// <param name="message">Optional progress message.</param>
    public FlowProgress(float overallProgress, FlowStepId? activeStepId, string message)
    {
        OverallProgress = overallProgress;
        ActiveStepId = activeStepId;
        Message = message ?? string.Empty;
    }

    /// <summary>
    /// Gets the overall progress in the range 0 to 1.
    /// </summary>
    public float OverallProgress { get; }

    /// <summary>
    /// Gets the step that most recently reported progress.
    /// </summary>
    public FlowStepId? ActiveStepId { get; }

    /// <summary>
    /// Gets an optional progress message.
    /// </summary>
    public string Message { get; }
}
