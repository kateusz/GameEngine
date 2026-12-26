# 17. Usuń nieużywany Bogus z ECS.Tests

- **Tag:** `delete`
- **Ścieżki:** `tests/ECS.Tests/ECS.Tests.csproj`
- **Szacowany cut:** zbędny PackageReference (Bogus zostaje w Engine.Tests)
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`tests/ECS.Tests/ECS.Tests.csproj` referencjonuje Bogus, ale żaden test w `tests/ECS.Tests` nie używa `Bogus` ani `Faker`. Engine.Tests używa Bogus w kilku plikach — tam zostaje.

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
`delete:` nieużywany `Bogus` w ECS.Tests. Replacement: nic.

## Cel
Usuń martwy pakiet z ECS.Tests.

## Zakres
1. Grep `Bogus` / `Faker` w `tests/ECS.Tests`.
2. Usuń PackageReference z `tests/ECS.Tests/ECS.Tests.csproj`.
3. Nie ruszaj `tests/Engine.Tests`.

## Weryfikacja
- `dotnet test tests/ECS.Tests/ECS.Tests.csproj`

## Gotowe gdy
ECS.Tests przechodzą bez Bogus.
```

