# 06. Usuń nieużywane metody ButtonDrawer

- **Tag:** `delete`
- **Ścieżki:** `Editor/UI/Drawers/ButtonDrawer.cs`
- **Szacowany cut:** ~77 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

W `ButtonDrawer` produkcyjnie używane są m.in. `DrawButton`, `DrawCompactButton`, `DrawModalButton`, `DrawColoredButton`, `DrawIconButton`, `DrawTransparentIconButton`, `DrawSmallButton`, `DrawModalButtonPair`, `BeginCenteredModalButtons`, `DrawCenteredModalButton`, `DrawCenteredModalButtonPair`, `DrawCenteredModalButtonRow`.

Zero callerów poza własnym plikiem:
- `DrawFullWidthButton`
- `DrawToolbarButtonGroup`
- `DrawToggleButton`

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
`delete:` nieużywane `DrawFullWidthButton`, `DrawToolbarButtonGroup`, `DrawToggleButton`. Replacement: istniejące `DrawButton` / `DrawCompactButton`.

## Cel
Wytnij trzy martwe helpery. Nie zmieniaj wyglądu istniejących przycisków edytora.

## Zakres
1. Grep każdej z trzech metod w całym repo.
2. Potwierdź brak callerów w `*.cs`.
3. Usuń metody i ich XML docs z `ButtonDrawer.cs`.
4. Nie ruszaj pozostałych metod `ButtonDrawer`.
5. Skills mogą wspominać stare API — popraw tylko jeśli zostawiasz oczywiste kłamstwo w checklistach; nie rób wielkiego rewrite skilli.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep trzech nazw w `*.cs` = 0

## Gotowe gdy
Martwe metody zniknęły, a używane przyciski edytora kompilują się bez zmian.
```

