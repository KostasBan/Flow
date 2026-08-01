using System;

namespace KostasBan.Flow;

/// <summary>
/// Describes a Unity scene destination without binding Flow core to a specific loader.
/// </summary>
public sealed class UnitySceneDestination : IFlowDestination
{
    /// <summary>
    /// Creates a scene destination.
    /// </summary>
    /// <param name="sceneName">Scene name from Build Settings.</param>
    public UnitySceneDestination(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            throw new ArgumentException("Scene name cannot be empty.", nameof(sceneName));
        }

        SceneName = sceneName;
    }

    /// <summary>
    /// Gets the scene name from Build Settings.
    /// </summary>
    public string SceneName { get; }

    /// <inheritdoc />
    public string Id => SceneName;

    /// <inheritdoc />
    public string DisplayName => SceneName;
}
