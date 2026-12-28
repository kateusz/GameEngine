# 26. Delete unused TextDrawer.DrawSuccessText

- **Tag:** `delete`
- **Paths:** `Editor/UI/Drawers/TextDrawer.cs`
- **Estimated cut:** 1 line + optional XML
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`TextDrawer.DrawSuccessText` has no callers in `*.cs`. The methods in use are `DrawColoredText`, `DrawErrorText`, `DrawWarningText`, and `DrawInfoText`. Mentions exist only in skills.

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
`delete:` unused `DrawSuccessText`. Replacement: `DrawColoredText` if green text is needed later.

## Goal
Delete the dead method. Leave the other text helpers unchanged.

## Scope
1. Grep `DrawSuccessText`.
2. Delete the method from `TextDrawer.cs`.
3. Do not change `DrawErrorText` / `DrawWarningText` / `DrawInfoText`.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep `DrawSuccessText` in `*.cs` = 0

## Done when
The method is gone and Editor builds.
```

