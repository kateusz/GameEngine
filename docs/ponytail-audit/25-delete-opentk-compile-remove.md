# 25. Usuń martwy Compile Remove OpenTK

- **Tag:** `delete`
- **Ścieżki:** `Engine/Engine.csproj`
- **Szacowany cut:** 1–3 linie MSBuild
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`Engine/Engine.csproj` ma:

```xml
<Compile Remove="Platform\OpenTK\Audio\OpenTKAudioClip.cs" />
```

Katalog `Engine/Platform/OpenTK/` nie istnieje. To leftover po starym backendzie.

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
`delete:` martwy `Compile Remove` OpenTK. Replacement: nic.

## Cel
Usuń martwy wpis MSBuild.

## Zakres
1. Potwierdź, że `Engine/Platform/OpenTK` nie istnieje.
2. Usuń cały `ItemGroup` z tym `Compile Remove`, jeśli nic innego w nim nie ma.
3. Grep `OpenTK` i posprzątaj inne martwe wzmianki w csproj, jeśli są.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`

## Gotowe gdy
Csproj nie wyklucza nieistniejącego pliku OpenTK.
```

