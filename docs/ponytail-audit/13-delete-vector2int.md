# 13 — Delete Vector2Int

**Tag:** `delete`  
**Finding:** `Vector2Int` has no callers.  
**Path:** `Engine/Core/Vector2Int.cs`

## Prompt

```
Do a ponytail fix: delete the dead Vector2Int type.

Context:
- Engine/Core/Vector2Int.cs (~53 lines with XML docs)
- Grep Vector2Int in the repo hits only this file
- The engine uses System.Numerics.Vector2 / Silk.NET Vector2D where needed

Task:
1. Grep Vector2Int across the repo, including docs and tests.
2. If there are still zero uses, delete Engine/Core/Vector2Int.cs.
3. If something does use it, do not delete it and report the call site.
4. Build Engine.

Done when: Vector2Int does not exist and the build passes.
```
