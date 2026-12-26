# 22. Usuń nieużywany IPropertiesPanel

- **Tag:** `delete`
- **Ścieżki:** `Editor/Panels/IPropertiesPanel.cs`, `Editor/Panels/PropertiesPanel.cs`
- **Szacowany cut:** ~6–8 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`IPropertiesPanel` ma jedną metodę `Draw()`. Implementuje go tylko `PropertiesPanel`, który i tak implementuje `IEditorPanel`. Nikt nie wstrzykuje `IPropertiesPanel`. DI rejestruje `PropertiesPanel` przez `RegisterMany`.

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
`delete:` nieużywany `IPropertiesPanel`. Replacement: samo `IEditorPanel`.

## Cel
Usuń martwy interfejs. Panel Properties bez zmian.

## Zakres
1. Grep `IPropertiesPanel`.
2. Usuń plik interfejsu i implementację z deklaracji `PropertiesPanel`.
3. Zostaw `IEditorPanel`.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep `IPropertiesPanel` = 0

## Gotowe gdy
`PropertiesPanel` implementuje tylko potrzebne interfejsy, Editor się buduje.
```

