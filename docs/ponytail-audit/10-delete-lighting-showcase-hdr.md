# 10 — Delete unused LightingShowcase sky.hdr

**Tag:** `delete`  
**Finding:** `games/LightingShowcase/assets/sky.hdr` (23 MB) is unused; the scene has no skybox.  
**Path:** `games/LightingShowcase/assets/sky.hdr`

## Prompt

```
Do a ponytail fix: delete the unused HDR from LightingShowcase. Do not delete the whole sample or the scene.

Context:
- games/LightingShowcase/assets/sky.hdr is ~23 MB
- games/LightingShowcase/assets/scenes/lighting-showcase.scene does not set Skybox and does not reference sky.hdr
- Editor/assets/scenes/lighting-showcase.scene is a separate copy used by the editor and tests — do not touch it in this finding
- README points at games/LightingShowcase/ as the lighting sample — keep the folder

Task:
1. Grep sky.hdr and "Skybox" under games/LightingShowcase. Confirm there is no reference.
2. Delete games/LightingShowcase/assets/sky.hdr.
3. Do not touch other assets, scenes, or Editor/assets.
4. If git LFS or .gitignore treats hdr specially, only delete the file.

Done when: the file is gone and the LightingShowcase scene is untouched.
```
