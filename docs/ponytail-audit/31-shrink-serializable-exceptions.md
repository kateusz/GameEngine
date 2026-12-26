# 31 — Zwykły Exception bez serializacji

**Tag:** `shrink`  
**Finding:** wyjątki renderera mają boilerplate `[Serializable]` i konstruktory SerializationInfo.  
**Ścieżka:** `Engine/Renderer/Exceptions/RendererInitializationException.cs`

## Prompt

```
Zrób ponytail fix: RendererInitializationException ma być zwykłym Exception. Jeśli finding 16 jeszcze nie wszedł i RenderingException nadal istnieje, jego też uprość albo usuń zgodnie z tamtym findingiem — nie rób obu PR-ów naraz, jeśli tamten już usunął RenderingException.

Kontekst:
- RendererInitializationException : Exception z [Serializable], pustym ctor, ctor(message), ctor(message, inner), protected ctor(SerializationInfo, StreamingContext)
- .NET 10 nie wymaga binarnej serializacji wyjątków
- Call sites: SilkNetGraphicsContext, Graphics2D, OpenGLRendererApi
- Test: GraphicsContextFailureTests oczekuje RendererInitializationException

Zadanie:
1. Przeczytaj RendererInitializationException i call sites.
2. Zostaw klasę i trzy zwykłe konstruktory (default, message, message+inner). Usuń [Serializable], SerializationInfo ctor i using System.Runtime.Serialization.
3. Nie zmieniaj komunikatów ani typów rzucanych.
4. Uruchom GraphicsContextFailureTests. Zbuduj Engine.

Gotowe gdy: inicjalizacja GL nadal rzuca RendererInitializationException, bez ceremonii serializacji.
```
