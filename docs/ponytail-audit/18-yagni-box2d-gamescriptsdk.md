# 18 — Stop exposing Box2D to game scripts

**Tag:** `yagni`  
**Finding:** Box2D is staged into GameScriptSdk and written into new game csproj files, and no game script uses it.  
**Path:** `GameScriptSdk/GameScriptSdk.csproj`

## Prompt

```
Do a ponytail fix: game scripts should not receive Box2D.NetStandard. 2D physics stays in the engine behind IPhysicsQueries / components.

Context:
- GameScriptSdk/GameScriptSdk.csproj references Box2D.NetStandard and copies the DLL to artifacts/GameScriptSdk
- Editor/Features/Project/GameProjectScriptBootstrapper.cs writes Reference Include="Box2D.NetStandard" into the generated csproj
- Engine still needs Box2D.NetStandard — do NOT remove the package from Engine/Engine.csproj
- games/*/*.csproj do not reference Box2D; scripts use SceneComponents.Physics and IPhysicsQueries
- IslandDash has its own ColliderComponent, not Box2D

Task:
1. Grep Box2D in GameScriptSdk, the bootstrapper, games/, assets/scripts, docs/guide/scripting.
2. Remove the PackageReference and Box2D copy from GameScriptSdk.csproj.
3. Remove the Box2D entry from the generated csproj in GameProjectScriptBootstrapper.
4. If docs/guide/scripting/physics.md tells people to use Box2D directly, change it to the engine API.
5. Generated .engine/sdk folders in user projects are not in the repo — do not invent a migration.
6. Build GameScriptSdk, Editor, Engine. Run bootstrapper tests if they exist.

Done when: a new game project compiles scripts without Box2D, and the engine still creates a Box2D world.
```
