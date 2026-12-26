# 29 — Drop the win-x86 RID

**Tag:** `yagni`  
**Finding:** publish accepts `win-x86`, while the host publishes x64/ARM64.  
**Path:** `Editor/Publisher/PlatformDetection.cs`

## Prompt

```
Do a ponytail fix: remove win-x86 from the publish RID list. Do not touch linux RIDs — IslandDash and Runtime publish use them.

Context:
- PlatformDetection.SupportedRuntimeIdentifiers includes win-x86
- DetectCurrentPlatform never returns win-x86 (only win-x64 / win-arm64)
- README: "API also accepts win-x86"
- Tests: tests/Editor.Tests/Publisher/PlatformDetectionTests.cs expect win-x86 on the list and a display name
- GamePublisher.Validate checks SupportedRuntimeIdentifiers
- Windows OpenAL copy in Engine.csproj already takes win-x64 native — x86 is not actually shipped

Task:
1. Grep win-x86 in the repo.
2. Remove win-x86 from SupportedRuntimeIdentifiers and GetPlatformDisplayName.
3. Update PlatformDetection tests and the README.
4. If the Export UI lists RIDs from that array, x86 disappears on its own.
5. Run Editor.Tests publisher tests. Build Editor.

Done when: publish does not offer win-x86, and win-x64/arm64 plus linux/osx remain.
```
