# 24 — Rejestruj JsonSerializerOptions zamiast wrappera

**Tag:** `shrink`  
**Finding:** `SerializerOptions` tylko owija `JsonSerializerOptions`.  
**Ścieżka:** `Engine/Scene/Serializer/SerializerOptions.cs`

## Prompt

```
Zrób ponytail fix: usuń wrapper SerializerOptions. DI ma dawać gotowe JsonSerializerOptions dla scen/prefabów.

Kontekst:
- Engine/Scene/Serializer/SerializerOptions.cs tworzy JsonSerializerOptions z WriteIndented, Vector2/3/4Converter, JsonStringEnumConverter, potem MakeReadOnly
- DI: container.Register<SerializerOptions>(Reuse.Singleton)
- SceneSerializer i PrefabSerializer biorą SerializerOptions i czytają .Options
- Inne hosty mają własne JsonSerializerOptions (GameConfiguration, EditorPreferences) — nie scalaj ich z opcjami scen

Zadanie:
1. Grep SerializerOptions.
2. Zarejestruj JsonSerializerOptions (albo nazwaną instancję, jeśli kontener nie lubi gołego JsonSerializerOptions — wtedy najprostszy istniejący wzorzec, bez nowego typu jeśli się da).
3. SceneSerializer / PrefabSerializer przyjmują JsonSerializerOptions.
4. Usuń SerializerOptions.cs.
5. Zachowaj konwertery i indented JSON.
6. Uruchom SerializationTests, SceneSerializer* tests. Zbuduj Engine i Editor.

Gotowe gdy: zapis/odczyt scen jest identyczny, a wrapper SerializerOptions nie istnieje.
```
