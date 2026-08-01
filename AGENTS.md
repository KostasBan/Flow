# Repository Instructions

- Preserve the package ID `com.kostasban.flow` and namespace `KostasBan.Flow`.
- Target Unity 6.
- Do not add runtime dependencies on Addressables, dependency-injection frameworks, Lens, Beacon, Sonar, or Vault.
- Keep integrations provider-based and place optional integrations in separate bridge assemblies or packages.
- Avoid global singletons and service-locator patterns.
- Run `pwsh ./build/Validate-Package.ps1` before finishing changes when PowerShell is available.
