# 06. Delete unused ButtonDrawer methods

- **Tag:** `delete`
- **Paths:** `Editor/UI/Drawers/ButtonDrawer.cs`
- **Estimated cut:** ~77 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

Production `ButtonDrawer` callers use methods such as `DrawButton`, `DrawCompactButton`, `DrawModalButton`, `DrawColoredButton`, `DrawIconButton`, `DrawTransparentIconButton`, `DrawSmallButton`, `DrawModalButtonPair`, `BeginCenteredModalButtons`, `DrawCenteredModalButton`, `DrawCenteredModalButtonPair`, and `DrawCenteredModalButtonRow`.

Zero callers outside their own file:
- `DrawFullWidthButton`
- `DrawToolbarButtonGroup`
- `DrawToggleButton`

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
`delete:` unused `DrawFullWidthButton`, `DrawToolbarButtonGroup`, `DrawToggleButton`. Replacement: existing `DrawButton` / `DrawCompactButton`.

## Goal
Cut the three dead helpers. Do not change the look of existing editor buttons.

## Scope
1. Grep each of the three methods across the repo.
2. Confirm no callers in `*.cs`.
3. Delete the methods and their XML docs from `ButtonDrawer.cs`.
4. Leave the other `ButtonDrawer` methods alone.
5. Skills may mention the old API. Fix only checklists that would otherwise be false. Do not do a large skill rewrite.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep of the three names in `*.cs` = 0

## Done when
The dead methods are gone, and the editor buttons that are in use still compile unchanged.
```

