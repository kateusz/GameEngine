# 12 — Usuń martwe paczki NuGet

**Tag:** `delete`  
**Finding:** nieużywane paczki: CSharpFunctionalExtensions, ZLinq, Silk.NET.OpenAL.Extensions.*, Editor StbImageSharp, ECS.Tests Bogus.  
**Ścieżka:** `Engine/Engine.csproj`

## Prompt

```
Zrób ponytail fix: usuń nieużywane PackageReference. Nie ruszaj paczek, które mają callery.

Kontekst (zweryfikuj greppem przed usunięciem):
- CSharpFunctionalExtensions w Engine/Engine.csproj — zero using / Result / Maybe w .cs
- ZLinq w Engine/Engine.csproj — jedyne użycie: Editor/ComponentEditors/Audio/AudioSourceComponentEditor.cs, linia AsValueEnumerable().Any(...). Zamień na zwykłe .Any(...) i usuń using ZLinq. Nie przenoś ZLinq do Editor.
- Silk.NET.OpenAL.Extensions.EXT i Silk.NET.OpenAL.Extensions.Soft w Engine.csproj — EFX idzie przez AL.GetProcAddress, brak usingów Extensions
- StbImageSharp w Editor/Editor.csproj — Editor nie dekoduje obrazów; robi to Engine/Platform/OpenGL/TextureFileDecoder.cs
- Bogus w tests/ECS.Tests/ECS.Tests.csproj — brak Faker/Bogus w ECS.Tests. NIE usuwaj Bogus z Engine.Tests — tam Faker jest używany.

Zostaw: Pfim, StbImageSharp w Engine, NVorbis, BCnEncoder.Net, MeshOptimizer, DryIoc, Serilog, Silk.NET.OpenGL/Windowing/Input/Assimp/OpenAL, OpenAL.Soft, Box2D, FolderBrowserEx.

Zadanie:
1. Grep każdej paczki. Jeśli znajdziesz prawdziwe użycie, zostaw ją i napisz to w podsumowaniu.
2. Zamień ZLinq Any na LINQ.
3. Usuń martwe PackageReference.
4. dotnet restore && dotnet build. Uruchom ECS.Tests i test AudioSource jeśli jest.

Gotowe gdy: solucja się buduje bez tych paczek, a dekodowanie tekstur i EFX działają jak wcześniej.
```
