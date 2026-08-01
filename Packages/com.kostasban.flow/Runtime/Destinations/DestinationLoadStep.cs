using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Loads a destination as part of a Flow execution plan.
/// </summary>
public sealed class DestinationLoadStep : IFlowStep
{
    private readonly IFlowDestination destination;
    private readonly IFlowLoader loader;
    private readonly IReadOnlyList<IFlowTransitionHook> hooks;

    /// <summary>
    /// Creates a destination load step.
    /// </summary>
    /// <param name="id">Stable step identifier.</param>
    /// <param name="destination">Destination to load.</param>
    /// <param name="loader">Loader provider.</param>
    /// <param name="hooks">Optional transition hooks.</param>
    /// <param name="dependsOn">Optional dependencies.</param>
    public DestinationLoadStep(
        FlowStepId id,
        IFlowDestination destination,
        IFlowLoader loader,
        IEnumerable<IFlowTransitionHook> hooks = null,
        IEnumerable<FlowStepId> dependsOn = null)
    {
        Id = id;
        this.destination = destination ?? throw new ArgumentNullException(nameof(destination));
        this.loader = loader ?? throw new ArgumentNullException(nameof(loader));
        this.hooks = (hooks ?? Enumerable.Empty<IFlowTransitionHook>()).ToArray();
        DependsOn = (dependsOn ?? Enumerable.Empty<FlowStepId>()).ToArray();
    }

    /// <inheritdoc />
    public FlowStepId Id { get; }

    /// <inheritdoc />
    public IReadOnlyCollection<FlowStepId> DependsOn { get; }

    /// <summary>
    /// Gets the destination to load.
    /// </summary>
    public IFlowDestination Destination => destination;

    /// <inheritdoc />
    public async Task<FlowStepResult> ExecuteAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken)
    {
        if (!loader.CanLoad(destination))
        {
            return FlowStepResult.Failed(new FlowFailure("flow.loader-unavailable", $"Loader cannot load destination '{destination.Id}'."));
        }

        FlowLoadContext loadContext = new FlowLoadContext(Id, context);
        foreach (IFlowTransitionHook hook in hooks)
        {
            await hook.BeforeTransitionAsync(destination, loadContext, cancellationToken).ConfigureAwait(false);
        }

        progress.Report(FlowStepProgress.Create(Id, 0.05f, $"Loading {destination.DisplayName}"));
        FlowStepResult result = await loader.LoadAsync(destination, loadContext, progress, cancellationToken).ConfigureAwait(false);
        if (result == null || !result.Succeeded)
        {
            return result ?? FlowStepResult.Failed(new FlowFailure("flow.null-result", $"Loader returned null for destination '{destination.Id}'."));
        }

        foreach (IFlowTransitionHook hook in hooks)
        {
            await hook.AfterTransitionAsync(destination, loadContext, cancellationToken).ConfigureAwait(false);
        }

        progress.Report(FlowStepProgress.Create(Id, 1f, $"Loaded {destination.DisplayName}"));
        return FlowStepResult.Success();
    }
}
