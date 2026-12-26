# 05 — Remove pass-through buffer factories

**Tag:** `yagni`  
**Finding:** `IVertexBufferFactory` / `IIndexBufferFactory` / `IVertexArrayFactory` only `new OpenGL*()`.  
**Paths:** `Engine/Platform/OpenGL/VertexBufferFactory.cs`, `IndexBufferFactory.cs`, `VertexArrayFactory.cs`

## Prompt

```
Do a ponytail fix: remove the pass-through vertex/index/VAO buffer factories. Do not touch ShaderFactory, TextureFactory, MeshFactory, ModelFactory, or FrameBufferFactory — those cache or build presets.

Context:
- VertexBufferFactory.Create → new OpenGLVertexBuffer(...)
- IndexBufferFactory.Create → new OpenGLIndexBuffer(...)
- VertexArrayFactory.Create → new OpenGLVertexArray()
- Interfaces: Engine/Renderer/Buffers/IVertexBufferFactory.cs, IIndexBufferFactory.cs, Engine/Renderer/Buffers/VertexArray/IVertexArrayFactory.cs
- Registration: Engine/Core/DI/EngineIoCContainer.RegisterFactories
- Call sites include Graphics2D, Graphics3D, Mesh, MeshFactory, ModelFactory, SceneRenderPipeline, passes, EditorViewport, Benchmark, HeadlessGraphicsContextFixture
- Tests heavily mock these factories (NSubstitute), and StaticMeshMergingTests has ThrowingVertexArrayFactory

Task:
1. Grep every use of the three factories and their interfaces, including tests and Benchmark.
2. In production, create OpenGLVertexBuffer / OpenGLIndexBuffer / OpenGLVertexArray directly or through existing GL types, without a new abstraction.
3. Engine core must not start importing Silk.NET.OpenGL. If the factories currently isolate GL from Engine/, keep creation on the Platform/OpenGL side (for example methods on OpenGLRendererApi, or an existing factory type already in Platform). Shortest path that does not break the IRendererAPI boundary.
4. Delete the dead interfaces, implementations, and DI registrations.
5. Update tests: mock IRendererAPI / IFrameBuffer, or use real GL factories in graphics fixtures. Remove ThrowingVertexArrayFactory if the throw can happen another way without a new layer.
6. Build the solution. Run Engine.Tests, Engine.GraphicsTests, Editor.Tests.

Done when: IVertexBufferFactory/IIndexBufferFactory/IVertexArrayFactory are gone, and 2D/3D drawing plus tests pass.
```
