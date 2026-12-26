# 21. Remove the ViewportComponents property bag

- **Tag:** `yagni`
- **Paths:** `Editor/ViewportComponents.cs`, callers, `EditorIoCContainer.cs`
- **Estimated cut:** ~16 lines + registration
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`ViewportComponents` is a bag of four singletons: `SceneToolbar`, `ViewportToolManager`, `ViewportRuler`, `ViewportGrid`. It is injected into `EditorShortcutRegistrar`, `EditorDockspace`, `EditorLifecycle`, `EditorMenuBar`, and `EditorViewport`. Each caller uses a subset of the fields. The bag adds no behavior.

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
`yagni:` `ViewportComponents`. Replacement: inject the concrete types each caller uses.

## Goal
Remove the unnecessary bag. Toolbar, grid, ruler, and tool manager keep working as today.

## Scope
1. For each caller, check which fields it uses.
2. Inject only those types.
3. Delete `Editor/ViewportComponents.cs` and `Register<ViewportComponents>`.
4. Do not change shortcut, menu, or viewport logic beyond constructor dependencies.

## Verification
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep `ViewportComponents` = 0

## Done when
Editor DI resolves the panels without `ViewportComponents`.
```

