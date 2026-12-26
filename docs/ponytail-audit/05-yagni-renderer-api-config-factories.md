# 05. Usuń konfigurację i fabryki pod jeden backend Silk.NET

- **Tag:** `yagni`
- **Ścieżki:** `Engine/Renderer/IRendererApiConfig.cs`, `RendererApiConfig.cs`, `ApiType.cs`, `Engine/Platform/SilkNet/GameWindowFactory.cs`, `Engine/Core/Window/IGameWindowFactory.cs`, `Ui.ImGui/ImGuiLayerFactory.cs`, DI, docs
- **Szacowany cut:** ~90–110 linii
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

Silnik ma tylko Silk.NET + OpenGL. Mimo to:
- `ApiType` ma `None` i `SilkNet`; `None` nie jest używane
- `IRendererApiConfig` / `RendererApiConfig` są zawsze rejestrowane jako `ApiType.SilkNet`
- `GameWindowFactory` i `ImGuiLayerFactory` to switche z jedną gałęzią
- Benchmark CLI rejestruje `HeadlessImGuiLayer` bezpośrednio jako `IImGuiLayer`, więc fabryka ImGui nie jest jedyną drogą

Zostaw prawdziwą granicę platformy: `IRendererAPI` / `OpenGLRendererApi`, `IGameWindow` / `SilkNetGameWindow`, `IImGuiLayer`.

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
`yagni:` konfiguracja i fabryki pod jeden backend. Replacement: rejestruj `SilkNetGameWindow` i `SilkNetImGuiLayer` bezpośrednio.

## Cel
Usuń warstwę wyboru API, której nikt nie przełącza. Okno, OpenGL i ImGui mają działać jak dziś w Editor, Runtime, Benchmark i testach.

## Zakres
1. Przeczytaj:
   - `Engine/Renderer/IRendererApiConfig.cs`, `RendererApiConfig.cs`, `ApiType.cs`
   - `Engine/Platform/SilkNet/GameWindowFactory.cs`, `Engine/Core/Window/IGameWindowFactory.cs`
   - `Ui.ImGui/ImGuiLayerFactory.cs`, `Ui.ImGui/DI/ImGuiIoCContainer.cs`
   - `Engine/Core/DI/EngineIoCContainer.cs` (`RegisterCore`, `RegisterWindowing`)
   - `Benchmark/BenchmarkHost.cs` (headless ImGui)
2. Usuń config/enum/fabryki. Zarejestruj konkretne typy:
   - `IGameWindow` → `SilkNetGameWindow`
   - `IImGuiLayer` → `SilkNetImGuiLayer` w zwykłym hoście ImGui
3. Nie usuwaj `IRendererAPI`, `OpenGLRendererApi`, fabryk buforów/tekstur — to granica platformy i szew testowy.
4. Zaktualizuj `docs/architecture/dependency-injection.md` (tabele `IGameWindowFactory`, `IRendererApiConfig`).
5. Benchmark headless ma dalej móc podstawić `HeadlessImGuiLayer`.

## Weryfikacja
- `dotnet build GameEngine.sln`
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: brak `IRendererApiConfig`, `ApiType`, `IGameWindowFactory`, `IImGuiLayerFactory`

## Gotowe gdy
DI tworzy okno i warstwę ImGui bez switcha po `ApiType`, a hosty wstają jak wcześniej.
```

