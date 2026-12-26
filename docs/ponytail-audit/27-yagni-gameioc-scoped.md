# 27 — Delete GameIocLifetime.Scoped

**Tag:** `yagni`  
**Finding:** no `[Register]` uses `GameIocLifetime.Scoped`.  
**Path:** `Scripting/GameIocLifetime.cs`

## Prompt

```
Do a ponytail fix: remove the unused Scoped lifetime from script registration.

Context:
- Scripting/GameIocLifetime.cs — Transient, Singleton, Scoped
- RegisterAttribute defaults to Singleton
- GameAssemblyContainerRegistration maps Scoped → Reuse.Scoped
- IGameSystem is forced to Transient anyway
- Games and tests use [Register(typeof(IGameSystem))] with no lifetime or the default
- Grep GameIocLifetime.Scoped / Lifetime.Scoped finds no uses besides the switch

Task:
1. Grep GameIocLifetime and Register( in scripts, templates, and tests.
2. If Scoped is unused, delete the enum value and the switch arm.
3. An unknown lifetime must still throw.
4. Update docs/guide/scripting if they describe Scoped.
5. Run GameAssemblyContainerRegistrationTests. Build Scripting and Engine.

Done when: Singleton/Transient still work, and Scoped is not part of the API.
```
