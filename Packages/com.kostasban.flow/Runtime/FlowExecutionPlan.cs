using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace KostasBan.Flow;

/// <summary>
/// A validated deterministic plan for executing Flow steps.
/// </summary>
public sealed class FlowExecutionPlan
{
    private FlowExecutionPlan(IReadOnlyList<IFlowStep> steps, IReadOnlyList<IReadOnlyList<IFlowStep>> batches)
    {
        Steps = steps;
        Batches = batches;
    }

    /// <summary>
    /// Gets all steps in deterministic execution order.
    /// </summary>
    public IReadOnlyList<IFlowStep> Steps { get; }

    /// <summary>
    /// Gets deterministic execution batches. Steps in the same batch have no dependencies on each other.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<IFlowStep>> Batches { get; }

    /// <summary>
    /// Validates and creates an execution plan.
    /// </summary>
    /// <param name="steps">Steps to include in the plan.</param>
    public static FlowExecutionPlan Create(IEnumerable<IFlowStep> steps)
    {
        if (steps == null)
        {
            throw new ArgumentNullException(nameof(steps));
        }

        List<IFlowStep> stepList = steps.ToList();
        if (stepList.Count == 0)
        {
            throw new FlowPlanValidationException(new[] { "A Flow execution plan must contain at least one step." });
        }

        Dictionary<FlowStepId, IFlowStep> byId = new Dictionary<FlowStepId, IFlowStep>();
        List<string> errors = new List<string>();

        foreach (IFlowStep step in stepList)
        {
            if (step == null)
            {
                errors.Add("A Flow execution plan cannot contain null steps.");
                continue;
            }

            if (byId.ContainsKey(step.Id))
            {
                errors.Add($"Duplicate step identifier: {step.Id}");
                continue;
            }

            byId.Add(step.Id, step);
        }

        foreach (IFlowStep step in stepList.Where(s => s != null))
        {
            foreach (FlowStepId dependencyId in step.DependsOn ?? Array.Empty<FlowStepId>())
            {
                if (!byId.ContainsKey(dependencyId))
                {
                    errors.Add($"Step '{step.Id}' depends on missing step '{dependencyId}'.");
                }
            }
        }

        if (errors.Count > 0)
        {
            throw new FlowPlanValidationException(errors);
        }

        PlanBuildResult result = BuildBatches(byId);
        if (result.Errors.Count > 0)
        {
            throw new FlowPlanValidationException(result.Errors);
        }

        return new FlowExecutionPlan(
            new ReadOnlyCollection<IFlowStep>(result.OrderedSteps),
            new ReadOnlyCollection<IReadOnlyList<IFlowStep>>(result.Batches));
    }

    private static PlanBuildResult BuildBatches(IReadOnlyDictionary<FlowStepId, IFlowStep> byId)
    {
        Dictionary<FlowStepId, int> remainingDependencyCounts = byId.ToDictionary(pair => pair.Key, pair => GetDependencies(pair.Value).Count);
        Dictionary<FlowStepId, List<FlowStepId>> dependents = byId.Keys.ToDictionary(id => id, _ => new List<FlowStepId>());

        foreach (IFlowStep step in byId.Values)
        {
            foreach (FlowStepId dependencyId in GetDependencies(step))
            {
                dependents[dependencyId].Add(step.Id);
            }
        }

        List<IFlowStep> orderedSteps = new List<IFlowStep>();
        List<IReadOnlyList<IFlowStep>> batches = new List<IReadOnlyList<IFlowStep>>();
        SortedSet<FlowStepId> ready = new SortedSet<FlowStepId>(remainingDependencyCounts.Where(pair => pair.Value == 0).Select(pair => pair.Key));

        while (ready.Count > 0)
        {
            List<FlowStepId> batchIds = ready.ToList();
            ready.Clear();

            List<IFlowStep> batch = batchIds.Select(id => byId[id]).ToList();
            batches.Add(new ReadOnlyCollection<IFlowStep>(batch));
            orderedSteps.AddRange(batch);

            foreach (FlowStepId id in batchIds)
            {
                foreach (FlowStepId dependentId in dependents[id].OrderBy(item => item))
                {
                    remainingDependencyCounts[dependentId]--;
                    if (remainingDependencyCounts[dependentId] == 0)
                    {
                        ready.Add(dependentId);
                    }
                }
            }
        }

        if (orderedSteps.Count == byId.Count)
        {
            return new PlanBuildResult(orderedSteps, batches, Array.Empty<string>());
        }

        string remaining = string.Join(", ", remainingDependencyCounts.Where(pair => pair.Value > 0).Select(pair => pair.Key.ToString()).OrderBy(value => value, StringComparer.Ordinal));
        return new PlanBuildResult(orderedSteps, batches, new[] { $"Flow step dependency cycle detected. Remaining steps: {remaining}" });
    }

    private static IReadOnlyCollection<FlowStepId> GetDependencies(IFlowStep step)
    {
        return step.DependsOn ?? Array.Empty<FlowStepId>();
    }

    private sealed class PlanBuildResult
    {
        public PlanBuildResult(List<IFlowStep> orderedSteps, List<IReadOnlyList<IFlowStep>> batches, IReadOnlyList<string> errors)
        {
            OrderedSteps = orderedSteps;
            Batches = batches;
            Errors = errors;
        }

        public List<IFlowStep> OrderedSteps { get; }

        public List<IReadOnlyList<IFlowStep>> Batches { get; }

        public IReadOnlyList<string> Errors { get; }
    }
}
