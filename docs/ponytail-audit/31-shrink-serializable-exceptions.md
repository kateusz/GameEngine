# 31 — Plain Exception without serialization

**Tag:** `shrink`  
**Finding:** renderer exceptions have `[Serializable]` boilerplate and SerializationInfo constructors.  
**Path:** `Engine/Renderer/Exceptions/RendererInitializationException.cs`

## Prompt

```
Do a ponytail fix: RendererInitializationException should be a plain Exception. If finding 16 has not landed and RenderingException still exists, simplify it too or delete it per that finding — do not do both PRs at once if the other already deleted RenderingException.

Context:
- RendererInitializationException : Exception with [Serializable], empty ctor, ctor(message), ctor(message, inner), protected ctor(SerializationInfo, StreamingContext)
- .NET 10 does not need binary exception serialization
- Call sites: SilkNetGraphicsContext, Graphics2D, OpenGLRendererApi
- Test: GraphicsContextFailureTests expects RendererInitializationException

Task:
1. Read RendererInitializationException and the call sites.
2. Keep the class and the three normal constructors (default, message, message+inner). Remove [Serializable], the SerializationInfo ctor, and using System.Runtime.Serialization.
3. Do not change messages or thrown types.
4. Run GraphicsContextFailureTests. Build Engine.

Done when: GL init still throws RendererInitializationException, without serialization ceremony.
```
