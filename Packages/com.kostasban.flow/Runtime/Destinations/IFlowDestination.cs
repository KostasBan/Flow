namespace KostasBan.Flow;

/// <summary>
/// Describes a destination that Flow can load through a provider.
/// </summary>
public interface IFlowDestination
{
    /// <summary>
    /// Gets a stable destination identifier.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Gets a display name suitable for progress messages.
    /// </summary>
    string DisplayName { get; }
}
