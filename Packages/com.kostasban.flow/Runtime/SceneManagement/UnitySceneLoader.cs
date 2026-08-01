using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KostasBan.Flow;

/// <summary>
/// Loads <see cref="UnitySceneDestination"/> values through Unity's SceneManager.
/// </summary>
public sealed class UnitySceneLoader : IFlowLoader
{
    private readonly LoadSceneMode loadSceneMode;

    /// <summary>
    /// Creates a Unity scene loader.
    /// </summary>
    /// <param name="loadSceneMode">Scene loading mode.</param>
    public UnitySceneLoader(LoadSceneMode loadSceneMode = LoadSceneMode.Single)
    {
        this.loadSceneMode = loadSceneMode;
    }

    /// <inheritdoc />
    public bool CanLoad(IFlowDestination destination)
    {
        return destination is UnitySceneDestination sceneDestination && !string.IsNullOrWhiteSpace(sceneDestination.SceneName);
    }

    /// <inheritdoc />
    public async Task<FlowStepResult> LoadAsync(IFlowDestination destination, FlowLoadContext context, IProgress<FlowStepProgress> progress, CancellationToken cancellationToken)
    {
        if (destination is not UnitySceneDestination sceneDestination)
        {
            return FlowStepResult.Failed(new FlowFailure("flow.scene.unsupported-destination", "UnitySceneLoader can only load UnitySceneDestination values."));
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneDestination.SceneName, loadSceneMode);
        if (operation == null)
        {
            return FlowStepResult.Failed(new FlowFailure("flow.scene.load-not-started", $"Unity could not start loading scene '{sceneDestination.SceneName}'."));
        }

        while (!operation.isDone)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report(FlowStepProgress.Create(context.StepId, operation.progress, $"Loading {sceneDestination.DisplayName}"));
            await Task.Yield();
        }

        progress.Report(FlowStepProgress.Create(context.StepId, 1f, $"Loaded {sceneDestination.DisplayName}"));
        return FlowStepResult.Success();
    }
}
