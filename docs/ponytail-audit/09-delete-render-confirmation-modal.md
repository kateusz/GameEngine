# 09. Usuń nieużywany RenderConfirmationModal

- **Tag:** `delete`
- **Ścieżki:** `Editor/UI/Drawers/ModalDrawer.cs`
- **Szacowany cut:** ~42 linie
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`ModalDrawer.RenderConfirmationModal` nie ma callerów. Potwierdzenia w edytorze idą przez `BeginCenteredModal` (np. `UnsavedSceneGuard`, zamykanie sceny) albo `RenderMessageBox`. Metoda dodatkowo ignoruje `cancelLabel` (`_ = cancelLabel`).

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
`delete:` nieużywany `ModalDrawer.RenderConfirmationModal`. Replacement: istniejące `BeginCenteredModal` / `RenderMessageBox`.

## Cel
Usuń martwą metodę. Nie przerabiaj istniejących dialogów potwierdzenia.

## Zakres
1. Grep `RenderConfirmationModal` w całym repo.
2. Potwierdź brak callerów w `*.cs`.
3. Usuń metodę z `ModalDrawer.cs`.
4. Zostaw `RenderInputModal`, `RenderMessageBox`, `RenderListSelectionModal`, `BeginCenteredModal`.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep `RenderConfirmationModal` w `*.cs` = 0

## Gotowe gdy
Metoda zniknęła, a używane modale kompilują się bez zmian.
```

