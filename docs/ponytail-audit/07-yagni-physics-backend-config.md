# 07 — Usuń warstwę backendu fizyki

**Tag:** `yagni`  
**Finding:** `PhysicsBackendType` + `IPhysicsBackendConfig` + switch w `PhysicsWorldFactory` mają tylko Box2D.  
**Ścieżka:** `Engine/Physics/PhysicsWorldFactory.cs`

## Prompt

```
Zrób ponytail fix: usuń spekulacyjny wybór backendu fizyki 2D. Jest tylko Box2D.

Kontekst:
- Engine/Physics/PhysicsBackendType.cs — None i Box2D; None nieużywane
- IPhysicsBackendConfig, PhysicsBackendConfig
- PhysicsWorldFactory.Create: jeśli Box2D → new Box2DPhysicsWorld2D(gravity), else throw
- DI: new PhysicsBackendConfig(PhysicsBackendType.Box2D) w EngineIoCContainer
- IPhysicsWorldFactory jest mockowane raz w SceneSystemsFactoryTests; Box2DPhysicsWorld2DTests konstruuje prawdziwą fabrykę
- IPhysicsWorld2D / Box2DPhysicsWorld2D ZOSTAJĄ

Zadanie:
1. Grep PhysicsBackendType, IPhysicsBackendConfig, PhysicsBackendConfig, IPhysicsWorldFactory, PhysicsWorldFactory.
2. SceneSystemsFactory (albo obecny caller) ma tworzyć Box2DPhysicsWorld2D bezpośrednio albo przez jedną konkretną fabrykę bez enuma — wybierz mniejszy diff.
3. Jeśli testy potrzebują podmiany świata, mockuj IPhysicsWorld2D, nie dokładaj nowego configu.
4. Usuń martwe typy i rejestracje.
5. Zaktualizuj docs/architecture/physics-system.md i dependency-injection.md jeśli opisują backend config.
6. Uruchom testy fizyki i SceneSystemsFactoryTests. Zbuduj Engine.

Gotowe gdy: świat 2D nadal jest Box2D, a enum/config backendu zniknął.
```
