# 14. Zamień ZLinq na System.Linq

- **Tag:** `stdlib`
- **Ścieżki:** `Engine/Engine.csproj`, `Editor/ComponentEditors/Audio/AudioSourceComponentEditor.cs`
- **Szacowany cut:** 1 dependency, ~2 linie
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Pakiet `ZLinq` jest w `Engine.csproj`, ale Engine go nie używa. Jedyne użycie w całym repo:

```csharp
using ZLinq;
// ...
if (component.Effects.AsValueEnumerable().Any(e => e.Type == type))
```

w `AudioSourceComponentEditor`. To mała lista efektów w inspectorze.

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
`stdlib:` `ZLinq` dla jednego `.Any`. Replacement: `component.Effects.Any(e => e.Type == type)` z `System.Linq`.

## Cel
Usuń pakiet ZLinq. Popup dodawania efektu audio ma dalej pomijać już dodane typy.

## Zakres
1. Zamień wywołanie w `AudioSourceComponentEditor.cs` na zwykłe `Any`.
2. Usuń `using ZLinq`.
3. Usuń `PackageReference Include="ZLinq"` z `Engine/Engine.csproj`.
4. Grep `ZLinq` / `AsValueEnumerable` = 0.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`

## Gotowe gdy
Editor buduje się bez ZLinq, a jedyne użycie LINQ w tym miejscu korzysta z BCL.
```

