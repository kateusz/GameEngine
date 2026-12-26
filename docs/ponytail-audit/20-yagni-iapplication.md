# 20 — Usuń IApplication

**Tag:** `yagni`  
**Finding:** `IApplication` ma jednego abstract implementera i nikt nie resolve'uje go z DI.  
**Ścieżka:** `Engine/Core/IApplication.cs`

## Prompt

```
Zrób ponytail fix: usuń IApplication. Hosty mają używać klasy Application.

Kontekst:
- Engine/Core/IApplication.cs — Run, PushLayer, PushOverlay
- Application : IApplication
- Hosty: Editor, RuntimeApplication, SandboxApplication, BenchmarkApplication — dziedziczą Application i wołają PushLayer na konkretnej klasie
- DI resolve'uje konkretne Application subclass, nie IApplication
- docs/architecture/game-loop.md opisuje IApplication

Zadanie:
1. Grep IApplication w kodzie i docs.
2. Zdejmij implementację interfejsu z Application i usuń IApplication.cs.
3. Zaktualizuj docs/architecture/game-loop.md i module-map jeśli wskazują IApplication.
4. Nie zmieniaj pętli klatek, layer stack ani hostów poza usunięciem interfejsu.
5. Zbuduj Engine, Editor, Runtime, Sandbox, Benchmark.

Gotowe gdy: hosty nadal PushLayer/Run na Application, a IApplication nie istnieje.
```
