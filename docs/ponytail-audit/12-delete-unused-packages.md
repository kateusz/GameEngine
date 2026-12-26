# 12 — Delete unused NuGet packages

**Tag:** `delete`  
**Finding:** unused packages: CSharpFunctionalExtensions, ZLinq, Silk.NET.OpenAL.Extensions.*, Editor StbImageSharp, ECS.Tests Bogus.  
**Path:** `Engine/Engine.csproj`

## Prompt

```
Do a ponytail fix: remove unused PackageReference entries. Do not touch packages that have callers.

Context (verify with grep before deleting):
- CSharpFunctionalExtensions in Engine/Engine.csproj — zero using / Result / Maybe in .cs
- ZLinq in Engine/Engine.csproj — only use: Editor/ComponentEditors/Audio/AudioSourceComponentEditor.cs, AsValueEnumerable().Any(...). Replace with plain .Any(...) and remove using ZLinq. Do not move ZLinq to Editor.
- Silk.NET.OpenAL.Extensions.EXT and Silk.NET.OpenAL.Extensions.Soft in Engine.csproj — EFX goes through AL.GetProcAddress; no Extensions usings
- StbImageSharp in Editor/Editor.csproj — Editor does not decode images; Engine/Platform/OpenGL/TextureFileDecoder.cs does
- Bogus in tests/ECS.Tests/ECS.Tests.csproj — no Faker/Bogus in ECS.Tests. Do NOT remove Bogus from Engine.Tests — Faker is used there.

Keep: Pfim, StbImageSharp in Engine, NVorbis, BCnEncoder.Net, MeshOptimizer, DryIoc, Serilog, Silk.NET.OpenGL/Windowing/Input/Assimp/OpenAL, OpenAL.Soft, Box2D, FolderBrowserEx.

Task:
1. Grep each package. If you find a real use, keep it and say so in the summary.
2. Replace the ZLinq Any with LINQ.
3. Remove the dead PackageReference entries.
4. dotnet restore && dotnet build. Run ECS.Tests and the AudioSource test if it exists.

Done when: the solution builds without those packages, and texture decode plus EFX still work.
```
