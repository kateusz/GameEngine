# 21. Usuń property bag ViewportComponents

- **Tag:** `yagni`
- **Ścieżki:** `Editor/ViewportComponents.cs`, callery, `EditorIoCContainer.cs`
- **Szacowany cut:** ~16 linii + rejestracja
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`ViewportComponents` to worek na cztery singletony: `SceneToolbar`, `ViewportToolManager`, `ViewportRuler`, `ViewportGrid`. Wstrzykują go `EditorShortcutRegistrar`, `EditorDockspace`, `EditorLifecycle`, `EditorMenuBar`, `EditorViewport`. Każdy caller używa części pól. To nie dodaje zachowania.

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
`yagni:` `ViewportComponents`. Replacement: wstrzyknij konkretne typy, których caller używa.

## Cel
Usuń zbędny bag. Toolbar, grid, ruler i tool manager działają jak dziś.

## Zakres
1. Dla każdego callera sprawdź, których pól używa.
2. Wstrzyknij tylko te typy.
3. Usuń `Editor/ViewportComponents.cs` i `Register<ViewportComponents>`.
4. Nie zmieniaj logiki skrótów, menu ani viewportu poza listą zależności konstruktora.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep `ViewportComponents` = 0

## Gotowe gdy
Editor DI rozwiązuje panele bez `ViewportComponents`.
```

