# Flow

Flow is an early development Unity 6 package for application boot, initialization, scene or content loading, and transition orchestration.

It helps projects replace large bootstrap `MonoBehaviour` scripts, hidden initialization order, and tightly coupled scene transition logic with a small execution plan that reports progress, supports cancellation, and reaches an explicit destination.

Flow deliberately does not provide a dependency-injection container, service locator, visual scripting system, Addressables integration, loading-screen UI, analytics, or a complete application framework. Optional integrations should live in bridge packages.

## Installation

Add the package through Unity Package Manager using a Git URL:

```text
https://github.com/<owner>/<repo>.git?path=/Packages/com.kostasban.flow
```

The package ID is `com.kostasban.flow` and the runtime namespace is `KostasBan.Flow`.

## 60-Second Example

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using KostasBan.Flow;

IFlowStep[] steps =
{
    new DelegateFlowStep("config", async (context, progress, token) =>
    {
        progress.Report(FlowStepProgress.Create("config", 1f, "Config loaded"));
        await Task.CompletedTask;
        return FlowStepResult.Success();
    }),
    new DelayFlowStep("services", TimeSpan.FromMilliseconds(250), dependsOn: new FlowStepId[] { "config" }),
    new DelegateFlowStep("ready", async (context, progress, token) =>
    {
        progress.Report(FlowStepProgress.Create("ready", 1f, "Ready"));
        await Task.CompletedTask;
        return FlowStepResult.Success();
    }, dependsOn: new FlowStepId[] { "services" })
};

FlowExecutionPlan plan = FlowExecutionPlan.Create(steps);
FlowRunner runner = new FlowRunner();

FlowRunResult result = await runner.RunAsync(
    plan,
    FlowRunnerOptions.Default,
    new Progress<FlowProgress>(p => UnityEngine.Debug.Log($"{p.OverallProgress:P0} {p.Message}")),
    CancellationToken.None);
```

## Architecture

```mermaid
flowchart LR
    Step["IFlowStep"] --> Plan["FlowExecutionPlan"]
    Plan --> Runner["FlowRunner"]
    Runner --> Progress["FlowProgress"]
    Runner --> Result["FlowRunResult"]
    Destination["IFlowDestination"] --> Loader["IFlowLoader"]
    Hook["IFlowTransitionHook"] --> LoadStep["DestinationLoadStep"]
    Loader --> LoadStep
    LoadStep --> Step
```

## Lifecycle

1. Define one or more `IFlowStep` instances.
2. Build a `FlowExecutionPlan`.
3. The plan rejects duplicates, missing dependencies, and cycles.
4. `FlowRunner` executes deterministic batches.
5. Independent steps in the same batch may run concurrently.
6. Progress is aggregated monotonically.
7. Flow is fail-fast by design: when a batch contains a failed step, later batches do not run.
8. Cancellation, timeout, failure, and success produce explicit `FlowRunResult` values.

## Destination Loading

Flow uses provider-based loading:

- `IFlowDestination` describes where the application should go.
- `IFlowLoader` performs the load.
- `IFlowTransitionHook` runs before and after the load so fades or loading screens can be implemented outside Flow.
- `DestinationLoadStep` makes a destination transition part of a regular execution plan.

The included `KostasBan.Flow.SceneManagement` assembly provides a direct Unity `SceneManager` loader. There are no Addressables references in the runtime package.

## Current Limitations

- No built-in loading-screen presenter.
- No retry policy abstraction.
- No graph editor.
- No Addressables, Vault, Lens, Beacon, or Sonar bridge.
- No memory cleanup pipeline beyond user-authored steps.

## Roadmap

- Addressables bridge package.
- Vault content-pack bridge package.
- Deep-link and startup destination helpers.
- Loading-screen presenter adapters.
- Retry policy and recoverable failure routes.
- Fatal failure routing.
- Memory cleanup stages.
- Application pause and resume hooks.
- Lens diagnostics bridge.
- Beacon startup configuration bridge.
- Sonar lifecycle event bridge.
- Editor graph visualization.

## Tests

The package includes Unity test assemblies under `Tests/Runtime` and `Tests/Editor`. The repository also includes `build/Validate-Package.ps1`, which validates package structure and important source constraints without requiring Unity licensing.
