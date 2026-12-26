# 06 — Usuń warstwę ApiType / IRendererApiConfig

**Tag:** `yagni`  
**Finding:** `ApiType` + `IRendererApiConfig` + fabryki okna/ImGui mają jeden backend.  
**Ścieżka:** `Engine/Renderer/IRendererApiConfig.cs`

## Prompt

```
Zrób ponytail fix: usuń spekulacyjną warstwę wyboru API renderera. Jest tylko Silk.NET + OpenGL.

Kontekst:
- Engine/Renderer/ApiType.cs — None i SilkNet; None nieużywane
- Engine/Renderer/IRendererApiConfig.cs, RendererApiConfig.cs
- DI zawsze: new RendererApiConfig(ApiType.SilkNet) w Engine/Core/DI/EngineIoCContainer.cs
- Engine/Platform/SilkNet/GameWindowFactory.cs + Engine/Core/Window/IGameWindowFactory.cs — switch z jednym case, potem NotSupportedException
- Ui.ImGui/ImGuiLayerFactory.cs + IImGuiLayerFactory — to samo
- Rejestracja IGameWindow idzie factory.Create(); ImGuiIoCContainer tak samo dla IImGuiLayer
- IRendererAPI / OpenGLRendererApi ZOSTAJĄ — to granica platformy, nie ten finding

Zadanie:
1. Grep ApiType, IRendererApiConfig, RendererApiConfig, IGameWindowFactory, GameWindowFactory, IImGuiLayerFactory, ImGuiLayerFactory.
2. Rejestruj SilkNetGameWindow i SilkNetImGuiLayer bezpośrednio jako singletony.
3. Usuń enum, config, interfejsy factory i klasy factory, jeśli po zmianie nic ich nie używa.
4. Zaktualizuj docs/architecture/dependency-injection.md i inne docs, które opisują IRendererApiConfig / ApiType.
5. Nie dodawaj drugiego backendu. Nie ruszaj IRendererAPI.
6. Zbuduj Engine, Editor, Runtime, Sandbox, Benchmark, Ui.ImGui.

Gotowe gdy: okno i ImGui wstają bez ApiType, a w DI nie ma IRendererApiConfig.
```
