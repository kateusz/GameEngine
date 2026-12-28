# 14. Replace ZLinq with System.Linq

- **Tag:** `stdlib`
- **Paths:** `Engine/Engine.csproj`, `Editor/ComponentEditors/Audio/AudioSourceComponentEditor.cs`
- **Estimated cut:** 1 dependency, ~2 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

The `ZLinq` package is in `Engine.csproj`, but Engine does not use it. The only use in the whole repo is:

```csharp
using ZLinq;
// ...
if (component.Effects.AsValueEnumerable().Any(e => e.Type == type))
```

in `AudioSourceComponentEditor`. That is a small effects list in the inspector.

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
`stdlib:` `ZLinq` for one `.Any`. Replacement: `component.Effects.Any(e => e.Type == type)` from `System.Linq`.

## Goal
Remove the ZLinq package. The add-effect popup must still skip types that are already present.

## Scope
1. Replace the call in `AudioSourceComponentEditor.cs` with plain `Any`.
2. Remove `using ZLinq`.
3. Remove `PackageReference Include="ZLinq"` from `Engine/Engine.csproj`.
4. Grep `ZLinq` / `AsValueEnumerable` = 0.

## Verification
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`

## Done when
Editor builds without ZLinq, and the only LINQ use at this site comes from the BCL.
```

