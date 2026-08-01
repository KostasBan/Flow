using System;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Loads Flow destinations.
/// </summary>
public interface IFlowLoader
{
    /// <summary>
    /// Returns whether this loader can load the destination.
    /// </summary>
    /// <param name="destination">Destination to inspect.</param>
    bool CanLoad(IFlowDestination destination);

    /// <summary>
    /// Loads a destination.
    /// </summary>
    /// <param name="destination">Destination to load.</param>
    /// <param name="context">Load context.</param>
    /// <param name="progress">Step progress reporter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<FlowStepResult> LoadAsync(IFlowDestination destination, FlowLoadContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken);
}
