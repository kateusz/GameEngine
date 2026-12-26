# 18. Usuń zdublowany MeshOptimizer z Engine.Tests

- **Tag:** `delete`
- **Ścieżki:** `tests/Engine.Tests/Engine.Tests.csproj`
- **Szacowany cut:** zbędny PackageReference (pakiet zostaje w Engine)
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`Evergine.Bindings.MeshOptimizer` jest potrzebny w `Engine/Renderer/Models/RuntimeMesh/RuntimeMeshLodSimplifier.cs`. Engine.Tests referencjonuje ten sam pakiet, ale testy nie importują API — jest tylko komentarz w `RuntimeMeshLodSimplifierTests.cs`. Engine.Tests już ma `ProjectReference` na Engine.

## Prompt do fixa

Skopiuj cały blok poniżej i wklej go jako zadanie dla agenta, który ma zrobić fix.

```text
## Wspólne zasady dla agenta wykonującego fix

- Repo: GameEngine (C# / .NET 10). Branch bazowy: `perf-impr`.
- Zrób **tylko ten jeden finding**. Nie ruszaj pozostałych punktów z audytu.
- Najpierw przeczytaj wskazane pliki i zrób grep callerów. Potem najmniejszy działający diff.
- Nie dodawaj nowych abstrakcji, pakietów ani warstw „na przyszłość”.
- Zachowanie runtime ma zostać takie samo, chyba że finding wprost usuwa martwy kod.
- Zaktualizuj testy i docs, które po zmianie kłamią.
- Zbuduj i uruchom testy, które ta zmiana może zepsuć.
- Nie commituj sekretów. Nie ruszaj `bin/`, `obj/`, `artifacts/`.

## Finding
`delete:` zdublowany `Evergine.Bindings.MeshOptimizer` w Engine.Tests. Replacement: referencja projektu Engine.

## Cel
Usuń zbędny PackageReference z testów. LOD simplifier i testy bez zmian.

## Zakres
1. Grep `Evergine` / `MeshOptimizer` w `tests/Engine.Tests`.
2. Usuń PackageReference z `tests/Engine.Tests/Engine.Tests.csproj`.
3. Zostaw pakiet w `Engine/Engine.csproj`.
4. Jeśli testy nagle nie widzą natywnej biblioteki, przywróć referencję i opisz dlaczego — ale najpierw sprawdź, czy ProjectReference wystarcza.

## Weryfikacja
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj --filter RuntimeMeshLodSimplifier`

## Gotowe gdy
Testy LOD przechodzą, a Engine.Tests nie deklaruje własnego MeshOptimizer, o ile restore/build na to pozwala.
```

