# 27 — Usuń GameIocLifetime.Scoped

**Tag:** `yagni`  
**Finding:** żaden `[Register]` nie używa `GameIocLifetime.Scoped`.  
**Ścieżka:** `Scripting/GameIocLifetime.cs`

## Prompt

```
Zrób ponytail fix: usuń nieużywany lifetime Scoped z rejestracji skryptów.

Kontekst:
- Scripting/GameIocLifetime.cs — Transient, Singleton, Scoped
- RegisterAttribute domyślnie Singleton
- GameAssemblyContainerRegistration mapuje Scoped → Reuse.Scoped
- IGameSystem i tak jest wymuszany na Transient
- Gry i testy używają [Register(typeof(IGameSystem))] bez lifetime albo z domyślnym
- Grep GameIocLifetime.Scoped / Lifetime.Scoped nie znajduje użyć poza switchem

Zadanie:
1. Grep GameIocLifetime i Register( w skryptach, szablonach, testach.
2. Jeśli Scoped nie jest używany, usuń wartość enuma i gałąź switch.
3. Nieznany lifetime nadal ma rzucać.
4. Zaktualizuj docs/guide/scripting jeśli opisują Scoped.
5. Uruchom GameAssemblyContainerRegistrationTests. Zbuduj Scripting i Engine.

Gotowe gdy: Singleton/Transient działają, Scoped nie jest częścią API.
```
