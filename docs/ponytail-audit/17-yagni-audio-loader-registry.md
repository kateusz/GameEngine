# 17 — Fixed audio loader table

**Tag:** `yagni`  
**Finding:** `RegisterLoader` / `UnregisterLoader` have no callers.  
**Path:** `Engine/Audio/AudioLoaderRegistry.cs`

## Prompt

```
Do a ponytail fix: AudioLoaderRegistry should be a fixed wav/ogg table, with no plugin API.

Context:
- Engine/Audio/AudioLoaderRegistry.cs starts with WavLoader and OggLoader
- RegisterLoader and UnregisterLoader are not called anywhere except the definition
- GetLoader / IsSupported / LoadAudio are used during decode
- docs/architecture/audio-system.md says "extensible via RegisterLoader"

Task:
1. Grep RegisterLoader, UnregisterLoader, AudioLoaderRegistry.
2. Delete RegisterLoader and UnregisterLoader. Keep loader selection by CanLoad.
3. Loaders may stay a readonly list of the two instances.
4. Update docs/architecture/audio-system.md — drop the RegisterLoader extensibility sentence.
5. Run audio tests if they exist. Build Engine.

Done when: .wav and .ogg still load, and the registry no longer pretends to be a plugin system.
```
