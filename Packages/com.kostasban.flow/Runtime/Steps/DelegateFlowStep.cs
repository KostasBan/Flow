using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// A Flow step backed by a delegate.
/// </summary>
public sealed class DelegateFlowStep : IFlowStep
{
    private readonly Func<FlowStepContext, IProgress<FlowStepProgress>, CancellationToken, Task<FlowStepResult>> execute;

    /// <summary>
    /// Creates a delegate-backed step.
    /// </summary>
    /// <param name="id">Stable step identifier.</param>
    /// <param name="execute">Delegate to execute.</param>
    /// <param name="dependsOn">Optional dependencies.</param>
    public DelegateFlowStep(
        FlowStepId id,
        Func<FlowStepContext, IProgress<FlowStepProgress>, CancellationToken, Task<FlowStepResult>> execute,
        IEnumerable<FlowStepId> dependsOn = null)
    {
        Id = id;
        this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
        DependsOn = (dependsOn ?? Enumerable.Empty<FlowStepId>()).ToArray();
    }

    /// <inheritdoc />
    public FlowStepId Id { get; }

    /// <inheritdoc />
    public IReadOnlyCollection<FlowStepId> DependsOn { get; }

    /// <inheritdoc />
    public Task<FlowStepResult> ExecuteAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken)
    {
        return execute(context, progress, cancellationToken);
    }
}
