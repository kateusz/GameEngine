# 28 — Drobne leftover: CheckErrorAlways, OpenTK, Platformer

**Tag:** `delete`  
**Finding:** martwe `CheckErrorAlways`, phantom `Compile Remove` OpenTK, pusty `games/Platformer/`.  
**Ścieżki:** `Engine/Platform/OpenGL/OpenGLDebug.cs`, `Engine/Engine.csproj`, `games/Platformer/`

## Prompt

```
Zrób ponytail fix: usuń trzy drobne leftover. Nie ruszaj OpenGLDebug.CheckError — ten jest używany w DEBUG.

Kontekst:
- OpenGLDebug.CheckErrorAlways jest zdefiniowany i nigdzie nie wołany; call sites używają CheckError z [Conditional("DEBUG")]
- Engine/Engine.csproj ma Compile Remove="Platform\OpenTK\Audio\OpenTKAudioClip.cs", a katalog Platform/OpenTK nie istnieje
- games/Platformer/ zawiera tylko .gitignore (assets/scripts/.engine/, .engine/, /Builds/)

Zadanie:
1. Grep CheckErrorAlways, OpenTK, games/Platformer.
2. Usuń metodę CheckErrorAlways i jej XML docs. Zostaw CheckError i GetErrorDescription.
3. Usuń martwy Compile Remove z Engine.csproj.
4. Usuń games/Platformer/.gitignore i pusty katalog. Sprawdź, czy solucja albo docs nie wskazują Platformer jako gry.
5. Zbuduj Engine.

Gotowe gdy: te trzy leftover zniknęły, a CheckError nadal działa w DEBUG.
```
