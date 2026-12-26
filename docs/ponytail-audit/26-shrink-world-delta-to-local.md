# 26 — Wspólny WorldDeltaToLocal

**Tag:** `shrink`  
**Finding:** `MoveTool` i `ScaleTool` duplikują `WorldDeltaToLocal`.  
**Ścieżka:** `Editor/Features/Viewport/Tools/MoveTool.cs`

## Prompt

```
Zrób ponytail fix: jedna kopia WorldDeltaToLocal dla narzędzi viewportu.

Kontekst:
- Editor/Features/Viewport/Tools/MoveTool.cs i ScaleTool.cs mają identyczne private static WorldDeltaToLocal oraz ToLocal
- Matematyka: world = local * parentWorld; delta świata mapowana do parent-local przez odwrotności macierzy
- ImGuizmo na Windows omija tę ścieżkę; fallback 2D nadal jej używa na macOS
- Nie scalaj całych Move/Scale/Rotate — różnią się osiami i uchwytami

Zadanie:
1. Przeczytaj obie metody w MoveTool i ScaleTool. Potwierdź, że są identyczne.
2. Przenieś WorldDeltaToLocal (i ToLocal jeśli też identyczne) do istniejącego typu w Tools/ albo Gizmos/, np. obok TransformGizmoMath. Nie twórz nowego serwisu DI.
3. MoveTool i ScaleTool wołają wspólną metodę.
4. Nie zmieniaj zachowania drag.
5. Zbuduj Editor. Jeśli są testy gizmo/tools, uruchom je.

Gotowe gdy: move i scale dają ten sam local delta, a duplikat zniknął.
```
