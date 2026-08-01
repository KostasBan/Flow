namespace KostasBan.Flow;

/// <summary>
/// Describes the final state of a Flow run.
/// </summary>
public enum FlowRunStatus
{
    /// <summary>
    /// Every planned step completed successfully.
    /// </summary>
    Succeeded,

    /// <summary>
    /// A step failed or threw an exception.
    /// </summary>
    Failed,

    /// <summary>
    /// The run was canceled by the caller.
    /// </summary>
    Canceled,

    /// <summary>
    /// The run exceeded its configured timeout.
    /// </summary>
    TimedOut
}
