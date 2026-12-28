# 20. Remove IContentScaleProvider

- **Tag:** `yagni`
- **Paths:** `Engine/Core/Window/IContentScaleProvider.cs`, `IGameWindow.cs`, `EditorViewport.cs`, DI, docs
- **Estimated cut:** ~15–20 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`IContentScaleProvider` has one property, `ContentScale`. `IGameWindow` already inherits it. The only consumer of the interface besides the window itself is `EditorViewport`. DI registers a delegate `IContentScaleProvider → IGameWindow`. Runtime and Benchmark read `gameWindow.ContentScale` directly.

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
`yagni:` `IContentScaleProvider`. Replacement: `IGameWindow.ContentScale`.

## Goal
The editor viewport still reads HiDPI scale from the window. The separate interface and delegate registration go away.

## Scope
1. Move `ContentScale` onto `IGameWindow` as a normal property (or keep it on `SilkNetGameWindow` and the window interface).
2. `EditorViewport` injects `IGameWindow` instead of `IContentScaleProvider`.
3. Delete `IContentScaleProvider.cs` and `RegisterDelegate<IContentScaleProvider>`.
4. Update `docs/architecture/dependency-injection.md`.
5. Do not change viewport / picking math beyond the dependency type.

## Verification
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep `IContentScaleProvider` = 0

## Done when
HiDPI scale still comes from the window, and the separate interface no longer exists.
```

