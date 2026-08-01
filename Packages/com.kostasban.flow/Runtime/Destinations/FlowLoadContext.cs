namespace KostasBan.Flow;

/// <summary>
/// Provides context for a destination load operation.
/// </summary>
public sealed class FlowLoadContext
{
    /// <summary>
    /// Creates a destination load context.
    /// </summary>
    /// <param name="stepId">The step performing the load.</param>
    /// <param name="runContext">The current run context.</param>
    public FlowLoadContext(FlowStepId stepId, FlowStepContext runContext)
    {
        StepId = stepId;
        RunContext = runContext;
    }

    /// <summary>
    /// Gets the step performing the load.
    /// </summary>
    public FlowStepId StepId { get; }

    /// <summary>
    /// Gets the current run context.
    /// </summary>
    public FlowStepContext RunContext { get; }
}
