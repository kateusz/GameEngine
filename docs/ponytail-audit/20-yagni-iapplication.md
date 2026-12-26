# 20 — Delete IApplication

**Tag:** `yagni`  
**Finding:** `IApplication` has one abstract implementer and nobody resolves it from DI.  
**Path:** `Engine/Core/IApplication.cs`

## Prompt

```
Do a ponytail fix: delete IApplication. Hosts should use the Application class.

Context:
- Engine/Core/IApplication.cs — Run, PushLayer, PushOverlay
- Application : IApplication
- Hosts: Editor, RuntimeApplication, SandboxApplication, BenchmarkApplication — inherit Application and call PushLayer on the concrete class
- DI resolves concrete Application subclasses, not IApplication
- docs/architecture/game-loop.md describes IApplication

Task:
1. Grep IApplication in code and docs.
2. Remove the interface from Application and delete IApplication.cs.
3. Update docs/architecture/game-loop.md and the module map if they point at IApplication.
4. Do not change the frame loop, layer stack, or hosts beyond removing the interface.
5. Build Engine, Editor, Runtime, Sandbox, Benchmark.

Done when: hosts still PushLayer/Run on Application, and IApplication does not exist.
```
