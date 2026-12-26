# 10 — Usuń nieużywany sky.hdr w LightingShowcase

**Tag:** `delete`  
**Finding:** `games/LightingShowcase/assets/sky.hdr` (23 MB) nie jest używany; scena nie ma skyboxa.  
**Ścieżka:** `games/LightingShowcase/assets/sky.hdr`

## Prompt

```
Zrób ponytail fix: usuń nieużywany HDR z LightingShowcase. Nie usuwaj całego sample ani sceny.

Kontekst:
- games/LightingShowcase/assets/sky.hdr waży ~23 MB
- games/LightingShowcase/assets/scenes/lighting-showcase.scene nie ustawia Skybox i nie referencjonuje sky.hdr
- Editor/assets/scenes/lighting-showcase.scene to osobna kopia używana przez edytor i testy — nie ruszaj jej w tym findingu
- README wskazuje games/LightingShowcase/ jako sample oświetlenia — folder zostaje

Zadanie:
1. Grep sky.hdr i "Skybox" w games/LightingShowcase. Potwierdź brak referencji.
2. Usuń games/LightingShowcase/assets/sky.hdr.
3. Nie ruszaj innych assetów, scen ani Editor/assets.
4. Jeśli git LFS albo .gitignore traktuje hdr specjalnie, tylko usuń plik.

Gotowe gdy: pliku nie ma, scena LightingShowcase jest nietknięta.
```
