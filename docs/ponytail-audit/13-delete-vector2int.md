# 13 — Usuń Vector2Int

**Tag:** `delete`  
**Finding:** `Vector2Int` nie ma callerów.  
**Ścieżka:** `Engine/Core/Vector2Int.cs`

## Prompt

```
Zrób ponytail fix: usuń martwy typ Vector2Int.

Kontekst:
- Engine/Core/Vector2Int.cs (~53 linie z XML docs)
- Grep Vector2Int w repo trafia tylko w ten plik
- Silnik używa System.Numerics.Vector2 / Vector2D z Silk.NET gdzie trzeba

Zadanie:
1. Grep Vector2Int w całym repo, łącznie z docs i testami.
2. Jeśli nadal zero użyć, usuń Engine/Core/Vector2Int.cs.
3. Jeśli coś jednak używa, nie usuwaj i zgłoś call site.
4. Zbuduj Engine.

Gotowe gdy: Vector2Int nie istnieje, build przechodzi.
```
