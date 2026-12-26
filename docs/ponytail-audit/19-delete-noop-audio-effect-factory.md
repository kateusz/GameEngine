# 19 — Usuń NoOpAudioEffectFactory

**Tag:** `delete`  
**Finding:** `NoOpAudioEffectFactory` nie jest zarejestrowany; OpenAL factory już zwraca `NoOpAudioEffect`.  
**Ścieżka:** `Engine/Audio/NoOpAudioEffectFactory.cs`

## Prompt

```
Zrób ponytail fix: usuń martwą NoOpAudioEffectFactory. Zostaw NoOpAudioEffect.

Kontekst:
- Engine/Audio/NoOpAudioEffectFactory.cs — 8 linii, CreateEffect → new NoOpAudioEffect(type)
- Grep nazwy klasy trafia tylko w ten plik
- DI rejestruje IAudioEffectFactory → OpenALAudioEffectFactory
- OpenALAudioEffectFactory przy braku EFX albo błędzie tworzenia zwraca NoOpAudioEffect
- NoOpAudioEffect JEST używany — nie usuwaj

Zadanie:
1. Grep NoOpAudioEffectFactory.
2. Usuń Engine/Audio/NoOpAudioEffectFactory.cs.
3. Nie zmieniaj fallbacku w OpenALAudioEffectFactory.
4. Zbuduj Engine.

Gotowe gdy: fabryka no-op zniknęła, a efekty nadal spadają do NoOpAudioEffect gdy EFX nie działa.
```
