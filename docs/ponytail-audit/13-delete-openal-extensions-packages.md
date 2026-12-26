# 13. Delete unused Silk.NET OpenAL Extensions packages

- **Tag:** `delete`
- **Paths:** `Engine/Engine.csproj`
- **Estimated cut:** 2 dependencies
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`Silk.NET.OpenAL.Extensions.EXT` and `Silk.NET.OpenAL.Extensions.Soft` appear only in the csproj. EFX code in `Engine/Platform/OpenAL/` loads pointers through `al.GetProcAddress("alGenEffects")` and related names. Keep `Silk.NET.OpenAL`.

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
`delete:` unused `Silk.NET.OpenAL.Extensions.EXT` and `.Soft`. Replacement: existing `Silk.NET.OpenAL` + `GetProcAddress`.

## Goal
Remove the two dead packages. Audio effects (reverb/echo/low-pass) must keep working as today.

## Scope
1. Grep `Silk.NET.OpenAL.Extensions`, `OpenAL.Extensions`.
2. Remove both `PackageReference` entries from `Engine/Engine.csproj`.
3. Do not rewrite EFX onto bindings from those packages.
4. Keep `Silk.NET.OpenAL` and `OpenAL.Soft`.

## Verification
- `dotnet build Engine/Engine.csproj`
- grep of the packages in `*.csproj` = 0
- if audio tests exist: `dotnet test tests/Engine.Tests/Engine.Tests.csproj --filter Audio`

## Done when
Engine builds without the Extensions packages, and OpenAL code was not rewritten.
```

