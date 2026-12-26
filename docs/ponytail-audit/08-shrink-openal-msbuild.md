# 08 — Wspólny MSBuild dla OpenAL Soft

**Tag:** `shrink`  
**Finding:** targety kopiowania OpenAL Soft są powielone w csproj hostów.  
**Ścieżka:** `Engine/Engine.csproj`

## Prompt

```
Zrób ponytail fix: jeden wspólny plik MSBuild do kopiowania natywnego OpenAL Soft. Nie zmieniaj które biblioteki są kopiowane.

Kontekst:
- Engine/Engine.csproj, Editor/Editor.csproj, Sandbox/Sandbox.csproj kopiują CopyOpenALNative (Windows) i CopyOpenALSoftMacOS
- Benchmark/Benchmark.csproj ma tylko Windows CopyOpenALNative
- Runtime/Runtime.csproj ma CopyOpenALNative oraz AddOpenALToPublish (Windows NuGet, Linux native/openal-soft, macOS Homebrew)
- Engine ma już Engine/Engine.Shaders.props importowany przez hosty — ten sam wzorzec
- Ścieżki Windows: USERPROFILE\.nuget\packages\openal.soft\1.23.1\... albo NuGetPackageRoot w publish
- macOS: /opt/homebrew/... i /usr/local/...
- Linux publish: native/openal-soft/$(RuntimeIdentifier)/libopenal.so.1

Zadanie:
1. Przeczytaj wszystkie bloki OpenAL w wymienionych csproj. Zachowaj różnice host vs publish.
2. Wydziel wspólne targety do jednego .props (np. Engine/OpenAL.Native.props). Hosty importują plik. Publish-specific target może zostać w Runtime albo w tym samym props pod warunkiem RuntimeIdentifier.
3. Usuń zduplikowane targety z csproj.
4. Nie zmieniaj wersji OpenAL.Soft ani vendored Linux binary.
5. Zbuduj Engine, Editor, Runtime, Sandbox, Benchmark na tej maszynie. Jeśli publish targetów nie da się odpalić, przynajmniej upewnij się, że Runtime.csproj nadal definiuje AddOpenALToPublish z tymi samymi ścieżkami.

Gotowe gdy: każdy host nadal dostaje OpenAL, a logika copy żyje w jednym props.
```
