using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// A simple delay step useful for tests, demos, and placeholder lifecycle work.
/// </summary>
public sealed class DelayFlowStep : IFlowStep
{
    /// <summary>
    /// Creates a delay step.
    /// </summary>
    /// <param name="id">Stable step identifier.</param>
    /// <param name="duration">Delay duration.</param>
    /// <param name="dependsOn">Optional dependencies.</param>
    public DelayFlowStep(FlowStepId id, TimeSpan duration, IEnumerable<FlowStepId> dependsOn = null)
    {
        Id = id;
        Duration = duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
        DependsOn = (dependsOn ?? Enumerable.Empty<FlowStepId>()).ToArray();
    }

    /// <inheritdoc />
    public FlowStepId Id { get; }

    /// <summary>
    /// Gets the delay duration.
    /// </summary>
    public TimeSpan Duration { get; }

    /// <inheritdoc />
    public IReadOnlyCollection<FlowStepId> DependsOn { get; }

    /// <inheritdoc />
    public async Task<FlowStepResult> ExecuteAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken)
    {
        progress.Report(FlowStepProgress.Create(Id, 0f, $"Waiting {Id}"));
        await Task.Delay(Duration, cancellationToken).ConfigureAwait(false);
        progress.Report(FlowStepProgress.Create(Id, 1f, $"Finished {Id}"));
        return FlowStepResult.Success();
    }
}
