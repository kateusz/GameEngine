# 16 — Delete RenderingException

**Tag:** `delete`  
**Finding:** `RenderingException` is never thrown.  
**Path:** `Engine/Renderer/Exceptions/RenderingException.cs`

## Prompt

```
Do a ponytail fix: delete the dead RenderingException. Do not touch RendererInitializationException — that one is used.

Context:
- Engine/Renderer/Exceptions/RenderingException.cs (~30 lines, [Serializable])
- Grep RenderingException hits only the definition
- RendererInitializationException is thrown from SilkNetGraphicsContext, Graphics2D, OpenGLRendererApi and tested in GraphicsContextFailureTests

Task:
1. Grep RenderingException in the repo.
2. If there are zero uses besides the definition, delete the file.
3. If the Exceptions directory is left with only RendererInitializationException, keep the directory.
4. Build Engine.

Done when: RenderingException does not exist, and renderer init still throws RendererInitializationException.
```
