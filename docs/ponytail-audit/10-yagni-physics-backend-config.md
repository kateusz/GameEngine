# 10. Usuń konfigurację backendu fizyki przy jednym Box2D

- **Tag:** `yagni`
- **Ścieżki:** `Engine/Physics/IPhysicsBackendConfig.cs`, `PhysicsBackendConfig.cs`, `PhysicsBackendType.cs`, `PhysicsWorldFactory.cs`, DI, testy, docs
- **Szacowany cut:** ~40–55 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Jest tylko Box2D. `PhysicsBackendType.None` nie jest używane. `PhysicsWorldFactory` to jeden `if`. DI zawsze rejestruje `PhysicsBackendType.Box2D`.

`IPhysicsWorldFactory` jest seamem testowym: `SceneSystemsFactoryTests` podstawia fabrykę. Najmniejszy uczciwy cut: usuń config/enum, zostaw fabrykę która zawsze tworzy `Box2DPhysicsWorld2D`. Jeszcze mniejszy produkcyjnie, ale wymaga poprawki testu: `SceneSystemsFactory` dostaje fabrykę bez configu.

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
`yagni:` config/enum/factory pod jeden backend fizyki. Replacement: zawsze `Box2DPhysicsWorld2D`.

## Cel
Usuń wybór backendu, którego nie ma. Fizyka 2D, kontakty i debug draw bez zmian.

## Zakres
1. Przeczytaj `Engine/Physics/*Backend*`, `PhysicsWorldFactory.cs`, `IPhysicsWorldFactory.cs`, `SceneSystemsFactory.cs`, `EngineIoCContainer.cs`.
2. Usuń `IPhysicsBackendConfig`, `PhysicsBackendConfig`, `PhysicsBackendType`.
3. `PhysicsWorldFactory` może zostać jako cienka fabryka `Create(gravity) => new Box2DPhysicsWorld2D(gravity)`, żeby test `SceneSystemsFactoryTests` dalej mógł podstawić `IPhysicsWorldFactory`.
4. Zaktualizuj `tests/Engine.Tests/Physics/Box2DPhysicsWorld2DTests.cs` (`PhysicsWorldFactory_Box2DBackend_CreatesWorld`).
5. Zaktualizuj `docs/architecture/physics-system.md` i `docs/architecture/dependency-injection.md`.
6. Nie ruszaj `IPhysicsWorld2D`, Box2D platform code, ani `IPhysicsQueries` dla skryptów.

## Weryfikacja
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- grep: brak `IPhysicsBackendConfig`, `PhysicsBackendType`, `PhysicsBackendConfig`

## Gotowe gdy
Świat 2D nadal powstaje na Box2D, a warstwa wyboru backendu zniknęła.
```

