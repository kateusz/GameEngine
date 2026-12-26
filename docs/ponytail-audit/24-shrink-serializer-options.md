# 24 — Register JsonSerializerOptions instead of the wrapper

**Tag:** `shrink`  
**Finding:** `SerializerOptions` only wraps `JsonSerializerOptions`.  
**Path:** `Engine/Scene/Serializer/SerializerOptions.cs`

## Prompt

```
Do a ponytail fix: delete the SerializerOptions wrapper. DI should provide ready JsonSerializerOptions for scenes/prefabs.

Context:
- Engine/Scene/Serializer/SerializerOptions.cs creates JsonSerializerOptions with WriteIndented, Vector2/3/4Converter, JsonStringEnumConverter, then MakeReadOnly
- DI: container.Register<SerializerOptions>(Reuse.Singleton)
- SceneSerializer and PrefabSerializer take SerializerOptions and read .Options
- Other hosts have their own JsonSerializerOptions (GameConfiguration, EditorPreferences) — do not merge those with scene options

Task:
1. Grep SerializerOptions.
2. Register JsonSerializerOptions (or a named instance if the container dislikes bare JsonSerializerOptions — then the simplest existing pattern, without a new type if possible).
3. SceneSerializer / PrefabSerializer take JsonSerializerOptions.
4. Delete SerializerOptions.cs.
5. Keep the converters and indented JSON.
6. Run SerializationTests and SceneSerializer* tests. Build Engine and Editor.

Done when: scene save/load is identical, and the SerializerOptions wrapper does not exist.
```
