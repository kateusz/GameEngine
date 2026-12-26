# 23 — OpenGLFrameBuffer without the abstract base

**Tag:** `shrink`  
**Finding:** abstract `FrameBuffer` has one subclass, `OpenGLFrameBuffer`.  
**Path:** `Engine/Renderer/Buffers/FrameBuffer/FrameBuffer.cs`

## Prompt

```
Do a ponytail fix: delete the abstract FrameBuffer class. Keep IFrameBuffer and OpenGLFrameBuffer.

Context:
- Engine/Renderer/Buffers/FrameBuffer/FrameBuffer.cs — abstract class FrameBuffer : IFrameBuffer, Dispose pattern, all abstract methods
- Engine/Platform/OpenGL/Buffers/OpenGLFrameBuffer.cs : FrameBuffer
- FrameBufferFactory creates OpenGLFrameBuffer
- Tests mock IFrameBuffer / IFrameBufferFactory, not necessarily FrameBuffer
- KEEP FBO specs (FrameBufferSpecification etc.) — OpenGLFrameBuffer uses them

Task:
1. Read FrameBuffer, IFrameBuffer, OpenGLFrameBuffer, FrameBufferFactory.
2. Move Dispose from the base into OpenGLFrameBuffer if it is not already fully there.
3. OpenGLFrameBuffer implements IFrameBuffer directly.
4. Delete FrameBuffer.cs.
5. Do not change the IFrameBuffer API or attachment specs.
6. Build Engine. Run FrameBuffer / graphics tests if they exist.

Done when: FBOs work, and abstract FrameBuffer does not exist.
```
