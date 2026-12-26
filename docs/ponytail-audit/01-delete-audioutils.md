# 01 — Usuń martwe AudioUtils

**Tag:** `delete`  
**Finding:** `AudioUtils` i jego plik testów. Nic w produkcji tego nie woła.  
**Ścieżka:** `Engine/Audio/AudioUtils.cs`

## Prompt

```
Zrób ponytail fix: usuń martwy kod AudioUtils. Nie refaktoruj audio. Nie dodawaj zamiennika.

Kontekst:
- Engine/Audio/AudioUtils.cs (~33 linie) ma DecibelToLinear, LinearToDecibel, SemitonesToPitch, PitchToSemitones, IsValidVolume, IsValidPitch.
- Jedyne wywołania AudioUtils.* są w tests/Engine.Tests/Audio/AudioUtilsTests.cs (~543 linie).
- Produkcja (OpenAL, AudioSystem, edytor) nie używa AudioUtils. InternalsVisibleTo("Engine.Tests") tylko tłumaczy, czemu testy widzą internal type.

Zadanie:
1. Grep całego repo za AudioUtils i potwierdź, że poza tymi dwoma plikami nie ma użyć.
2. Usuń Engine/Audio/AudioUtils.cs.
3. Usuń tests/Engine.Tests/Audio/AudioUtilsTests.cs. Jeśli katalog Audio/ w testach zostanie pusty, usuń katalog.
4. Nie ruszaj innych testów audio.
5. Zbuduj Engine.Tests i upewnij się, że nic nie zależy od usuniętych plików.

Gotowe gdy: brak AudioUtils w repo, Engine i Engine.Tests się kompilują.
```
