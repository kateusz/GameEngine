# 02. Delete unused TableDrawer APIs

- **Tag:** `delete`
- **Paths:** `Editor/UI/Drawers/TableDrawer.cs`
- **Estimated cut:** ~180 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`TableDrawer` has a large table API. The only production caller is `Editor/Input/KeyboardShortcutsPanel.cs`, which uses only:
- `DrawTwoColumnTable`
- `DrawTableRow`
- `DrawColoredCell`

Unused outside their own file:
- `ColumnDefinition`
- `DrawSelectableRow`
- `DrawEmptyTableMessage`
- `DrawDataTable`
- `DrawSortableHeader`
- `DrawSelectableDataTable` (both overloads)
- `SetupColumns`

`BeginStandardTable` is used internally by `DrawTwoColumnTable`. Keep it, or inline it if the cut leaves a single caller.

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
`delete:` unused `TableDrawer` APIs. Replacement: keep only the path used by the shortcuts panel.

## Goal
Cut the dead table helpers. `KeyboardShortcutsPanel` must still draw the two-column shortcuts table.

## Scope
1. Read `Editor/UI/Drawers/TableDrawer.cs` and `Editor/Input/KeyboardShortcutsPanel.cs`.
2. Grep `TableDrawer.` across the repo (code + docs/skills). The production caller is only the shortcuts panel.
3. Delete unused methods and `ColumnDefinition`.
4. Keep `DrawTwoColumnTable`, `DrawTableRow`, `DrawColoredCell`, and whatever they need.
5. Skills in `.claude/skills/` may describe the old API. Update only checklists that would be false after the deletion. Do not rewrite the whole skill docs unless required.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep: `DrawDataTable`, `DrawSelectableDataTable`, `DrawSortableHeader`, `DrawSelectableRow` do not appear in `.cs`
- the shortcuts panel still compiles with `TableDrawer.DrawTwoColumnTable`

## Done when
`TableDrawer` contains only the code the shortcuts panel needs, and Editor builds.
```

