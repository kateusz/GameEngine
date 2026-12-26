# 26 — Shared WorldDeltaToLocal

**Tag:** `shrink`  
**Finding:** `MoveTool` and `ScaleTool` duplicate `WorldDeltaToLocal`.  
**Path:** `Editor/Features/Viewport/Tools/MoveTool.cs`

## Prompt

```
Do a ponytail fix: one copy of WorldDeltaToLocal for viewport tools.

Context:
- Editor/Features/Viewport/Tools/MoveTool.cs and ScaleTool.cs have identical private static WorldDeltaToLocal and ToLocal
- Math: world = local * parentWorld; world delta mapped into parent-local through matrix inverses
- ImGuizmo on Windows skips this path; the 2D fallback still uses it on macOS
- Do not merge whole Move/Scale/Rotate tools — they differ in axes and handles

Task:
1. Read both methods in MoveTool and ScaleTool. Confirm they are identical.
2. Move WorldDeltaToLocal (and ToLocal if also identical) into an existing type under Tools/ or Gizmos/, for example next to TransformGizmoMath. Do not create a new DI service.
3. MoveTool and ScaleTool call the shared method.
4. Do not change drag behavior.
5. Build Editor. If gizmo/tool tests exist, run them.

Done when: move and scale produce the same local delta, and the duplicate is gone.
```
