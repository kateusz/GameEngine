# 22 — Texture2D → Texture

**Tag:** `shrink`  
**Finding:** `Texture2D` is an empty subclass of `Texture`.  
**Path:** `Engine/Renderer/Textures/Texture2D.cs`

## Prompt

```
Do a ponytail fix: delete the empty Texture2D class and use Texture. Do not change the loader, cache, or GPU formats.

Context:
- Engine/Renderer/Textures/Texture2D.cs is one line: public class Texture2D : Texture;
- Texture is abstract and has Width/Height/UvScale/Bind/Dispose
- OpenGLTexture2D : Texture2D
- TextureFactory, SubTexture2D, IGraphics2D/3D, the pipeline, the editor, and tests use Texture2D; tests do Substitute.For<Texture2D>()
- BindTexture2D on IRendererAPI is a GL method name, not the type — keep it

Task:
1. Grep Texture2D across the repo.
2. Replace the Texture2D type with Texture in APIs, the factory, OpenGLTexture2D, SubTexture2D, and tests.
3. Delete Texture2D.cs.
4. NSubstitute: Substitute.For<Texture>() works only if Texture is mockable; if abstract blocks mocks, keep Texture as a class with virtual Bind, as today, without the empty subclass. Do not add ITexture just to mock.
5. Build the solution. Run Engine.Tests (SubTexture2D, TextureFactory) and Engine.GraphicsTests.

Done when: textures load as before, and Texture2D does not exist.
```
