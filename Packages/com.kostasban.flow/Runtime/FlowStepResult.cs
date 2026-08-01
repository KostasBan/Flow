namespace KostasBan.Flow;

/// <summary>
/// Represents the result of executing one Flow step.
/// </summary>
public sealed class FlowStepResult
{
    private FlowStepResult(bool succeeded, FlowFailure failure)
    {
        Succeeded = succeeded;
        Failure = failure;
    }

    /// <summary>
    /// Gets whether the step succeeded.
    /// </summary>
    public bool Succeeded { get; }

    /// <summary>
    /// Gets failure information when the step did not succeed.
    /// </summary>
    public FlowFailure Failure { get; }

    /// <summary>
    /// Creates a successful step result.
    /// </summary>
    public static FlowStepResult Success()
    {
        return new FlowStepResult(true, null);
    }

    /// <summary>
    /// Creates a failed step result.
    /// </summary>
    /// <param name="failure">Failure information.</param>
    public static FlowStepResult Failed(FlowFailure failure)
    {
        return new FlowStepResult(false, failure ?? new FlowFailure("flow.failure", "Step failed."));
    }
}
