# 03 — Delete unused CameraController scripts

**Tag:** `delete`  
**Finding:** identical unused `CameraController` scripts (no scene references them).  
**Paths:** `Editor/assets/scripting/CameraController.cs`, `games/LightingShowcase/assets/scripts/CameraController.cs`

## Prompt

```
Do a ponytail fix: delete the dead CameraController scripts. Do not touch EditorCameraController — that is a different editor class.

Context:
- Editor/assets/scripting/CameraController.cs (105 lines)
- games/LightingShowcase/assets/scripts/CameraController.cs (105 lines, identical diff)
- No *.scene contains CameraController.
- Editor/Features/Viewport/EditorCameraController.cs is the editor viewport camera — KEEP IT.
- LightingShowcase has no .csproj; the script is not compiled as a solution game anyway.
- Editor copies assets/** to output — after deletion the file should no longer land in output.

Task:
1. Grep CameraController in *.scene, *.cs, and docs. Confirm scenes do not load these scripts.
2. Delete both CameraController.cs files listed above.
3. If games/LightingShowcase/assets/scripts/ is then empty, delete the empty directory.
4. Update docs only if they point at these files as a working sample.
5. Do not add a new camera controller.

Done when: those two scripts are gone, and EditorCameraController is unchanged.
```
