# 02 — Shared OpenAL EFX helper

**Tag:** `shrink`  
**Finding:** EFX effect classes copy the same `GetProc`, delegates, and slot lifetime.  
**Path:** `Engine/Platform/OpenAL/Effects/`

## Prompt

```
Do a ponytail fix: cut duplication in OpenAL EFX. Effect behavior must stay the same.

Context:
- Engine/Platform/OpenAL/Effects/OpenALReverbEffect.cs (~153)
- Engine/Platform/OpenAL/Effects/OpenALEchoEffect.cs (~121)
- Engine/Platform/OpenAL/Effects/OpenALLowPassEffect.cs (~109)
- Reverb and Echo repeat: alGenEffects/alDeleteEffects/alEffecti/alEffectf/alGenAuxiliaryEffectSlots/alDeleteAuxiliaryEffectSlots/alAuxiliaryEffectSloti delegates, GetProc, effect+slot create, Dispose of slot/effect.
- LowPass uses filters (alGenFilters), not aux slots — do not force it into the same type if that makes the code longer. Shared GetProc and maybe a shared Dispose helper are enough.
- OpenALAudioEffectFactory creates effects and returns NoOpAudioEffect when EFX is missing. Do not change that.
- EFX is loaded through AL.GetProcAddress, not the Silk.NET.OpenAL.Extensions packages.

Task:
1. Read the three effect classes and the factory.
2. Extract only the truly repeated code (GetProc plus maybe shared effect/slot lifetime for Reverb and Echo) into one internal helper in the same folder.
3. Leave effect-specific constants and Apply() in the effect classes.
4. Do not change amount→parameter mapping, the macOS EAX reverb fallback, or logs beyond what the move requires.
5. Do not add interfaces, factories, or packages.
6. Run Engine.Tests audio tests if they exist. Build Engine.

Done when: the three effects behave as before, and shared EFX code lives in one place.
```
