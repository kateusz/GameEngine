# 30 — IGameWindow instead of IContentScaleProvider

**Tag:** `shrink`  
**Finding:** `IContentScaleProvider` is split off from `IGameWindow`.  
**Path:** `Engine/Core/Window/IContentScaleProvider.cs`

## Prompt

```
Do a ponytail fix: delete the separate IContentScaleProvider. ContentScale stays on IGameWindow.

Context:
- IContentScaleProvider has only float ContentScale
- IGameWindow : IContentScaleProvider
- DI: RegisterDelegate<IContentScaleProvider>(r => r.Resolve<IGameWindow>())
- EditorViewport injects IContentScaleProvider
- Benchmark EditorScenePresenter reads window.ContentScale from IGameWindow
- SilkNetGameWindow implements ContentScale

Task:
1. Grep IContentScaleProvider and ContentScale.
2. EditorViewport (and any other caller) injects IGameWindow or reads ContentScale from a window it already has.
3. Remove the inheritance from IGameWindow, delete the interface and the DI registration.
4. Update docs/architecture/dependency-injection.md.
5. Build Engine, Editor, Benchmark.

Done when: Retina scale still works, and IContentScaleProvider does not exist.
```
