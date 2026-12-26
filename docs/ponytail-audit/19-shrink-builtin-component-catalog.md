# 19. Scal zduplikowaną listę wbudowanych komponentów

- **Tag:** `shrink`
- **Ścieżki:** `Editor/UI/Elements/ComponentSelector.cs`, `Editor/Features/Scene/SceneHierarchyPanel.cs`
- **Szacowany cut:** ~20–40 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`SceneHierarchyPanel` ma komentarz: „Same built-ins as ComponentSelector — keep in sync”. `FilterableComponents` powtarza pary Type+Name z menu Add Component. Menu ma dodatkowe fabryki (Primary camera, auto Transform) — katalog ma trzymać wspólną listę typów i nazw, niekoniecznie całe tworzenie.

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
`shrink:` dwie listy wbudowanych komponentów. Replacement: jedna wspólna tabela Type+Name.

## Cel
Jedno źródło listy wbudowanych komponentów dla Add Component i filtra hierarchii. Dodawanie komponentów i filtr mają działać jak dziś.

## Zakres
1. Przeczytaj `ComponentSelector.cs` i `FilterableComponents` w `SceneHierarchyPanel.cs`.
2. Wydziel jedną tablicę/listę `(Type, Name)` w istniejącym miejscu Editora. Nie buduj rejestru pluginów.
3. `ComponentSelector` nadal może mieć specjalne fabryki (Camera Primary, autoAddTransform). Katalog dostarcza typ i etykietę.
4. Kolejność i nazwy wyświetlane zostaw jak dziś, o ile nie ma powodu ich zmieniać.
5. Game Component zostaje osobnym punktem menu.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: jedna definicja listy typów, nie dwie kopie

## Gotowe gdy
Dodanie nowego wbudowanego komponentu wymaga zmiany jednej listy, a obie UI nadal pokazują te same nazwy.
```

