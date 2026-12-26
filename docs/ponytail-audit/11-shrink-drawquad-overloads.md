# 11 — Drop unused DrawQuad overloads

**Tag:** `shrink`  
**Finding:** eight `DrawQuad` overloads; production uses the two `Matrix4x4` draws, the `SubTexture2D` draw, and tests use `Vector3`+color.  
**Path:** `Engine/Renderer/Pipeline/IGraphics2D.cs`

## Prompt

```
Do a ponytail fix: remove unused IGraphics2D.DrawQuad overloads. Do not change batching or sprite appearance.

Context — real call sites besides the definition and the BenchmarkCategoryTests fake:
- SceneRenderPipeline: DrawQuad(Matrix4x4, texture, coords, ...) and DrawQuad(Matrix4x4, color, entityId)
- CameraGizmoDrawer, Benchmark2DRunner: Matrix4x4
- Sandbox2DLayer: DrawQuad(Vector3, size, rotation, SubTexture2D)
- Graphics tests: Vector3 + size + color; Matrix4x4 + color + entityId
- No production callers: Vector2+color, Vector2+texture, Vector3+texture+coords, Vector3+rotation+texture+coords

Task:
1. Grep DrawQuad across the repo, including games/ and tests.
2. Keep only overloads that have callers. If Sandbox or a test needs Vector3+color or SubTexture2D, keep those.
3. Delete dead methods from IGraphics2D, Graphics2D, and the fake IGraphics2D in tests.
4. Do not change DrawQuad(Matrix4x4, ...) — that is the scene path.
5. Update XML docs on IGraphics2D if they describe removed overloads.
6. Run Engine.GraphicsTests related to Graphics2D and Engine.Tests. Build Sandbox and Benchmark.

Done when: 2D scenes, sandbox, and the camera gizmo draw as before, and the dead overloads are gone.
```
