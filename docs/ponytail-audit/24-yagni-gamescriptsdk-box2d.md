# 24. Przestań wciskać Box2D do GameScriptSdk i szablonów gier

- **Tag:** `yagni`
- **Ścieżki:** `GameScriptSdk/GameScriptSdk.csproj`, `Editor/Features/Project/GameProjectScriptBootstrapper.cs`, `Editor/Scripting/ScriptCompilationReferences.cs`
- **Szacowany cut:** 1 pakiet na SDK + referencje w szablonie
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Żaden skrypt w `games/**` nie robi `using Box2D`. Skrypty używają komponentów i `IPhysicsQueries`. Mimo to:
- `GameScriptSdk` bierze `Box2D.NetStandard` i kopiuje DLL do staging
- `GameProjectScriptBootstrapper` dopisuje HintPath do Box2D w generowanym csproj gry
- `ScriptCompilationReferences.AddBox2D` dokłada referencję przy kompilacji skryptów

Engine nadal potrzebuje Box2D. Finding dotyczy powierzchni skryptów, nie runtime fizyki.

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
`yagni:` Box2D na powierzchni skryptów. Replacement: skrypty zostają przy komponentach + `IPhysicsQueries`; Engine zachowuje Box2D.

## Cel
Przestań pakować Box2D do SDK i nowo generowanych projektów gier, o ile żaden istniejący skrypt go nie potrzebuje. Runtime fizyki 2D bez zmian.

## Zakres
1. Grep `Box2D` w `games/`, `Editor/Scripting`, bootstrapperze, `GameScriptSdk`.
2. Jeśli żaden skrypt nie używa typów Box2D:
   - usuń PackageReference i copy z `GameScriptSdk.csproj`
   - usuń HintPath z generatora csproj w `GameProjectScriptBootstrapper`
   - usuń `AddBox2D` ze `ScriptCompilationReferences`
3. Zostaw `Box2D.NetStandard` w `Engine/Engine.csproj`.
4. Jeśli znajdziesz skrypt używający Box2D, nie usuwaj referencji; opisz wyjątek i zatrzymaj się.
5. Zaktualizuj docs/guide tylko jeśli mówią, że skrypty referencjonują Box2D.

## Weryfikacja
- `dotnet build GameScriptSdk/GameScriptSdk.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj` (kompilacja skryptów, jeśli pokryta)
- Engine physics tests nadal przechodzą

## Gotowe gdy
Nowe projekty gier i staging SDK nie niosą Box2D, a silnik nadal symuluje 2D przez Box2D.
```

