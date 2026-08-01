# Flow Documentation

Flow coordinates application lifecycle work through explicit steps and destination loaders.

## Core Types

- `IFlowStep`: a unit of asynchronous lifecycle work.
- `FlowExecutionPlan`: validates dependencies and produces deterministic execution batches.
- `FlowRunner`: executes a plan and reports a `FlowRunResult`.
- `IFlowDestination`: describes a destination, such as a Unity scene.
- `IFlowLoader`: loads a destination.
- `IFlowTransitionHook`: allows UI fades, loading screens, or other presentation work before and after a transition.

## Failure Model

Steps return `FlowStepResult.Success()` or `FlowStepResult.Failed(...)`. Thrown exceptions are captured in `FlowFailure` with the failing step ID preserved. Cancellation and timeout are reported separately. Flow is fail-fast: once a batch reports a failure, later batches are skipped.

## Concurrency Model

The plan creates deterministic batches. Dependencies always run before dependent steps. Steps in the same batch are independent according to the dependency graph and may be executed concurrently by the runner. Add explicit dependencies whenever two steps share state or must happen in a specific order.
