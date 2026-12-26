# 05 — Usuń pass-through factory buforów

**Tag:** `yagni`  
**Finding:** `IVertexBufferFactory` / `IIndexBufferFactory` / `IVertexArrayFactory` tylko robią `new OpenGL*()`.  
**Ścieżki:** `Engine/Platform/OpenGL/VertexBufferFactory.cs`, `IndexBufferFactory.cs`, `VertexArrayFactory.cs`

## Prompt

```
Zrób ponytail fix: usuń pass-through factory buforów wierzchołków/indeksów/VAO. Nie ruszaj ShaderFactory, TextureFactory, MeshFactory, ModelFactory, FrameBufferFactory — one robią cache albo presety.

Kontekst:
- VertexBufferFactory.Create → new OpenGLVertexBuffer(...)
- IndexBufferFactory.Create → new OpenGLIndexBuffer(...)
- VertexArrayFactory.Create → new OpenGLVertexArray()
- Interfejsy: Engine/Renderer/Buffers/IVertexBufferFactory.cs, IIndexBufferFactory.cs, Engine/Renderer/Buffers/VertexArray/IVertexArrayFactory.cs
- Rejestracja: Engine/Core/DI/EngineIoCContainer.RegisterFactories
- Call sites m.in. Graphics2D, Graphics3D, Mesh, MeshFactory, ModelFactory, SceneRenderPipeline, passy, EditorViewport, Benchmark, HeadlessGraphicsContextFixture
- Testy mocno mockują te factory (NSubstitute) i StaticMeshMergingTests ma ThrowingVertexArrayFactory

Zadanie:
1. Grep wszystkich użyć trzech factory i ich interfejsów, łącznie z testami i Benchmark.
2. W produkcji twórz OpenGLVertexBuffer / OpenGLIndexBuffer / OpenGLVertexArray bezpośrednio albo przez istniejące typy GL, bez nowej abstrakcji.
3. Engine core nie może zacząć importować Silk.NET.OpenGL. Jeśli dziś factory izoluje GL od Engine/, zostaw tworzenie po stronie Platform/OpenGL (np. metody na OpenGLRendererApi albo istniejący fabryczny typ, który już jest w Platform). Najkrótsza droga, która nie łamie granicy IRendererAPI.
4. Usuń martwe interfejsy, implementacje i rejestracje DI.
5. Zaktualizuj testy: mockuj IRendererAPI / IFrameBuffer albo używaj prawdziwych factory GL w graphics fixtures. Usuń ThrowingVertexArrayFactory jeśli da się rzucić inaczej bez nowej warstwy.
6. Zbuduj solucję. Uruchom Engine.Tests, Engine.GraphicsTests, Editor.Tests.

Gotowe gdy: nie ma IVertexBufferFactory/IIndexBufferFactory/IVertexArrayFactory, a rysowanie 2D/3D i testy przechodzą.
```
