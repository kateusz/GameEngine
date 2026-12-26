# 04 — MathHelpers na System.Numerics

**Tag:** `stdlib`  
**Finding:** `QuaternionFromEuler` / `MatrixFromQuaternion` / `DecomposeTransform` da się zastąpić `System.Numerics`.  
**Ścieżka:** `Math/MathHelpers.cs`

## Prompt

```
Zrób ponytail fix: zastąp ręczny quaternion/matrix/decompose w MathHelpers przez System.Numerics. Nie dodawaj biblioteki math.

Kontekst konwencji (musi zostać):
- TransformComponent.Rotation to Euler w radianach (roll, pitch, yaw) = (X, Y, Z), kolejność X→Y→Z.
- MathHelpers.QuaternionFromEuler odpowiada Quaternion.CreateFromYawPitchRoll(euler.Z, euler.Y, euler.X), NIE (x,y,z).
- MathHelpers.MatrixFromQuaternion jest równoważne Matrix4x4.CreateFromQuaternion — test EulerToQuaternionToMatrix już to porównuje.
- DecomposeTransform zwraca Euler, a Matrix4x4.Decompose zwraca quaternion. Zamiana: Matrix4x4.Decompose + konwersja quaternion→Euler silnika.
- games/IslandDash/assets/scripts/Core/GameMath.ToEngineEuler już dokumentuje odwrotność QuaternionFromEuler. Możesz przenieść tę jedną funkcję do Math, zamiast pisać trzecią kopię.
- Call sites produkcyjne: SceneComponents/TransformComponent.cs, Engine/Scene/Systems/AudioSystem.cs, Editor/Features/Scene/ModelHierarchySpawner.cs, Editor/Features/Viewport/Gizmos/TransformGizmoMath.cs, CameraController jeśli jeszcze istnieje.
- Helpery stopni/radianów (RadiansToDegrees, DegreesToRadians, ToDegrees, ToRadians) mogą zostać — to cienkie mnożniki, nie ten finding.

Zadanie:
1. Przeczytaj Math/MathHelpers.cs, TransformComponent.GetTransform, Decompose call sites i MathHelpersTests.
2. Najpierw dodaj/utrzymaj test zgodności: QuaternionFromEuler(v) == CreateFromYawPitchRoll(v.Z, v.Y, v.X) oraz decompose na przypadkach z testów importu/gizmo.
3. Podmień implementacje na System.Numerics. Zachowaj publiczne API MathHelpers, jeśli call sites gier z niego korzystają — albo podmień call sites, jeśli API znika. Wybierz mniejszy diff.
4. Nie zmieniaj kolejności Eulerów ani mnożenia TRS (scale * rotation * translation).
5. Uruchom tests/Engine.Tests/MathHelpersTests.cs, AssimpMatrixConversionTests, GlbNodeTransformImportTests oraz testy gizmos/spawnera jeśli są.

Gotowe gdy: TransformComponent, import modeli i gizmo dają te same TRS, a ręczne wzory quaternion/macierzy zniknęły.
```
