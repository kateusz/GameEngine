# 14 — One JSON vector converter

**Tag:** `shrink`  
**Finding:** three near-copy Vector2/3/4Converter classes.  
**Path:** `Engine/Scene/Serializer/Vector2Converter.cs`

## Prompt

```
Do a ponytail fix: merge the Vector2/Vector3/Vector4 JSON converters. Scene format must stay [x,y] / [x,y,z] / [x,y,z,w], and NaN/Infinity on write must still become 0.

Context:
- Engine/Scene/Serializer/Vector2Converter.cs, Vector3Converter.cs, Vector4Converter.cs
- Registered in SerializerOptions
- Vector4Converter is public, V2/V3 are internal — after the merge, keep the visibility callers need
- System.Text.Json has no built-in Vector* converters — do NOT delete conversion, only the duplication
- Tests: tests/Engine.Tests/SerializationTests.cs

Task:
1. Read the three converters and SerializerOptions.
2. Replace them with one internal helper/converter parameterized by component count, or three thin classes that call shared Read/Write. Pick the smaller diff.
3. Keep the "Expected start of array" error and NaN/Infinity sanitization.
4. Do not change scene or prefab JSON.
5. Run SerializationTests and scene serialization tests.

Done when: vector roundtrip is identical, and the three Read/Write copies are gone.
```
