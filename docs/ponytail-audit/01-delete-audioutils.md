# 01 — Delete unused AudioUtils

**Tag:** `delete`  
**Finding:** `AudioUtils` and its test file. Nothing in production calls it.  
**Path:** `Engine/Audio/AudioUtils.cs`

## Prompt

```
Do a ponytail fix: delete dead AudioUtils code. Do not refactor audio. Do not add a replacement.

Context:
- Engine/Audio/AudioUtils.cs (~33 lines) has DecibelToLinear, LinearToDecibel, SemitonesToPitch, PitchToSemitones, IsValidVolume, IsValidPitch.
- The only AudioUtils.* calls are in tests/Engine.Tests/Audio/AudioUtilsTests.cs (~543 lines).
- Production (OpenAL, AudioSystem, editor) does not use AudioUtils. InternalsVisibleTo("Engine.Tests") only explains why tests can see the internal type.

Task:
1. Grep the whole repo for AudioUtils and confirm there are no uses outside those two files.
2. Delete Engine/Audio/AudioUtils.cs.
3. Delete tests/Engine.Tests/Audio/AudioUtilsTests.cs. If tests/Audio/ is then empty, delete the directory.
4. Do not touch other audio tests.
5. Build Engine.Tests and confirm nothing depends on the deleted files.

Done when: AudioUtils is gone from the repo, and Engine plus Engine.Tests compile.
```
