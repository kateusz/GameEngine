# 30 — IGameWindow zamiast IContentScaleProvider

**Tag:** `shrink`  
**Finding:** `IContentScaleProvider` jest odcięty od `IGameWindow`.  
**Ścieżka:** `Engine/Core/Window/IContentScaleProvider.cs`

## Prompt

```
Zrób ponytail fix: usuń osobny IContentScaleProvider. ContentScale zostaje na IGameWindow.

Kontekst:
- IContentScaleProvider ma tylko float ContentScale
- IGameWindow : IContentScaleProvider
- DI: RegisterDelegate<IContentScaleProvider>(r => r.Resolve<IGameWindow>())
- EditorViewport wstrzykuje IContentScaleProvider
- Benchmark EditorScenePresenter czyta window.ContentScale z IGameWindow
- SilkNetGameWindow implementuje ContentScale

Zadanie:
1. Grep IContentScaleProvider i ContentScale.
2. EditorViewport (i każdy inny caller) wstrzykuje IGameWindow albo dostaje ContentScale z już posiadanego okna.
3. Zdejmij dziedziczenie z IGameWindow, usuń interfejs i rejestrację DI.
4. Zaktualizuj docs/architecture/dependency-injection.md.
5. Zbuduj Engine, Editor, Benchmark.

Gotowe gdy: skala Retina działa, a IContentScaleProvider nie istnieje.
```
