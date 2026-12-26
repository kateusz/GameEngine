# 01. Usuń nieużywany host Sandbox

- **Tag:** `delete`
- **Ścieżki:** `Sandbox/`, `GameEngine.sln`, komentarz w `Engine/Core/Application.cs`
- **Szacowany cut:** ~239 linii C# + projekt + asset
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Host `Sandbox` to osobny exe z kafelkową mapą 2D. Jest w `GameEngine.sln`, więc `dotnet build` solution go kompiluje, ale:
- CI nie uruchamia Sandbox i nie ma dla niego osobnego joba,
- README i `docs/` go nie opisują,
- żaden inny projekt go nie referencjonuje.

To leftover playground. Editor, Runtime i Benchmark pokrywają realne hosty.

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
`delete:` nieużywany host Sandbox. Replacement: nic.

## Cel
Usuń projekt `Sandbox` z repozytorium, bo nie jest używany przez CI, docs ani inne projekty.

## Zakres
1. Usuń katalog `Sandbox/` (Program, Application, Layer, csproj, assets).
2. Usuń projekt Sandbox z `GameEngine.sln` (wpis Project, konfiguracje, NestedProjects jeśli są).
3. Zaktualizuj komentarz w `Engine/Core/Application.cs`, który wymienia `(Editor, Runtime, Sandbox)`.
4. Grep całego repo po `Sandbox` i posprzątaj pozostałe martwe odwołania (poza historią git).
5. Nie ruszaj Editor, Runtime ani Benchmark.

## Weryfikacja
- `dotnet build GameEngine.sln`
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj --no-restore` jeśli restore już było; inaczej zwykły `dotnet test`
- grep: brak `Sandbox` w plikach źródłowych i solution, poza ewentualnym CHANGELOG jeśli go nie ruszasz

## Gotowe gdy
Solution buduje się bez projektu Sandbox, a żaden host produkcyjny nie zależy od usuniętych plików.
```

