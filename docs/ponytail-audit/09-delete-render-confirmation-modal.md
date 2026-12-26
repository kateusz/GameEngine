# 09. Delete unused RenderConfirmationModal

- **Tag:** `delete`
- **Paths:** `Editor/UI/Drawers/ModalDrawer.cs`
- **Estimated cut:** ~42 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`ModalDrawer.RenderConfirmationModal` has no callers. Editor confirmations go through `BeginCenteredModal` (for example `UnsavedSceneGuard` and scene close) or `RenderMessageBox`. The method also ignores `cancelLabel` (`_ = cancelLabel`).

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
`delete:` unused `ModalDrawer.RenderConfirmationModal`. Replacement: existing `BeginCenteredModal` / `RenderMessageBox`.

## Goal
Delete the dead method. Do not rewrite existing confirmation dialogs.

## Scope
1. Grep `RenderConfirmationModal` across the repo.
2. Confirm no callers in `*.cs`.
3. Delete the method from `ModalDrawer.cs`.
4. Keep `RenderInputModal`, `RenderMessageBox`, `RenderListSelectionModal`, and `BeginCenteredModal`.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep `RenderConfirmationModal` in `*.cs` = 0

## Done when
The method is gone, and the modals that are in use still compile unchanged.
```

