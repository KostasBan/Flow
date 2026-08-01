using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace KostasBan.Flow.Tests;

public sealed class FlowRunnerTests
{
    [Test]
    public async Task RunAsync_AggregatesProgressWithoutMovingBackwards()
    {
        List<float> progressValues = new List<float>();
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new IFlowStep[]
        {
            new DelegateFlowStep("first", async (context, progress, token) =>
            {
                progress.Report(FlowStepProgress.Create("first", 0.8f));
                progress.Report(FlowStepProgress.Create("first", 0.2f));
                await Task.CompletedTask;
                return FlowStepResult.Success();
            }),
            new DelegateFlowStep("second", async (context, progress, token) =>
            {
                progress.Report(FlowStepProgress.Create("second", 1f));
                await Task.CompletedTask;
                return FlowStepResult.Success();
            }, new[] { new FlowStepId("first") })
        });

        FlowRunResult result = await new FlowRunner().RunAsync(
            plan,
            FlowRunnerOptions.Default,
            new Progress<FlowProgress>(item => progressValues.Add(item.OverallProgress)));

        Assert.AreEqual(FlowRunStatus.Succeeded, result.Status);
        Assert.IsTrue(progressValues.Zip(progressValues.Skip(1), (left, right) => right >= left).All(value => value));
    }

    [Test]
    public async Task RunAsync_ReportsCancellation()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[] { new DelayFlowStep("wait", TimeSpan.FromSeconds(5)) });
        using CancellationTokenSource source = new CancellationTokenSource(TimeSpan.FromMilliseconds(20));

        FlowRunResult result = await new FlowRunner().RunAsync(plan, FlowRunnerOptions.Default, cancellationToken: source.Token);

        Assert.AreEqual(FlowRunStatus.Canceled, result.Status);
    }

    [Test]
    public async Task RunAsync_ReportsTimeout()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[] { new DelayFlowStep("wait", TimeSpan.FromSeconds(5)) });

        FlowRunResult result = await new FlowRunner().RunAsync(plan, new FlowRunnerOptions { Timeout = TimeSpan.FromMilliseconds(20) });

        Assert.AreEqual(FlowRunStatus.TimedOut, result.Status);
    }

    [Test]
    public async Task RunAsync_PropagatesFailure()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[]
        {
            new DelegateFlowStep("fail", (context, progress, token) =>
                Task.FromResult(FlowStepResult.Failed(new FlowFailure("test.failure", "Expected failure."))))
        });

        FlowRunResult result = await new FlowRunner().RunAsync(plan);

        Assert.AreEqual(FlowRunStatus.Failed, result.Status);
        Assert.AreEqual(new FlowStepId("fail"), result.FailedStepId);
        Assert.AreEqual("test.failure", result.Failure.Code);
    }

    [Test]
    public async Task RunAsync_CapturesThrownExceptions()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[]
        {
            new DelegateFlowStep("throw", (context, progress, token) => throw new InvalidOperationException("Expected exception."))
        });

        FlowRunResult result = await new FlowRunner().RunAsync(plan);

        Assert.AreEqual(FlowRunStatus.Failed, result.Status);
        Assert.AreEqual(new FlowStepId("throw"), result.FailedStepId);
        Assert.IsInstanceOf<InvalidOperationException>(result.Failure.Exception);
    }

    [Test]
    public async Task RunAsync_AllowsRetryThroughNewExecution()
    {
        int attempts = 0;
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[]
        {
            new DelegateFlowStep("unstable", (context, progress, token) =>
            {
                attempts++;
                return Task.FromResult(attempts == 1
                    ? FlowStepResult.Failed(new FlowFailure("test.once", "First attempt fails."))
                    : FlowStepResult.Success());
            })
        });

        FlowRunner runner = new FlowRunner();
        FlowRunResult first = await runner.RunAsync(plan);
        FlowRunResult second = await runner.RunAsync(plan);

        Assert.AreEqual(FlowRunStatus.Failed, first.Status);
        Assert.AreEqual(FlowRunStatus.Succeeded, second.Status);
    }

    [Test]
    public void RunAsync_PreventsOverlappingRuns()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new[] { new DelayFlowStep("wait", TimeSpan.FromMilliseconds(100)) });
        FlowRunner runner = new FlowRunner();
        Task<FlowRunResult> first = runner.RunAsync(plan);

        Assert.ThrowsAsync<InvalidOperationException>(() => runner.RunAsync(plan));

        first.GetAwaiter().GetResult();
    }
}
