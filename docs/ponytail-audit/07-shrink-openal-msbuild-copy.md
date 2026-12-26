# 07. Scal zduplikowane targety kopiowania OpenAL

- **Tag:** `shrink`
- **Ścieżki:** `Engine/Engine.csproj`, `Editor/Editor.csproj`, `Runtime/Runtime.csproj`, `Sandbox/Sandbox.csproj`, `Benchmark/Benchmark.csproj`
- **Szacowany cut:** ~75–130 linii MSBuild
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Targety `CopyOpenALNative` (Windows) i `CopyOpenALSoftMacOS` są wklejone w kilka csproj. Engine już ma je w `Engine/Engine.csproj`. Hosty powtarzają ten sam kod. Benchmark pomija target macOS. Runtime ma dodatkowo unikalny `AddOpenALToPublish` — tego nie ruszaj poza ewentualnym importem wspólnego pliku.

W repo jest już wzorzec współdzielonego propsa: `Engine/Engine.Shaders.props`.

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
`shrink:` powielone targety kopiowania natywnego OpenAL. Replacement: jeden importowany `.props`, analogicznie do `Engine.Shaders.props`.

## Cel
Jedno źródło prawdy dla kopiowania `OpenAL32.dll` / `libopenal*.dylib` do output hostów. Zachowanie audio na Windows/macOS bez zmian.

## Zakres
1. Porównaj targety w `Engine/Engine.csproj`, `Editor/Editor.csproj`, `Runtime/Runtime.csproj`, `Sandbox/Sandbox.csproj`, `Benchmark/Benchmark.csproj`.
2. Jeśli finding 01 (Sandbox) nie jest jeszcze zrobiony, uwzględnij Sandbox; jeśli katalogu już nie ma, pomiń go.
3. Wydziel wspólny plik, np. `Engine/Engine.OpenAL.props`, i zaimportuj go w Engine + hostach, które dziś kopiują natywne libki.
4. Zostaw w `Runtime.csproj` target `AddOpenALToPublish` (RID publish, Linux vendored lib). Możesz go zostawić lokalnie.
5. Nie zmieniaj wersji pakietu `OpenAL.Soft`. Nie ruszaj loadera OpenAL w C#.
6. Uzupełnij brakujący macOS copy w Benchmark tylko jeśli wspólny props i tak go daje za darmo; nie dodawaj nowych platform.

## Weryfikacja
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet build Runtime/Runtime.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- grep `CopyOpenALNative` — definicja tylko we wspólnym propsie (plus ewentualny publish Runtime)

## Gotowe gdy
Hosty nadal dostają natywny OpenAL w output, a zduplikowane targety zniknęły z csproj.
```

