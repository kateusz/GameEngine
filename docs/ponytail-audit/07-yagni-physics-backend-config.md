# 07 — Remove the physics backend config layer

**Tag:** `yagni`  
**Finding:** `PhysicsBackendType` + `IPhysicsBackendConfig` + the `PhysicsWorldFactory` switch have only Box2D.  
**Path:** `Engine/Physics/PhysicsWorldFactory.cs`

## Prompt

```
Do a ponytail fix: remove the speculative 2D physics backend selector. There is only Box2D.

Context:
- Engine/Physics/PhysicsBackendType.cs — None and Box2D; None is unused
- IPhysicsBackendConfig, PhysicsBackendConfig
- PhysicsWorldFactory.Create: if Box2D → new Box2DPhysicsWorld2D(gravity), else throw
- DI: new PhysicsBackendConfig(PhysicsBackendType.Box2D) in EngineIoCContainer
- IPhysicsWorldFactory is mocked once in SceneSystemsFactoryTests; Box2DPhysicsWorld2DTests constructs the real factory
- KEEP IPhysicsWorld2D / Box2DPhysicsWorld2D

Task:
1. Grep PhysicsBackendType, IPhysicsBackendConfig, PhysicsBackendConfig, IPhysicsWorldFactory, PhysicsWorldFactory.
2. SceneSystemsFactory (or the current caller) should create Box2DPhysicsWorld2D directly, or through one concrete factory with no enum — pick the smaller diff.
3. If tests need to substitute the world, mock IPhysicsWorld2D; do not add a new config.
4. Delete the dead types and registrations.
5. Update docs/architecture/physics-system.md and dependency-injection.md if they describe the backend config.
6. Run physics tests and SceneSystemsFactoryTests. Build Engine.

Done when: the 2D world is still Box2D, and the backend enum/config is gone.
```
