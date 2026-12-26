# 20. Usuń IContentScaleProvider

- **Tag:** `yagni`
- **Ścieżki:** `Engine/Core/Window/IContentScaleProvider.cs`, `IGameWindow.cs`, `EditorViewport.cs`, DI, docs
- **Szacowany cut:** ~15–20 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`IContentScaleProvider` ma jedną właściwość `ContentScale`. `IGameWindow` już po nim dziedziczy. Jedyny konsument interfejsu (poza samym oknem) to `EditorViewport`. DI rejestruje delegate `IContentScaleProvider → IGameWindow`. Runtime i Benchmark czytają `gameWindow.ContentScale` bezpośrednio.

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
`yagni:` `IContentScaleProvider`. Replacement: `IGameWindow.ContentScale`.

## Cel
Editor viewport nadal czyta skalę HiDPI z okna. Znika osobny interfejs i rejestracja delegate.

## Zakres
1. Przenieś `ContentScale` na `IGameWindow` jako zwykłą właściwość (albo zostaw na `SilkNetGameWindow` i interfejsie okna).
2. `EditorViewport` wstrzykuje `IGameWindow` zamiast `IContentScaleProvider`.
3. Usuń `IContentScaleProvider.cs` i `RegisterDelegate<IContentScaleProvider>`.
4. Zaktualizuj `docs/architecture/dependency-injection.md`.
5. Nie zmieniaj matematyki viewport / pickingu poza typem zależności.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep `IContentScaleProvider` = 0

## Gotowe gdy
HiDPI scale nadal pochodzi z okna, a osobny interfejs nie istnieje.
```

