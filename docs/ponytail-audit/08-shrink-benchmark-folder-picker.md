# 08. Remove the duplicated Benchmark folder picker

- **Tag:** `shrink`
- **Paths:** `Benchmark/Platform/`, `Editor/Platform/`
- **Estimated cut:** ~63 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`Benchmark/Platform/WindowsFolderPicker.cs` is a copy of `Editor/Platform/WindowsFolderPicker.cs` (namespace differs). `FolderPicker` and the non-Windows stub are duplicated too. Editor also has a file picker; Benchmark does not need it.

Both hosts reference `FolderBrowserEx` only to pick a folder on Windows.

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
`shrink:` duplicated Benchmark vs Editor folder picker. Replacement: one shared helper used by both hosts.

## Goal
One folder-picker implementation. Editor and Benchmark must still open the same dialog on Windows and return null off Windows.

## Scope
1. Read:
   - `Editor/Platform/FolderPicker.cs`, `WindowsFolderPicker.cs`, `WindowsFolderPicker.Unsupported.cs`
   - the Benchmark/Platform counterparts
   - callers: `PublishSettingsUI`, `NewProjectPopup`, `Benchmark3DRunner`
2. Do not create a new project if sharing can be cheaper. Simplest options: Benchmark links the Editor files (`Compile Include` with `Link`), or a small shared folder. Pick the smaller diff that does not pull all of Editor into Benchmark.
3. Leave the Editor file picker (`WindowsFilePicker*`) unchanged.
4. Do not change UX beyond what sharing requires.
5. Finding 15 (FolderBrowserEx → WinForms) is a separate fix. This task only removes the duplication.

## Verification
- `dotnet build Editor/Editor.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- the Linux stub still compiles (`Unsupported.cs`)

## Done when
There is one Windows folder-picker implementation, and both hosts build.
```

