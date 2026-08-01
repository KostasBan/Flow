using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KostasBan.Flow;

/// <summary>
/// Executes validated Flow plans.
/// </summary>
public sealed class FlowRunner
{
    private int isRunning;

    /// <summary>
    /// Executes a plan and returns its final result.
    /// </summary>
    /// <param name="plan">Validated execution plan.</param>
    /// <param name="options">Runner options. Defaults are used when null.</param>
    /// <param name="progress">Optional aggregate progress reporter.</param>
    /// <param name="cancellationToken">Caller cancellation token.</param>
    public async Task<FlowRunResult> RunAsync(
        FlowExecutionPlan plan,
        FlowRunnerOptions options = null,
        IProgress<FlowProgress> progress = null,
        CancellationToken cancellationToken = default)
    {
        if (plan == null)
        {
            throw new ArgumentNullException(nameof(plan));
        }

        if (Interlocked.CompareExchange(ref isRunning, 1, 0) != 0)
        {
            throw new InvalidOperationException("This FlowRunner is already executing a plan.");
        }

        Stopwatch stopwatch = Stopwatch.StartNew();
        options ??= FlowRunnerOptions.Default;

        using CancellationTokenSource timeoutSource = CreateTimeoutSource(options);
        using CancellationTokenSource linkedSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource.Token);

        List<FlowStepId> completed = new List<FlowStepId>();
        ProgressAggregator aggregator = new ProgressAggregator(plan.Steps.Select(step => step.Id), progress);
        FlowStepContext context = new FlowStepContext(DateTimeOffset.UtcNow);

        try
        {
            foreach (IReadOnlyList<IFlowStep> batch in plan.Batches)
            {
                linkedSource.Token.ThrowIfCancellationRequested();

                List<Task<StepExecutionOutcome>> tasks = batch
                    .Select(step => ExecuteStepAsync(step, context, aggregator, linkedSource.Token))
                    .ToList();

                StepExecutionOutcome[] outcomes = await Task.WhenAll(tasks).ConfigureAwait(false);

                foreach (StepExecutionOutcome outcome in outcomes.Where(item => item.Status == StepExecutionStatus.Succeeded).OrderBy(item => item.StepId))
                {
                    completed.Add(outcome.StepId);
                    aggregator.Complete(outcome.StepId);
                }

                StepExecutionOutcome failed = outcomes
                    .Where(item => item.Status == StepExecutionStatus.Failed)
                    .OrderBy(item => item.StepId)
                    .FirstOrDefault();

                if (failed != null)
                {
                    return FlowRunResult.Failed(failed.StepId, failed.Failure, completed, stopwatch.Elapsed);
                }

                if (outcomes.Any(item => item.Status == StepExecutionStatus.Canceled))
                {
                    return CreateCanceledResult(cancellationToken, timeoutSource, completed, stopwatch.Elapsed);
                }
            }

            aggregator.ReportComplete();
            return FlowRunResult.Succeeded(completed, stopwatch.Elapsed);
        }
        catch (OperationCanceledException) when (timeoutSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return FlowRunResult.TimedOut(completed, stopwatch.Elapsed);
        }
        catch (OperationCanceledException)
        {
            return FlowRunResult.Canceled(completed, stopwatch.Elapsed);
        }
        finally
        {
            Interlocked.Exchange(ref isRunning, 0);
        }
    }

    private static CancellationTokenSource CreateTimeoutSource(FlowRunnerOptions options)
    {
        CancellationTokenSource source = new CancellationTokenSource();
        if (options.Timeout.HasValue)
        {
            source.CancelAfter(options.Timeout.Value);
        }

        return source;
    }

    private static FlowRunResult CreateCanceledResult(CancellationToken callerToken, CancellationTokenSource timeoutSource, IReadOnlyList<FlowStepId> completed, TimeSpan elapsed)
    {
        return timeoutSource.IsCancellationRequested && !callerToken.IsCancellationRequested
            ? FlowRunResult.TimedOut(completed, elapsed)
            : FlowRunResult.Canceled(completed, elapsed);
    }

    private static async Task<StepExecutionOutcome> ExecuteStepAsync(
        IFlowStep step,
        FlowStepContext context,
        IProgress<FlowStepProgress> progress,
        CancellationToken cancellationToken)
    {
        try
        {
            progress.Report(FlowStepProgress.Create(step.Id, 0f, $"Starting {step.Id}"));
            FlowStepResult result = await step.ExecuteAsync(context, progress, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();

            if (result == null)
            {
                return StepExecutionOutcome.Failed(step.Id, new FlowFailure("flow.null-result", $"Step '{step.Id}' returned null."));
            }

            return result.Succeeded
                ? StepExecutionOutcome.Succeeded(step.Id)
                : StepExecutionOutcome.Failed(step.Id, result.Failure);
        }
        catch (OperationCanceledException)
        {
            return StepExecutionOutcome.Canceled(step.Id);
        }
        catch (Exception exception)
        {
            return StepExecutionOutcome.Failed(step.Id, FlowFailure.FromException(exception));
        }
    }

    private sealed class ProgressAggregator : IProgress<FlowStepProgress>
    {
        private readonly Dictionary<FlowStepId, float> stepProgress;
        private readonly IProgress<FlowProgress> progress;
        private readonly object gate = new object();
        private float lastOverallProgress;

        public ProgressAggregator(IEnumerable<FlowStepId> stepIds, IProgress<FlowProgress> progress)
        {
            stepProgress = stepIds.ToDictionary(id => id, _ => 0f);
            this.progress = progress;
        }

        public void Report(FlowStepProgress value)
        {
            lock (gate)
            {
                if (!stepProgress.ContainsKey(value.StepId))
                {
                    return;
                }

                stepProgress[value.StepId] = Math.Max(stepProgress[value.StepId], value.Value);
                float overall = stepProgress.Values.Sum() / stepProgress.Count;
                lastOverallProgress = Math.Max(lastOverallProgress, overall);
                progress?.Report(new FlowProgress(lastOverallProgress, value.StepId, value.Message));
            }
        }

        public void Complete(FlowStepId stepId)
        {
            Report(FlowStepProgress.Create(stepId, 1f, $"Completed {stepId}"));
        }

        public void ReportComplete()
        {
            progress?.Report(new FlowProgress(1f, null, "Flow completed."));
        }
    }

    private enum StepExecutionStatus
    {
        Succeeded,
        Failed,
        Canceled
    }

    private sealed class StepExecutionOutcome
    {
        private StepExecutionOutcome(FlowStepId stepId, StepExecutionStatus status, FlowFailure failure)
        {
            StepId = stepId;
            Status = status;
            Failure = failure;
        }

        public FlowStepId StepId { get; }

        public StepExecutionStatus Status { get; }

        public FlowFailure Failure { get; }

        public static StepExecutionOutcome Succeeded(FlowStepId stepId)
        {
            return new StepExecutionOutcome(stepId, StepExecutionStatus.Succeeded, null);
        }

        public static StepExecutionOutcome Failed(FlowStepId stepId, FlowFailure failure)
        {
            return new StepExecutionOutcome(stepId, StepExecutionStatus.Failed, failure);
        }

        public static StepExecutionOutcome Canceled(FlowStepId stepId)
        {
            return new StepExecutionOutcome(stepId, StepExecutionStatus.Canceled, null);
        }
    }
}
