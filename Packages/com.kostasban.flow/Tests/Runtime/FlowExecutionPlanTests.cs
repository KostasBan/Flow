using System;
using System.Linq;
using NUnit.Framework;

namespace KostasBan.Flow.Tests;

public sealed class FlowExecutionPlanTests
{
    [Test]
    public void Create_ProducesDeterministicExecutionOrder()
    {
        FlowExecutionPlan plan = FlowExecutionPlan.Create(new IFlowStep[]
        {
            Step("services", "config"),
            Step("ready", "services"),
            Step("config")
        });

        CollectionAssert.AreEqual(new[] { "config", "services", "ready" }, plan.Steps.Select(step => step.Id.Value).ToArray());
    }

    [Test]
    public void Create_RejectsMissingDependencies()
    {
        FlowPlanValidationException exception = Assert.Throws<FlowPlanValidationException>(() =>
            FlowExecutionPlan.Create(new[] { Step("services", "config") }));

        StringAssert.Contains("missing step 'config'", exception.Message);
    }

    [Test]
    public void Create_DetectsCycles()
    {
        FlowPlanValidationException exception = Assert.Throws<FlowPlanValidationException>(() =>
            FlowExecutionPlan.Create(new[]
            {
                Step("a", "b"),
                Step("b", "a")
            }));

        StringAssert.Contains("cycle", exception.Message);
    }

    private static IFlowStep Step(string id, params string[] dependsOn)
    {
        return new DelegateFlowStep(
            id,
            (context, progress, token) => System.Threading.Tasks.Task.FromResult(FlowStepResult.Success()),
            dependsOn.Select(value => new FlowStepId(value)));
    }
}
