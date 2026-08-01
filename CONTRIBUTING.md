# Contributing

Thanks for helping improve Flow. This project is early, so small, well-tested changes are preferred.

## Local Expectations

- Target Unity 6.
- Keep runtime dependencies to Unity and the .NET APIs available in Unity.
- Keep optional integrations in bridge packages or assemblies.
- Add XML documentation for public APIs.
- Add or update tests for observable behavior.

## Before Opening a Pull Request

1. Run `pwsh ./build/Validate-Package.ps1`.
2. Run Unity Edit Mode and Play Mode tests when Unity is available.
3. Update package documentation when public behavior changes.
4. Keep changes focused and avoid unrelated formatting churn.

## Code Style

Use the existing namespace, `KostasBan.Flow`. Prefer explicit, small APIs over framework-specific patterns or global state.
