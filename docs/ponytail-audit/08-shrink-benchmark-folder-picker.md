# 08. Usuń zduplikowany folder picker Benchmark

- **Tag:** `shrink`
- **Ścieżki:** `Benchmark/Platform/`, `Editor/Platform/`
- **Szacowany cut:** ~63 linie
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`Benchmark/Platform/WindowsFolderPicker.cs` jest kopią `Editor/Platform/WindowsFolderPicker.cs` (różni się namespace). `FolderPicker` i stub non-Windows też są zdublowane. Editor ma dodatkowo file picker — Benchmark go nie potrzebuje.

Oba hosty referencjonują `FolderBrowserEx` tylko po to, żeby wybrać folder na Windows.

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
`shrink:` zduplikowany folder picker Benchmark vs Editor. Replacement: jeden wspólny helper używany przez oba hosty.

## Cel
Jedna implementacja wyboru folderu. Editor i Benchmark mają dalej otwierać ten sam dialog na Windows i zwracać null poza Windows.

## Zakres
1. Przeczytaj:
   - `Editor/Platform/FolderPicker.cs`, `WindowsFolderPicker.cs`, `WindowsFolderPicker.Unsupported.cs`
   - odpowiedniki w `Benchmark/Platform/`
   - callery: `PublishSettingsUI`, `NewProjectPopup`, `Benchmark3DRunner`
2. Nie twórz nowego projektu, jeśli da się współdzielić mniejszym kosztem. Najprościej: Benchmark może linkować pliki Editora (`Compile Include` z `Link`), albo wspólny mały folder — wybierz mniejszy diff, który nie wciąga całego Editora do Benchmark.
3. Zostaw file picker Editora (`WindowsFilePicker*`) bez zmian.
4. Nie zmieniaj UX poza tym, co konieczne do współdzielenia.
5. Finding 15 (FolderBrowserEx → WinForms) to osobny fix. Tu tylko usuń duplikację.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- Na Linux stub nadal kompiluje się (Unsupported.cs)

## Gotowe gdy
Jest jedna implementacja Windows folder pickera, a oba hosty się budują.
```

