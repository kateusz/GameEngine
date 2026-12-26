# 13. Usuń nieużywane pakiety Silk.NET OpenAL Extensions

- **Tag:** `delete`
- **Ścieżki:** `Engine/Engine.csproj`
- **Szacowany cut:** 2 dependencies
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`Silk.NET.OpenAL.Extensions.EXT` i `Silk.NET.OpenAL.Extensions.Soft` są tylko w csproj. Kod EFX w `Engine/Platform/OpenAL/` bierze wskaźniki przez `al.GetProcAddress("alGenEffects")` i pokrewne. Zostaje `Silk.NET.OpenAL`.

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
`delete:` nieużywane `Silk.NET.OpenAL.Extensions.EXT` i `.Soft`. Replacement: istniejący `Silk.NET.OpenAL` + `GetProcAddress`.

## Cel
Usuń dwa martwe pakiety. Efekty audio (reverb/echo/low-pass) mają działać jak dziś.

## Zakres
1. Grep `Silk.NET.OpenAL.Extensions`, `OpenAL.Extensions`.
2. Usuń oba `PackageReference` z `Engine/Engine.csproj`.
3. Nie przepisuj EFX na bindingi z tych pakietów.
4. Zostaw `Silk.NET.OpenAL` i `OpenAL.Soft`.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`
- grep pakietów w `*.csproj` = 0
- jeśli są testy audio: `dotnet test tests/Engine.Tests/Engine.Tests.csproj --filter Audio`

## Gotowe gdy
Engine buduje się bez pakietów Extensions, a kod OpenAL nie był przepisywany.
```

