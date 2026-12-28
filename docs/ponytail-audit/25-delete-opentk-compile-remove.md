# 25. Delete the dead OpenTK Compile Remove

- **Tag:** `delete`
- **Paths:** `Engine/Engine.csproj`
- **Estimated cut:** 1–3 MSBuild lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`Engine/Engine.csproj` contains:

```xml
<Compile Remove="Platform\OpenTK\Audio\OpenTKAudioClip.cs" />
```

`Engine/Platform/OpenTK/` does not exist. This is leftover from an old backend.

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
`delete:` dead OpenTK `Compile Remove`. Replacement: nothing.

## Goal
Remove the dead MSBuild entry.

## Scope
1. Confirm that `Engine/Platform/OpenTK` does not exist.
2. Delete the whole `ItemGroup` that contains this `Compile Remove` if nothing else is in it.
3. Grep `OpenTK` and clean other dead csproj mentions if any exist.

## Verification
- `dotnet build Engine/Engine.csproj`

## Done when
The csproj no longer excludes a missing OpenTK file.
```

