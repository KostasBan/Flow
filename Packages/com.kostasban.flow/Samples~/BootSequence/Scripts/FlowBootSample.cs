using System;
using System.Threading;
using System.Threading.Tasks;
using KostasBan.Flow;
using UnityEngine;

namespace KostasBan.Flow.Samples;

public sealed class FlowBootSample : MonoBehaviour
{
    [SerializeField] private string destinationSceneName = "SampleDestination";
    [SerializeField] private bool simulateFailureOnFirstRun;

    private readonly FlowRunner runner = new FlowRunner();
    private CancellationTokenSource cancellationSource;
    private bool failureConsumed;

    public float Progress { get; private set; }

    public string Status { get; private set; }

    private async void Start()
    {
        await RunBootSequenceAsync();
    }

    public async Task RunBootSequenceAsync()
    {
        cancellationSource?.Dispose();
        cancellationSource = new CancellationTokenSource();

        IFlowStep[] steps =
        {
            new DelayFlowStep("read-config", TimeSpan.FromMilliseconds(250)),
            new DelayFlowStep("initialize-services", TimeSpan.FromMilliseconds(250), new[] { new FlowStepId("read-config") }),
            new DelegateFlowStep("warm-cache", WarmCacheAsync, new[] { new FlowStepId("initialize-services") }),
            new DestinationLoadStep(
                "load-destination",
                new UnitySceneDestination(destinationSceneName),
                new UnitySceneLoader(),
                dependsOn: new[] { new FlowStepId("warm-cache") })
        };

        FlowExecutionPlan plan = FlowExecutionPlan.Create(steps);
        FlowRunResult result = await runner.RunAsync(
            plan,
            new FlowRunnerOptions { Timeout = TimeSpan.FromSeconds(30) },
            new Progress<FlowProgress>(OnProgress),
            cancellationSource.Token);

        Status = result.Status.ToString();
        Debug.Log($"Flow sample finished with {result.Status}");
    }

    public void CancelBoot()
    {
        cancellationSource?.Cancel();
    }

    public Task RetryBootAsync()
    {
        return RunBootSequenceAsync();
    }

    private Task<FlowStepResult> WarmCacheAsync(FlowStepContext context, IProgress<FlowStepProgress> progress, CancellationToken token)
    {
        progress.Report(FlowStepProgress.Create("warm-cache", 0.5f, "Warming cache"));

        if (simulateFailureOnFirstRun && !failureConsumed)
        {
            failureConsumed = true;
            return Task.FromResult(FlowStepResult.Failed(new FlowFailure("sample.failure", "Simulated first-run failure.")));
        }

        progress.Report(FlowStepProgress.Create("warm-cache", 1f, "Cache warm"));
        return Task.FromResult(FlowStepResult.Success());
    }

    private void OnProgress(FlowProgress progress)
    {
        Progress = progress.OverallProgress;
        Status = progress.Message;
        Debug.Log($"{Progress:P0} {Status}");
    }
}
