using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Represents one asynchronous unit of Flow lifecycle work.
/// </summary>
public interface IFlowStep
{
    /// <summary>
    /// Gets the stable step identifier.
    /// </summary>
    FlowStepId Id { get; }

    /// <summary>
    /// Gets identifiers for steps that must complete before this step can run.
    /// </summary>
    IReadOnlyCollection<FlowStepId> DependsOn { get; }

    /// <summary>
    /// Executes the step.
    /// </summary>
    /// <param name="context">The current run context.</param>
    /// <param name="progress">Step progress reporter.</param>
    /// <param name="cancellationToken">Cancellation token for the step.</param>
    Task<FlowStepResult> ExecuteAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken);
}
