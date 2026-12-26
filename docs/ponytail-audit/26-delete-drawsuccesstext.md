# 26. Usuń nieużywany TextDrawer.DrawSuccessText

- **Tag:** `delete`
- **Ścieżki:** `Editor/UI/Drawers/TextDrawer.cs`
- **Szacowany cut:** 1 linia + ewentualny XML
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`TextDrawer.DrawSuccessText` nie ma callerów w `*.cs`. Używane są `DrawColoredText`, `DrawErrorText`, `DrawWarningText`, `DrawInfoText`. Wzmianki są tylko w skillach.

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
`delete:` nieużywany `DrawSuccessText`. Replacement: `DrawColoredText`, gdy ktoś kiedyś będzie potrzebował zielonego tekstu.

## Cel
Usuń martwą metodę. Pozostałe helpery tekstu bez zmian.

## Zakres
1. Grep `DrawSuccessText`.
2. Usuń metodę z `TextDrawer.cs`.
3. Nie ruszaj `DrawErrorText` / `DrawWarningText` / `DrawInfoText`.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep `DrawSuccessText` w `*.cs` = 0

## Gotowe gdy
Metoda zniknęła, Editor się buduje.
```

