# 15. Replace FolderBrowserEx with WinForms FolderBrowserDialog

- **Tag:** `native`
- **Paths:** `Editor/Platform/WindowsFolderPicker.cs`, `Benchmark/Platform/WindowsFolderPicker.cs`, both csproj files
- **Estimated cut:** 1 dependency
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

Editor and Benchmark enable `UseWindowsForms` on Windows. The folder picker already starts a WinForms STA thread, but it creates `FolderBrowserEx.FolderBrowserDialog` instead of `System.Windows.Forms.FolderBrowserDialog`.

If finding 08 already merged the pickers, change the one shared implementation.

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
`native:` `FolderBrowserEx` while WinForms is already enabled. Replacement: `System.Windows.Forms.FolderBrowserDialog`.

## Goal
Pick a folder on Windows without the extra package. Cancel still returns null. Off Windows still returns null / uses the stub.

## Scope
1. Read the current `WindowsFolderPicker` in Editor and Benchmark (or the shared version if it already exists).
2. Switch the dialog to `FolderBrowserDialog` from `System.Windows.Forms`.
3. Keep the STA thread. The ImGui/Silk process does not have to be STA.
4. Remove `PackageReference Include="FolderBrowserEx"` from `Editor/Editor.csproj` and `Benchmark/Benchmark.csproj`.
5. `Editor.csproj` has `<Using Remove="System.Windows.Forms" />` to avoid colliding with `Engine.Core.Application`. In the picker file, add an explicit using or a fully qualified type name. Do not remove that Remove.
6. Leave the file picker alone unless it also uses FolderBrowserEx (it does not).

## Verification
- `dotnet build Editor/Editor.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- grep `FolderBrowserEx` = 0

## Done when
Both hosts build without FolderBrowserEx, and the Windows picker still compiles only on Windows.
```

