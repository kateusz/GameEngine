# 22. Delete unused IPropertiesPanel

- **Tag:** `delete`
- **Paths:** `Editor/Panels/IPropertiesPanel.cs`, `Editor/Panels/PropertiesPanel.cs`
- **Estimated cut:** ~6–8 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`IPropertiesPanel` has one method, `Draw()`. Only `PropertiesPanel` implements it, and that class already implements `IEditorPanel`. Nobody injects `IPropertiesPanel`. DI registers `PropertiesPanel` through `RegisterMany`.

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
`delete:` unused `IPropertiesPanel`. Replacement: `IEditorPanel` only.

## Goal
Delete the dead interface. The Properties panel stays the same.

## Scope
1. Grep `IPropertiesPanel`.
2. Delete the interface file and remove it from the `PropertiesPanel` declaration.
3. Keep `IEditorPanel`.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep `IPropertiesPanel` = 0

## Done when
`PropertiesPanel` implements only the interfaces it needs, and Editor builds.
```

