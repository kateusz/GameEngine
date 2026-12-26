# 19. Merge the duplicated built-in component list

- **Tag:** `shrink`
- **Paths:** `Editor/UI/Elements/ComponentSelector.cs`, `Editor/Features/Scene/SceneHierarchyPanel.cs`
- **Estimated cut:** ~20–40 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`SceneHierarchyPanel` has the comment: "Same built-ins as ComponentSelector — keep in sync". `FilterableComponents` repeats the Type+Name pairs from the Add Component menu. The menu has extra factories (Primary camera, auto Transform). The catalog should hold the shared type and name list, not necessarily all creation logic.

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
`shrink:` two built-in component lists. Replacement: one shared Type+Name table.

## Goal
One source for the built-in component list used by Add Component and the hierarchy filter. Adding components and filtering must keep working as today.

## Scope
1. Read `ComponentSelector.cs` and `FilterableComponents` in `SceneHierarchyPanel.cs`.
2. Extract one `(Type, Name)` array/list in an existing Editor location. Do not build a plugin registry.
3. `ComponentSelector` may still have special factories (Camera Primary, autoAddTransform). The catalog supplies type and label.
4. Keep order and display names as today unless there is a reason to change them.
5. Game Component stays a separate menu item.

## Verification
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: one definition of the type list, not two copies

## Done when
Adding a new built-in component requires changing one list, and both UIs still show the same names.
```

