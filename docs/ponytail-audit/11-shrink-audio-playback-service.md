# 11. Usuń proxy AudioPlaybackService

- **Tag:** `shrink`
- **Ścieżki:** `Engine/Audio/AudioPlaybackService.cs`, `SceneSystemsFactory`, `AudioSystem`, DI, docs
- **Szacowany cut:** ~40–52 linie
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Skrypty i inspector dostają `IAudioPlayback`. Produkcyjna implementacja odtwarzania to `AudioSystem`. `AudioPlaybackService` jest singletonem-proxy: `Bind` przy starcie systemów sceny, `Unbind` przy shutdown, a gdy nic nie jest zbindowane loguje warning i nic nie robi.

To działa, ale dubluje `IAudioPlayback`. Da się wystawić aktualny `AudioSystem` ze sceny albo cienki resolver bez drugiej pełnej implementacji Play/Pause/Stop.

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
`shrink:` `AudioPlaybackService` tylko forwarduje do `AudioSystem`. Replacement: `IAudioPlayback` ze sceny / wąski resolver bez drugiej kopii Play/Pause/Stop.

## Cel
Jedna implementacja Play/Pause/Stop. Skrypt `ArenaSystem` i `AudioSourceComponentEditor` nadal mogą wołać Play/Pause/Stop. Gdy nie ma aktywnej sceny, zachowaj bezpieczny no-op (dziś: warning).

## Zakres
1. Przeczytaj `AudioPlaybackService`, `AudioSystem`, `SceneSystemsFactory`, `EngineIoCContainer`, `AudioSourceComponentEditor`, `games/ArenaShooter/assets/scripts/ArenaSystem.cs`.
2. Zostaw publiczny kontrakt `Audio.IAudioPlayback`.
3. Usuń drugą implementację Play/Pause/Stop, jeśli da się zarejestrować aktualny system sceny.
4. Uważaj na lifetime: `AudioSystem` żyje ze sceną, a `IAudioPlayback` jest wstrzykiwany do singletonów edytora i skryptów. Resolver musi widzieć bieżącą scenę (`ISceneContext` albo równoważne). Nie trzymaj disposed systemu.
5. Zaktualizuj `SceneSystemsFactoryTests`, `docs/architecture/audio-system.md`, `docs/architecture/dependency-injection.md`.
6. Nie zmieniaj OpenAL, efektów ani `IAudio`.

## Weryfikacja
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- `dotnet build Editor/Editor.csproj`
- Play/Pause/Stop w inspectorze nadal się kompiluje

## Gotowe gdy
`IAudioPlayback` nie wymaga osobnej klasy forwardującej trzy metody, a bind/unbind nie jest potrzebny albo został zastąpiony odczytem aktywnej sceny.
```

