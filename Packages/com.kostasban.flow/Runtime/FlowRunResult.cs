using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace KostasBan.Flow;

/// <summary>
/// Describes the result of executing a Flow plan.
/// </summary>
public sealed class FlowRunResult
{
    private FlowRunResult(FlowRunStatus status, FlowStepId? failedStepId, FlowFailure failure, IReadOnlyList<FlowStepId> completedStepIds, TimeSpan duration)
    {
        Status = status;
        FailedStepId = failedStepId;
        Failure = failure;
        CompletedStepIds = completedStepIds;
        Duration = duration;
    }

    /// <summary>
    /// Gets the final run status.
    /// </summary>
    public FlowRunStatus Status { get; }

    /// <summary>
    /// Gets the step that failed, when available.
    /// </summary>
    public FlowStepId? FailedStepId { get; }

    /// <summary>
    /// Gets failure details, when available.
    /// </summary>
    public FlowFailure Failure { get; }

    /// <summary>
    /// Gets steps that completed successfully before the run ended.
    /// </summary>
    public IReadOnlyList<FlowStepId> CompletedStepIds { get; }

    /// <summary>
    /// Gets the total run duration.
    /// </summary>
    public TimeSpan Duration { get; }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    public static FlowRunResult Succeeded(IReadOnlyList<FlowStepId> completedStepIds, TimeSpan duration)
    {
        return new FlowRunResult(FlowRunStatus.Succeeded, null, null, Copy(completedStepIds), duration);
    }

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    public static FlowRunResult Failed(FlowStepId stepId, FlowFailure failure, IReadOnlyList<FlowStepId> completedStepIds, TimeSpan duration)
    {
        return new FlowRunResult(FlowRunStatus.Failed, stepId, failure, Copy(completedStepIds), duration);
    }

    /// <summary>
    /// Creates a canceled result.
    /// </summary>
    public static FlowRunResult Canceled(IReadOnlyList<FlowStepId> completedStepIds, TimeSpan duration)
    {
        return new FlowRunResult(FlowRunStatus.Canceled, null, new FlowFailure("flow.canceled", "Flow run was canceled."), Copy(completedStepIds), duration);
    }

    /// <summary>
    /// Creates a timeout result.
    /// </summary>
    public static FlowRunResult TimedOut(IReadOnlyList<FlowStepId> completedStepIds, TimeSpan duration)
    {
        return new FlowRunResult(FlowRunStatus.TimedOut, null, new FlowFailure("flow.timeout", "Flow run timed out."), Copy(completedStepIds), duration);
    }

    private static IReadOnlyList<FlowStepId> Copy(IReadOnlyList<FlowStepId> completedStepIds)
    {
        return new ReadOnlyCollection<FlowStepId>(new List<FlowStepId>(completedStepIds ?? Array.Empty<FlowStepId>()));
    }
}
