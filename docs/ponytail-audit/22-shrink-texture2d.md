# 22 — Texture2D → Texture

**Tag:** `shrink`  
**Finding:** `Texture2D` to pusta podklasa `Texture`.  
**Ścieżka:** `Engine/Renderer/Textures/Texture2D.cs`

## Prompt

```
Zrób ponytail fix: usuń pustą klasę Texture2D i używaj Texture. Nie zmieniaj loadera, cache ani formatów GPU.

Kontekst:
- Engine/Renderer/Textures/Texture2D.cs to jedna linia: public class Texture2D : Texture;
- Texture jest abstract, ma Width/Height/UvScale/Bind/Dispose
- OpenGLTexture2D : Texture2D
- TextureFactory, SubTexture2D, IGraphics2D/3D, pipeline, edytor i testy używają Texture2D; testy robią Substitute.For<Texture2D>()
- BindTexture2D na IRendererAPI to nazwa metody GL, nie typ — zostaw

Zadanie:
1. Grep Texture2D w całym repo.
2. Zamień typ Texture2D na Texture w API, factory, OpenGLTexture2D, SubTexture2D i testach.
3. Usuń Texture2D.cs.
4. NSubstitute: Substitute.For<Texture>() zadziała tylko jeśli Texture nie jest abstract w sposób blokujący mock; jeśli abstract przeszkadza mockom, zostaw Texture jako klasę z virtual Bind, tak jak dziś, bez pustej podklasy. Nie dodawaj ITexture tylko po to, żeby mockować.
5. Zbuduj solucję. Uruchom Engine.Tests (SubTexture2D, TextureFactory) i Engine.GraphicsTests.

Gotowe gdy: tekstury ładują się jak wcześniej, a Texture2D nie istnieje.
```
