# 12. Usuń nieużywany pakiet CSharpFunctionalExtensions

- **Tag:** `delete`
- **Ścieżki:** `Engine/Engine.csproj`
- **Szacowany cut:** 1 dependency
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`CSharpFunctionalExtensions` jest tylko w `Engine/Engine.csproj`. W kodzie C# nie ma `using CSharpFunctionalExtensions`, `Result<T>` ani `Maybe`. Publisher używa własnego `Editor/Publisher/PublishResult.cs`.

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
`delete:` nieużywany pakiet `CSharpFunctionalExtensions`. Replacement: nic.

## Cel
Usuń martwą zależność NuGet z Engine.

## Zakres
1. Grep `CSharpFunctionalExtensions`, `LanguageExt`, oraz czy Engine faktycznie używa `Result`/`Maybe` z tej biblioteki.
2. Usuń `PackageReference` z `Engine/Engine.csproj`.
3. Nie zamieniaj `PublishResult` na nową bibliotekę.
4. Nie dodawaj własnego Result type.

## Weryfikacja
- `dotnet restore Engine/Engine.csproj`
- `dotnet build Engine/Engine.csproj`
- grep pakietu w `*.csproj` = 0

## Gotowe gdy
Engine buduje się bez tego pakietu.
```

