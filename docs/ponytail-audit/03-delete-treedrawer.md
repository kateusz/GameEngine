# 03. Delete unused TreeDrawer

- **Tag:** `delete`
- **Paths:** `Editor/UI/Drawers/TreeDrawer.cs`
- **Estimated cut:** 140 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`Editor/UI/Drawers/TreeDrawer.cs` has no C# callers. The only mentions are in `.claude/skills/editor-ui-*`. The scene hierarchy draws its tree in `SceneHierarchyPanel`, not through `TreeDrawer`.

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
`delete:` unused `TreeDrawer`. Replacement: nothing; existing panels already draw trees without it.

## Goal
Delete the dead drawer. Do not migrate `SceneHierarchyPanel` onto `TreeDrawer`.

## Scope
1. Grep `TreeDrawer` across the repo.
2. Confirm zero callers in `*.cs`.
3. Delete `Editor/UI/Drawers/TreeDrawer.cs`.
4. If skills/docs in `.claude/skills/` require `TreeDrawer` in a checklist, fix only the checklists that become false after the file is gone. Do not rebuild the drawer system.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep `TreeDrawer` in `*.cs` = 0 hits

## Done when
The file is gone, Editor builds, and the scene hierarchy was not changed.
```

