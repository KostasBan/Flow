using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Executes child steps sequentially as one plan step.
/// </summary>
public sealed class SequenceFlowStep : IFlowStep
{
    private readonly IReadOnlyList<IFlowStep> children;

    /// <summary>
    /// Creates a sequence step.
    /// </summary>
    /// <param name="id">Stable step identifier.</param>
    /// <param name="children">Child steps to execute in order.</param>
    /// <param name="dependsOn">Optional dependencies for the sequence itself.</param>
    public SequenceFlowStep(FlowStepId id, IEnumerable<IFlowStep> children, IEnumerable<FlowStepId> dependsOn = null)
    {
        Id = id;
        this.children = (children ?? throw new ArgumentNullException(nameof(children))).ToArray();
        DependsOn = (dependsOn ?? Enumerable.Empty<FlowStepId>()).ToArray();

        if (this.children.Count == 0)
        {
            throw new ArgumentException("A sequence step must contain at least one child step.", nameof(children));
        }
    }

    /// <inheritdoc />
    public FlowStepId Id { get; }

    /// <inheritdoc />
    public IReadOnlyCollection<FlowStepId> DependsOn { get; }

    /// <summary>
    /// Gets child steps in sequence order.
    /// </summary>
    public IReadOnlyList<IFlowStep> Children => children;

    /// <inheritdoc />
    public async Task<FlowStepResult> ExecuteAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken)
    {
        for (int i = 0; i < children.Count; i++)
        {
            IFlowStep child = children[i];
            FlowStepResult result = await child.ExecuteAsync(context, progress, cancellationToken).ConfigureAwait(false);
            if (result == null || !result.Succeeded)
            {
                return result ?? FlowStepResult.Failed(new FlowFailure("flow.null-result", $"Child step '{child.Id}' returned null."));
            }

            float sequenceProgress = (i + 1f) / children.Count;
            progress.Report(FlowStepProgress.Create(Id, sequenceProgress, $"Completed {child.Id}"));
        }

        return FlowStepResult.Success();
    }
}
