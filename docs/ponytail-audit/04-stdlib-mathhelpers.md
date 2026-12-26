# 04 — MathHelpers on System.Numerics

**Tag:** `stdlib`  
**Finding:** `QuaternionFromEuler` / `MatrixFromQuaternion` / `DecomposeTransform` can be replaced with `System.Numerics`.  
**Path:** `Math/MathHelpers.cs`

## Prompt

```
Do a ponytail fix: replace the hand-rolled quaternion/matrix/decompose code in MathHelpers with System.Numerics. Do not add a math library.

Convention that must stay:
- TransformComponent.Rotation is Euler radians (roll, pitch, yaw) = (X, Y, Z), order X→Y→Z.
- MathHelpers.QuaternionFromEuler matches Quaternion.CreateFromYawPitchRoll(euler.Z, euler.Y, euler.X), NOT (x,y,z).
- MathHelpers.MatrixFromQuaternion is equivalent to Matrix4x4.CreateFromQuaternion — the EulerToQuaternionToMatrix test already compares them.
- DecomposeTransform returns Euler, while Matrix4x4.Decompose returns a quaternion. Replacement: Matrix4x4.Decompose plus quaternion→engine Euler.
- games/IslandDash/assets/scripts/Core/GameMath.ToEngineEuler already documents the inverse of QuaternionFromEuler. You may move that one function into Math instead of writing a third copy.
- Production call sites: SceneComponents/TransformComponent.cs, Engine/Scene/Systems/AudioSystem.cs, Editor/Features/Scene/ModelHierarchySpawner.cs, Editor/Features/Viewport/Gizmos/TransformGizmoMath.cs, CameraController if it still exists.
- Degree/radian helpers (RadiansToDegrees, DegreesToRadians, ToDegrees, ToRadians) may stay — they are thin multipliers, not this finding.

Task:
1. Read Math/MathHelpers.cs, TransformComponent.GetTransform, Decompose call sites, and MathHelpersTests.
2. First add/keep a compatibility test: QuaternionFromEuler(v) == CreateFromYawPitchRoll(v.Z, v.Y, v.X), plus decompose on the import/gizmo test cases.
3. Switch implementations to System.Numerics. Keep the public MathHelpers API if game call sites use it — or update call sites if the API goes away. Pick the smaller diff.
4. Do not change Euler order or TRS multiply order (scale * rotation * translation).
5. Run tests/Engine.Tests/MathHelpersTests.cs, AssimpMatrixConversionTests, GlbNodeTransformImportTests, and gizmo/spawner tests if they exist.

Done when: TransformComponent, model import, and gizmos produce the same TRS, and the hand-rolled quaternion/matrix formulas are gone.
```
