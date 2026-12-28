# 23. Delete unused NoOpAudioEffectFactory

- **Tag:** `delete`
- **Paths:** `Engine/Audio/NoOpAudioEffectFactory.cs`
- **Estimated cut:** ~8 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`NoOpAudioEffectFactory` has no references outside its own file. DI registers `OpenALAudioEffectFactory`, which already returns `NoOpAudioEffect` when EFX is unavailable. Keep `NoOpAudioEffect`.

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
`delete:` unused `NoOpAudioEffectFactory`. Replacement: nothing; the fallback already lives in `OpenALAudioEffectFactory`.

## Goal
Delete the dead factory. Do not change `NoOpAudioEffect` or the EFX path.

## Scope
1. Grep `NoOpAudioEffectFactory`.
2. Delete the file.
3. Keep `Engine/Audio/NoOpAudioEffect.cs` and `OpenALAudioEffectFactory`.

## Verification
- `dotnet build Engine/Engine.csproj`
- grep `NoOpAudioEffectFactory` = 0

## Done when
The file is gone, Engine builds, and effect fallback still compiles through `NoOpAudioEffect`.
```

