# 04. Zwiń 8 mikroklas IFieldEditor

- **Tag:** `shrink`
- **Ścieżki:** `Editor/UI/FieldEditors/`, `Editor/UI/Elements/UIPropertyRenderer.cs`, `Editor/DI/EditorIoCContainer.cs`
- **Szacowany cut:** ~120 linii netto
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Jest 8 klas po ~16–29 linii: Int/Float/Double/Bool/String/Vector2/Vector3/Vector4. Każda implementuje `IFieldEditor` i woła jeden widget ImGui / `VectorPanel`. Rejestracja to 8× `RegisterMany`. Jedyny konsument słownika edytorów to `UIPropertyRenderer`.

`IFieldEditor` jest kontraktem script inspectora (typy z refleksji). Nie usuwaj interfejsu, jeśli `UIPropertyRenderer` nadal mapuje `Type → editor`. Można zostawić interfejs i zastąpić 8 plików jednym wbudowanym zestawem albo switchem w rendererze.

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
`shrink:` osiem mikroklas `IFieldEditor`. Replacement: jeden wbudowany zestaw albo switch w `UIPropertyRenderer`.

## Cel
Zmniejsz boilerplate field editorów bez zmiany wyglądu inspectora i bez psucia edycji pól skryptów (`GameComponentEditor` używa `UIPropertyRenderer`).

## Zakres
1. Przeczytaj wszystkie pliki w `Editor/UI/FieldEditors/`, `UIPropertyRenderer`, rejestrację w `EditorIoCContainer`, oraz `GameComponentEditor`.
2. Zachowaj obecne widgety:
   - int/float/double/bool/string jak dziś
   - Vector2/Vector3 przez `VectorPanel`
   - Vector4 przez `LayoutDrawer.DrawColorEdit4`
3. Najprostsza forma: jedna klasa `BuiltinFieldEditors` albo switch w `UIPropertyRenderer`. Nie wprowadzaj nowego rejestru pluginów.
4. `IFieldEditor` może zostać, jeśli renderer nadal dostaje `IEnumerable<IFieldEditor>`. Jeśli po zwinięciu interfejs ma jedną implementację i zero zewnętrznych callerów, możesz go też usunąć — ale tylko gdy diff jest mniejszy i nic poza Editorem go nie używa.
5. Usuń martwe `RegisterMany` i zbędne pliki.
6. Nie ruszaj `IComponentEditor` / edytorów komponentów.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: brak osieroconych nazw starych klas, jeśli zostały usunięte

## Gotowe gdy
Inspector nadal rysuje te same typy, a 8 prawie identycznych plików zniknęło albo zostało zwinięte do jednego miejsca.
```

