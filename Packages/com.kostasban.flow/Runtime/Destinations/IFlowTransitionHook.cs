using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Hooks into destination transitions without Flow owning presentation.
/// </summary>
public interface IFlowTransitionHook
{
    /// <summary>
    /// Runs before the destination load begins.
    /// </summary>
    /// <param name="destination">Destination being loaded.</param>
    /// <param name="context">Load context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task BeforeTransitionAsync(IFlowDestination destination, FlowLoadContext context, CancellationToken cancellationToken);

    /// <summary>
    /// Runs after the destination load completes successfully.
    /// </summary>
    /// <param name="destination">Destination that was loaded.</param>
    /// <param name="context">Load context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AfterTransitionAsync(IFlowDestination destination, FlowLoadContext context, CancellationToken cancellationToken);
}
