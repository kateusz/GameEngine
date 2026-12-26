# 28 — Small leftovers: CheckErrorAlways, OpenTK, Platformer

**Tag:** `delete`  
**Finding:** dead `CheckErrorAlways`, phantom OpenTK `Compile Remove`, empty `games/Platformer/`.  
**Paths:** `Engine/Platform/OpenGL/OpenGLDebug.cs`, `Engine/Engine.csproj`, `games/Platformer/`

## Prompt

```
Do a ponytail fix: delete three small leftovers. Do not touch OpenGLDebug.CheckError — that one is used in DEBUG.

Context:
- OpenGLDebug.CheckErrorAlways is defined and never called; call sites use CheckError with [Conditional("DEBUG")]
- Engine/Engine.csproj has Compile Remove="Platform\OpenTK\Audio\OpenTKAudioClip.cs", and Platform/OpenTK does not exist
- games/Platformer/ contains only .gitignore (assets/scripts/.engine/, .engine/, /Builds/)

Task:
1. Grep CheckErrorAlways, OpenTK, games/Platformer.
2. Delete the CheckErrorAlways method and its XML docs. Keep CheckError and GetErrorDescription.
3. Delete the dead Compile Remove from Engine.csproj.
4. Delete games/Platformer/.gitignore and the empty directory. Check whether the solution or docs point at Platformer as a game.
5. Build Engine.

Done when: those three leftovers are gone, and CheckError still works in DEBUG.
```
