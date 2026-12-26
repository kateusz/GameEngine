# 03 — Usuń nieużywane skrypty CameraController

**Tag:** `delete`  
**Finding:** identyczne, nieużywane skrypty `CameraController` (żadna scena ich nie referencjonuje).  
**Ścieżki:** `Editor/assets/scripting/CameraController.cs`, `games/LightingShowcase/assets/scripts/CameraController.cs`

## Prompt

```
Zrób ponytail fix: usuń martwe skrypty CameraController. Nie ruszaj EditorCameraController — to inna klasa edytora.

Kontekst:
- Editor/assets/scripting/CameraController.cs (105 linii)
- games/LightingShowcase/assets/scripts/CameraController.cs (105 linii, identyczny diff)
- Żadna *.scene nie zawiera CameraController.
- Editor/Features/Viewport/EditorCameraController.cs to kamera viewportu edytora — ZOSTAW.
- LightingShowcase nie ma .csproj; skrypt i tak nie jest kompilowany jako gra w solucji.
- Editor kopiuje assets/** do output — po usunięciu pliku nie powinien już trafiać do output.

Zadanie:
1. Grep CameraController w *.scene, *.cs, docs. Potwierdź, że sceny nie ładują tych skryptów.
2. Usuń oba pliki CameraController.cs wskazane wyżej.
3. Jeśli games/LightingShowcase/assets/scripts/ zostanie pusty, usuń pusty katalog.
4. Zaktualizuj docs tylko jeśli wprost wskazują te pliki jako działający sample.
5. Nie dodawaj nowego kontrolera kamery.

Gotowe gdy: w repo nie ma tych dwóch skryptów, EditorCameraController działa bez zmian.
```
