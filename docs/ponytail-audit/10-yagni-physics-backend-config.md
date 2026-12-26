# 10. Remove physics backend config for the single Box2D backend

- **Tag:** `yagni`
- **Paths:** `Engine/Physics/IPhysicsBackendConfig.cs`, `PhysicsBackendConfig.cs`, `PhysicsBackendType.cs`, `PhysicsWorldFactory.cs`, DI, tests, docs
- **Estimated cut:** ~40–55 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

There is only Box2D. `PhysicsBackendType.None` is unused. `PhysicsWorldFactory` is one `if`. DI always registers `PhysicsBackendType.Box2D`.

`IPhysicsWorldFactory` is a test seam: `SceneSystemsFactoryTests` substitutes the factory. Smallest honest cut: delete the config/enum, keep a factory that always creates `Box2DPhysicsWorld2D`.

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
`yagni:` config/enum/factory for one physics backend. Replacement: always `Box2DPhysicsWorld2D`.

## Goal
Remove backend selection that does not exist. 2D physics, contacts, and debug draw stay the same.

## Scope
1. Read `Engine/Physics/*Backend*`, `PhysicsWorldFactory.cs`, `IPhysicsWorldFactory.cs`, `SceneSystemsFactory.cs`, `EngineIoCContainer.cs`.
2. Delete `IPhysicsBackendConfig`, `PhysicsBackendConfig`, and `PhysicsBackendType`.
3. `PhysicsWorldFactory` may stay as a thin factory `Create(gravity) => new Box2DPhysicsWorld2D(gravity)`, so `SceneSystemsFactoryTests` can still substitute `IPhysicsWorldFactory`.
4. Update `tests/Engine.Tests/Physics/Box2DPhysicsWorld2DTests.cs` (`PhysicsWorldFactory_Box2DBackend_CreatesWorld`).
5. Update `docs/architecture/physics-system.md` and `docs/architecture/dependency-injection.md`.
6. Do not change `IPhysicsWorld2D`, Box2D platform code, or `IPhysicsQueries` for scripts.

## Verification
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- grep: no `IPhysicsBackendConfig`, `PhysicsBackendType`, `PhysicsBackendConfig`

## Done when
The 2D world is still created with Box2D, and the backend-selection layer is gone.
```

