# Changelog

## [0.1.0] - 2026-08-01

### Added

- Initial Flow package foundation for Unity 6.
- Step execution abstraction with identifiers, dependencies, async execution, progress, cancellation, and structured failures.
- Deterministic dependency planning with missing dependency and cycle detection.
- `FlowRunner` with monotonic progress aggregation, cancellation, timeout, fail-fast behavior, failure propagation, and overlapping-run prevention.
- Provider-based destination loading, transition hooks, and a Unity `SceneManager` loader assembly.
- Delegate, delay, destination load, and sequence steps.
- Boot sequence sample, documentation, runtime tests, and repository validation.
