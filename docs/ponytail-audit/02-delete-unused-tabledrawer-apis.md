# 02. Usuń nieużywane API TableDrawer

- **Tag:** `delete`
- **Ścieżki:** `Editor/UI/Drawers/TableDrawer.cs`
- **Szacowany cut:** ~180 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`TableDrawer` ma rozbudowane API tabel. Jedyny caller produkcyjny to `Editor/Input/KeyboardShortcutsPanel.cs`, który używa tylko:
- `DrawTwoColumnTable`
- `DrawTableRow`
- `DrawColoredCell`

Nieużywane poza własnym plikiem:
- `ColumnDefinition`
- `DrawSelectableRow`
- `DrawEmptyTableMessage`
- `DrawDataTable`
- `DrawSortableHeader`
- `DrawSelectableDataTable` (oba overloady)
- `SetupColumns`

`BeginStandardTable` jest używane wewnętrznie przez `DrawTwoColumnTable` — zostaw, albo zinline'uj jeśli po cięciu zostanie jeden caller.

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
`delete:` nieużywane API `TableDrawer`. Replacement: zostaw tylko ścieżkę używaną przez panel skrótów.

## Cel
Wytnij martwe helpery tabel. Panel `KeyboardShortcutsPanel` ma dalej rysować dwukolumnową tabelę skrótów.

## Zakres
1. Przeczytaj `Editor/UI/Drawers/TableDrawer.cs` i `Editor/Input/KeyboardShortcutsPanel.cs`.
2. Grep `TableDrawer.` w całym repo (kod + docs/skills). Produkcyjny caller to tylko shortcuts panel.
3. Usuń nieużywane metody i `ColumnDefinition`.
4. Zostaw `DrawTwoColumnTable`, `DrawTableRow`, `DrawColoredCell` oraz to, czego one potrzebują.
5. Skills w `.claude/skills/` mogą opisywać stare API — zaktualizuj tylko jeśli zmiana zostawia kłamliwy opis używanego drawera. Nie przepisuj całej dokumentacji skilli, jeśli nie musisz.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep: `DrawDataTable`, `DrawSelectableDataTable`, `DrawSortableHeader`, `DrawSelectableRow` nie występują w `.cs`
- shortcuts panel nadal kompiluje się z `TableDrawer.DrawTwoColumnTable`

## Gotowe gdy
`TableDrawer` zawiera tylko kod potrzebny panelowi skrótów, a Editor się buduje.
```

