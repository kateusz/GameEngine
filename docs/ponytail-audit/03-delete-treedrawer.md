# 03. Usuń nieużywany TreeDrawer

- **Tag:** `delete`
- **Ścieżki:** `Editor/UI/Drawers/TreeDrawer.cs`
- **Szacowany cut:** 140 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`Editor/UI/Drawers/TreeDrawer.cs` nie ma żadnego callera w kodzie C#. Jedyne wzmianki są w skillach `.claude/skills/editor-ui-*`. Hierarchia sceny rysuje drzewo własnym kodem w `SceneHierarchyPanel`, nie przez `TreeDrawer`.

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
`delete:` nieużywany `TreeDrawer`. Replacement: nic; istniejące panele już rysują drzewa bez niego.

## Cel
Usuń martwy drawer. Nie migruj `SceneHierarchyPanel` na `TreeDrawer`.

## Zakres
1. Grep `TreeDrawer` w całym repo.
2. Potwierdź zero callerów w `*.cs`.
3. Usuń `Editor/UI/Drawers/TreeDrawer.cs`.
4. Jeśli skill/docs w `.claude/skills/` wymagają `TreeDrawer` jako checklisty, popraw tylko te checklisty, które po usunięciu pliku są fałszywe. Nie przebudowuj systemu drawerów.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep `TreeDrawer` w `*.cs` = 0 trafień

## Gotowe gdy
Plik nie istnieje, Editor się buduje, hierarchia sceny nie była ruszana.
```

