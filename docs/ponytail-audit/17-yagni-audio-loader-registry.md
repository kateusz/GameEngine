# 17 — Stała tablica loaderów audio

**Tag:** `yagni`  
**Finding:** `RegisterLoader` / `UnregisterLoader` nie mają callerów.  
**Ścieżka:** `Engine/Audio/AudioLoaderRegistry.cs`

## Prompt

```
Zrób ponytail fix: AudioLoaderRegistry ma być stałą tablicą wav/ogg, bez plugin API.

Kontekst:
- Engine/Audio/AudioLoaderRegistry.cs startuje z WavLoader i OggLoader
- RegisterLoader i UnregisterLoader nie są wołane nigdzie poza definicją
- GetLoader / IsSupported / LoadAudio są używane przy dekodowaniu
- docs/architecture/audio-system.md pisze "extensible via RegisterLoader"

Zadanie:
1. Grep RegisterLoader, UnregisterLoader, AudioLoaderRegistry.
2. Usuń RegisterLoader i UnregisterLoader. Zostaw wybór loadera po CanLoad.
3. Loaders może zostać readonly listą dwóch instancji.
4. Zaktualizuj docs/architecture/audio-system.md — bez zdania o rozszerzaniu przez RegisterLoader.
5. Uruchom testy audio jeśli są. Zbuduj Engine.

Gotowe gdy: .wav i .ogg nadal się ładują, a rejestr nie udaje systemu pluginów.
```
