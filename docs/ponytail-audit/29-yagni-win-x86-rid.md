# 29 — Usuń RID win-x86

**Tag:** `yagni`  
**Finding:** publish akceptuje `win-x86`, a host publikuje x64/ARM64.  
**Ścieżka:** `Editor/Publisher/PlatformDetection.cs`

## Prompt

```
Zrób ponytail fix: usuń win-x86 z listy RID publish. Nie ruszaj linux RID — IslandDash i Runtime publish ich używają.

Kontekst:
- PlatformDetection.SupportedRuntimeIdentifiers zawiera win-x86
- DetectCurrentPlatform nigdy nie zwraca win-x86 (tylko win-x64 / win-arm64)
- README: "API also accepts win-x86"
- Testy: tests/Editor.Tests/Publisher/PlatformDetectionTests.cs oczekują win-x86 na liście i display name
- GamePublisher.Validate sprawdza SupportedRuntimeIdentifiers
- Copy OpenAL Windows w Engine.csproj i tak bierze win-x64 native — x86 i tak nie jest dowiezione

Zadanie:
1. Grep win-x86 w repo.
2. Usuń win-x86 z SupportedRuntimeIdentifiers i GetPlatformDisplayName.
3. Zaktualizuj testy PlatformDetection i README.
4. Jeśli UI Export listuje RID z tej tablicy, x86 zniknie sam.
5. Uruchom Editor.Tests publisher. Zbuduj Editor.

Gotowe gdy: publish nie oferuje win-x86, a win-x64/arm64 i linux/osx zostają.
```
