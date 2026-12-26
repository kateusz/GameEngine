# 11. Remove the AudioPlaybackService proxy

- **Tag:** `shrink`
- **Paths:** `Engine/Audio/AudioPlaybackService.cs`, `SceneSystemsFactory`, `AudioSystem`, DI, docs
- **Estimated cut:** ~40–52 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

Scripts and the inspector receive `IAudioPlayback`. The production playback implementation is `AudioSystem`. `AudioPlaybackService` is a singleton proxy: `Bind` when scene systems start, `Unbind` on shutdown, and when nothing is bound it logs a warning and does nothing.

This works, but it duplicates `IAudioPlayback`. The current `AudioSystem` can be exposed from the scene, or a narrow resolver can replace the second full Play/Pause/Stop implementation.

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
`shrink:` `AudioPlaybackService` only forwards to `AudioSystem`. Replacement: `IAudioPlayback` from the scene / a narrow resolver without a second Play/Pause/Stop copy.

## Goal
One Play/Pause/Stop implementation. `ArenaSystem` and `AudioSourceComponentEditor` must still be able to call Play/Pause/Stop. When there is no active scene, keep a safe no-op (today: a warning).

## Scope
1. Read `AudioPlaybackService`, `AudioSystem`, `SceneSystemsFactory`, `EngineIoCContainer`, `AudioSourceComponentEditor`, and `games/ArenaShooter/assets/scripts/ArenaSystem.cs`.
2. Keep the public `Audio.IAudioPlayback` contract.
3. Remove the second Play/Pause/Stop implementation if the current scene system can be registered instead.
4. Watch lifetime: `AudioSystem` lives with the scene, while `IAudioPlayback` is injected into editor singletons and scripts. The resolver must see the current scene (`ISceneContext` or equivalent). Do not hold a disposed system.
5. Update `SceneSystemsFactoryTests`, `docs/architecture/audio-system.md`, and `docs/architecture/dependency-injection.md`.
6. Do not change OpenAL, effects, or `IAudio`.

## Verification
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- `dotnet build Editor/Editor.csproj`
- inspector Play/Pause/Stop still compiles

## Done when
`IAudioPlayback` no longer needs a class that forwards three methods, and bind/unbind is gone or replaced by reading the active scene.
```

