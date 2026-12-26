# 11 — Zetnij nieużywane przeciążenia DrawQuad

**Tag:** `shrink`  
**Finding:** osiem przeciążeń `DrawQuad`; produkcja używa dwóch `Matrix4x4`, `SubTexture2D` i testy `Vector3`+kolor.  
**Ścieżka:** `Engine/Renderer/Pipeline/IGraphics2D.cs`

## Prompt

```
Zrób ponytail fix: usuń nieużywane przeciążenia IGraphics2D.DrawQuad. Nie zmieniaj batchowania ani wyglądu sprite'ów.

Kontekst — realne call sites poza definicją i fake BenchmarkCategoryTests:
- SceneRenderPipeline: DrawQuad(Matrix4x4, texture, coords, ...) oraz DrawQuad(Matrix4x4, color, entityId)
- CameraGizmoDrawer, Benchmark2DRunner: Matrix4x4
- Sandbox2DLayer: DrawQuad(Vector3, size, rotation, SubTexture2D)
- Graphics testy: Vector3 + size + color; Matrix4x4 + color + entityId
- Brak produkcyjnych callerów: Vector2+color, Vector2+texture, Vector3+texture+coords, Vector3+rotation+texture+coords

Zadanie:
1. Grep DrawQuad w całym repo, łącznie z games/ i testami.
2. Zostaw tylko przeciążenia, które mają callery. Jeśli Sandbox albo test potrzebuje Vector3+color albo SubTexture2D, zostaw te.
3. Usuń martwe metody z IGraphics2D, Graphics2D i fake IGraphics2D w testach.
4. Nie zmieniaj DrawQuad(Matrix4x4, ...) — to ścieżka sceny.
5. Zaktualizuj XML docs na IGraphics2D jeśli opisują usunięte overloads.
6. Uruchom Engine.GraphicsTests związane z Graphics2D oraz Engine.Tests. Zbuduj Sandbox i Benchmark.

Gotowe gdy: scena 2D, sandbox i gizmo kamery rysują jak wcześniej, a martwe overloads zniknęły.
```
