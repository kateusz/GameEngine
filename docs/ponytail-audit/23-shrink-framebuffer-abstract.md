# 23 — OpenGLFrameBuffer bez abstrakcyjnej bazy

**Tag:** `shrink`  
**Finding:** abstract `FrameBuffer` ma jedną podklasę `OpenGLFrameBuffer`.  
**Ścieżka:** `Engine/Renderer/Buffers/FrameBuffer/FrameBuffer.cs`

## Prompt

```
Zrób ponytail fix: usuń abstrakcyjną klasę FrameBuffer. Zostaw IFrameBuffer i OpenGLFrameBuffer.

Kontekst:
- Engine/Renderer/Buffers/FrameBuffer/FrameBuffer.cs — abstract class FrameBuffer : IFrameBuffer, Dispose pattern, same abstract metody
- Engine/Platform/OpenGL/Buffers/OpenGLFrameBuffer.cs : FrameBuffer
- FrameBufferFactory tworzy OpenGLFrameBuffer
- Testy mockują IFrameBuffer / IFrameBufferFactory, niekoniecznie FrameBuffer
- Specyfikacje FBO (FrameBufferSpecification itd.) ZOSTAJĄ — używa ich OpenGLFrameBuffer

Zadanie:
1. Przeczytaj FrameBuffer, IFrameBuffer, OpenGLFrameBuffer, FrameBufferFactory.
2. Przenieś Dispose z bazy do OpenGLFrameBuffer jeśli jeszcze go tam nie ma w całości.
3. OpenGLFrameBuffer implementuje IFrameBuffer bezpośrednio.
4. Usuń FrameBuffer.cs.
5. Nie zmieniaj API IFrameBuffer ani specyfikacji attachmentów.
6. Zbuduj Engine. Uruchom testy FrameBuffer / graphics jeśli są.

Gotowe gdy: FBO działa, a abstract FrameBuffer nie istnieje.
```
