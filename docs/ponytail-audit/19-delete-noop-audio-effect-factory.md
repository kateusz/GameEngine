# 19 — Delete NoOpAudioEffectFactory

**Tag:** `delete`  
**Finding:** `NoOpAudioEffectFactory` is not registered; the OpenAL factory already returns `NoOpAudioEffect`.  
**Path:** `Engine/Audio/NoOpAudioEffectFactory.cs`

## Prompt

```
Do a ponytail fix: delete the dead NoOpAudioEffectFactory. Keep NoOpAudioEffect.

Context:
- Engine/Audio/NoOpAudioEffectFactory.cs — 8 lines, CreateEffect → new NoOpAudioEffect(type)
- Grep of the class name hits only this file
- DI registers IAudioEffectFactory → OpenALAudioEffectFactory
- OpenALAudioEffectFactory returns NoOpAudioEffect when EFX is missing or effect creation fails
- NoOpAudioEffect IS used — do not delete it

Task:
1. Grep NoOpAudioEffectFactory.
2. Delete Engine/Audio/NoOpAudioEffectFactory.cs.
3. Do not change the fallback in OpenALAudioEffectFactory.
4. Build Engine.

Done when: the no-op factory is gone, and effects still fall back to NoOpAudioEffect when EFX is unavailable.
```
