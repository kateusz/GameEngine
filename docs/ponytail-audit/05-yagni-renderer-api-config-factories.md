# 05. Remove API config and factories for the single Silk.NET backend

- **Tag:** `yagni`
- **Paths:** `Engine/Renderer/IRendererApiConfig.cs`, `RendererApiConfig.cs`, `ApiType.cs`, `Engine/Platform/SilkNet/GameWindowFactory.cs`, `Engine/Core/Window/IGameWindowFactory.cs`, `Ui.ImGui/ImGuiLayerFactory.cs`, DI, docs
- **Estimated cut:** ~90–110 lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

The engine has only Silk.NET + OpenGL. Even so:
- `ApiType` has `None` and `SilkNet`; `None` is unused
- `IRendererApiConfig` / `RendererApiConfig` are always registered as `ApiType.SilkNet`
- `GameWindowFactory` and `ImGuiLayerFactory` are switches with one branch
- Benchmark CLI registers `HeadlessImGuiLayer` directly as `IImGuiLayer`, so the ImGui factory is not the only path

Keep the real platform boundary: `IRendererAPI` / `OpenGLRendererApi`, `IGameWindow` / `SilkNetGameWindow`, `IImGuiLayer`.

## Fix prompt

Copy the entire block below and paste it as the task for the agent that will apply the fix.

```text
## Shared rules for the agent applying the fix

- Repo: GameEngine (C# / .NET 10). Base branch: `perf-impr`.
- Fix **only this one finding**. Do not touch the other audit items.
- Read the listed files and grep callers first. Then make the smallest working diff.
- Do not add new abstractions, packages, or layers for future use.
- Keep runtime behavior the same, unless the finding explicitly deletes dead code.
- Update tests and docs that would otherwise be wrong after the change.
- Build and run the tests this change can break.
- Do not commit secrets. Do not touch `bin/`, `obj/`, or `artifacts/`.

## Finding
`yagni:` config and factories for one backend. Replacement: register `SilkNetGameWindow` and `SilkNetImGuiLayer` directly.

## Goal
Remove the API-selection layer that nobody switches. Window, OpenGL, and ImGui must keep working in Editor, Runtime, Benchmark, and tests.

## Scope
1. Read:
   - `Engine/Renderer/IRendererApiConfig.cs`, `RendererApiConfig.cs`, `ApiType.cs`
   - `Engine/Platform/SilkNet/GameWindowFactory.cs`, `Engine/Core/Window/IGameWindowFactory.cs`
   - `Ui.ImGui/ImGuiLayerFactory.cs`, `Ui.ImGui/DI/ImGuiIoCContainer.cs`
   - `Engine/Core/DI/EngineIoCContainer.cs` (`RegisterCore`, `RegisterWindowing`)
   - `Benchmark/BenchmarkHost.cs` (headless ImGui)
2. Delete the config/enum/factories. Register concrete types:
   - `IGameWindow` → `SilkNetGameWindow`
   - `IImGuiLayer` → `SilkNetImGuiLayer` in the normal ImGui host
3. Do not delete `IRendererAPI`, `OpenGLRendererApi`, or buffer/texture factories. Those are the platform boundary and test seam.
4. Update `docs/architecture/dependency-injection.md` (tables for `IGameWindowFactory`, `IRendererApiConfig`).
5. Benchmark headless must still be able to substitute `HeadlessImGuiLayer`.

## Verification
- `dotnet build GameEngine.sln`
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: no `IRendererApiConfig`, `ApiType`, `IGameWindowFactory`, `IImGuiLayerFactory`

## Done when
DI creates the window and ImGui layer without an `ApiType` switch, and hosts start as before.
```

