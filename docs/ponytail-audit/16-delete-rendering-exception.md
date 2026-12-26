# 16 — Usuń RenderingException

**Tag:** `delete`  
**Finding:** `RenderingException` nigdy nie jest rzucany.  
**Ścieżka:** `Engine/Renderer/Exceptions/RenderingException.cs`

## Prompt

```
Zrób ponytail fix: usuń martwy RenderingException. Nie ruszaj RendererInitializationException — ten jest używany.

Kontekst:
- Engine/Renderer/Exceptions/RenderingException.cs (~30 linii, [Serializable])
- Grep RenderingException trafia tylko w definicję
- RendererInitializationException jest rzucany z SilkNetGraphicsContext, Graphics2D, OpenGLRendererApi i testowany w GraphicsContextFailureTests

Zadanie:
1. Grep RenderingException w repo.
2. Jeśli zero użyć poza definicją, usuń plik.
3. Jeśli katalog Exceptions zostanie z samym RendererInitializationException, zostaw katalog.
4. Zbuduj Engine.

Gotowe gdy: RenderingException nie istnieje, inicjalizacja renderera nadal rzuca RendererInitializationException.
```
