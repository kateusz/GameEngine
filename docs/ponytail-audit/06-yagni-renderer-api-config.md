# 06 — Remove the ApiType / IRendererApiConfig layer

**Tag:** `yagni`  
**Finding:** `ApiType` + `IRendererApiConfig` + window/ImGui factories have one backend.  
**Path:** `Engine/Renderer/IRendererApiConfig.cs`

## Prompt

```
Do a ponytail fix: remove the speculative renderer API selection layer. There is only Silk.NET + OpenGL.

Context:
- Engine/Renderer/ApiType.cs — None and SilkNet; None is unused
- Engine/Renderer/IRendererApiConfig.cs, RendererApiConfig.cs
- DI always does: new RendererApiConfig(ApiType.SilkNet) in Engine/Core/DI/EngineIoCContainer.cs
- Engine/Platform/SilkNet/GameWindowFactory.cs + Engine/Core/Window/IGameWindowFactory.cs — switch with one case, then NotSupportedException
- Ui.ImGui/ImGuiLayerFactory.cs + IImGuiLayerFactory — same pattern
- IGameWindow registration goes through factory.Create(); ImGuiIoCContainer does the same for IImGuiLayer
- KEEP IRendererAPI / OpenGLRendererApi — that is the platform boundary, not this finding

Task:
1. Grep ApiType, IRendererApiConfig, RendererApiConfig, IGameWindowFactory, GameWindowFactory, IImGuiLayerFactory, ImGuiLayerFactory.
2. Register SilkNetGameWindow and SilkNetImGuiLayer directly as singletons.
3. Delete the enum, config, factory interfaces, and factory classes if nothing uses them after the change.
4. Update docs/architecture/dependency-injection.md and any other docs that describe IRendererApiConfig / ApiType.
5. Do not add a second backend. Do not touch IRendererAPI.
6. Build Engine, Editor, Runtime, Sandbox, Benchmark, Ui.ImGui.

Done when: the window and ImGui start without ApiType, and DI has no IRendererApiConfig.
```
