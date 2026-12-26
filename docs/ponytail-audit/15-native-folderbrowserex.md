# 15. Zamień FolderBrowserEx na WinForms FolderBrowserDialog

- **Tag:** `native`
- **Ścieżki:** `Editor/Platform/WindowsFolderPicker.cs`, `Benchmark/Platform/WindowsFolderPicker.cs`, oba csproj
- **Szacowany cut:** 1 dependency
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Editor i Benchmark mają `UseWindowsForms` na Windows. Folder picker i tak odpala STA thread WinForms, ale tworzy `FolderBrowserEx.FolderBrowserDialog` zamiast `System.Windows.Forms.FolderBrowserDialog`.

Jeśli finding 08 już scalił pickery, zmień jedną wspólną implementację.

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
`native:` `FolderBrowserEx` przy już włączonym WinForms. Replacement: `System.Windows.Forms.FolderBrowserDialog`.

## Cel
Wybór folderu na Windows bez dodatkowego pakietu. Anulowanie nadal zwraca null. Poza Windows nadal null / stub.

## Zakres
1. Przeczytaj aktualne `WindowsFolderPicker` w Editor i Benchmark (albo wspólną wersję, jeśli już istnieje).
2. Zamień dialog na `FolderBrowserDialog` z `System.Windows.Forms`.
3. Zostaw STA thread — proces ImGui/Silk nie musi być STA.
4. Usuń `PackageReference Include="FolderBrowserEx"` z `Editor/Editor.csproj` i `Benchmark/Benchmark.csproj`.
5. `Editor.csproj` ma `<Using Remove="System.Windows.Forms" />`, żeby nie kolidować z `Engine.Core.Application`. W pliku pickera dodaj jawny using albo pełną nazwę typu. Nie usuwaj tego Remove.
6. Nie ruszaj file pickera, chyba że też siedzi na FolderBrowserEx (nie siedzi).

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- grep `FolderBrowserEx` = 0

## Gotowe gdy
Oba hosty budują się bez FolderBrowserEx, a Windows picker nadal kompiluje się tylko na Windows.
```

