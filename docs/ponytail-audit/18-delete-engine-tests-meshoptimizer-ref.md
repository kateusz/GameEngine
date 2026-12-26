# 18. Delete the duplicate MeshOptimizer reference from Engine.Tests

- **Tag:** `delete`
- **Paths:** `tests/Engine.Tests/Engine.Tests.csproj`
- **Estimated cut:** redundant PackageReference (package stays on Engine)
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`Evergine.Bindings.MeshOptimizer` is required by `Engine/Renderer/Models/RuntimeMesh/RuntimeMeshLodSimplifier.cs`. Engine.Tests references the same package, but the tests do not import the API; there is only a comment in `RuntimeMeshLodSimplifierTests.cs`. Engine.Tests already has a `ProjectReference` to Engine.

## Fix prompt

Copy the entire block below and paste it as the task for the agent that will apply the fix.

```text
## Shared rules for the agent applying the fix

- Repo: GameEngine (C# / .NET 10). Base branch: `perf-impr`.
- Fix **only this one finding**. Do not touch the other audit items.
- Read the listed files and grep callers first. Then make the smallest working diff.
- Do not add new abstractions, packages, or layers for future use.
- Keep runtime behavior the same, unless the finding explicitly deletes dead code.
- Update tests and docs that would otherwise be wrong after the change.
- Build and run the tests this change can break.
- Do not commit secrets. Do not touch `bin/`, `obj/`, or `artifacts/`.

## Finding
`delete:` duplicate `Evergine.Bindings.MeshOptimizer` on Engine.Tests. Replacement: the Engine project reference.

## Goal
Remove the redundant PackageReference from tests. LOD simplifier and tests stay the same.

## Scope
1. Grep `Evergine` / `MeshOptimizer` in `tests/Engine.Tests`.
2. Remove the PackageReference from `tests/Engine.Tests/Engine.Tests.csproj`.
3. Keep the package on `Engine/Engine.csproj`.
4. If tests suddenly cannot see the native library, restore the reference and explain why, but first check whether the ProjectReference is enough.

## Verification
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj --filter RuntimeMeshLodSimplifier`

## Done when
LOD tests pass, and Engine.Tests does not declare its own MeshOptimizer reference if restore/build allows that.
```

