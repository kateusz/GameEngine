# 23. Usuń nieużywany NoOpAudioEffectFactory

- **Tag:** `delete`
- **Ścieżki:** `Engine/Audio/NoOpAudioEffectFactory.cs`
- **Szacowany cut:** ~8 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`NoOpAudioEffectFactory` nie ma żadnych referencji poza własnym plikiem. DI rejestruje `OpenALAudioEffectFactory`, który sam zwraca `NoOpAudioEffect`, gdy EFX nie działa. `NoOpAudioEffect` zostaje.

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
`delete:` nieużywany `NoOpAudioEffectFactory`. Replacement: nic; fallback już jest w `OpenALAudioEffectFactory`.

## Cel
Usuń martwą fabrykę. Nie ruszaj `NoOpAudioEffect` ani ścieżki EFX.

## Zakres
1. Grep `NoOpAudioEffectFactory`.
2. Usuń plik.
3. Zostaw `Engine/Audio/NoOpAudioEffect.cs` i `OpenALAudioEffectFactory`.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`
- grep `NoOpAudioEffectFactory` = 0

## Gotowe gdy
Plik nie istnieje, Engine się buduje, fallback efektów nadal kompiluje się przez `NoOpAudioEffect`.
```

