# 18 — Nie wystawiaj Box2D skryptom gier

**Tag:** `yagni`  
**Finding:** Box2D jest stage'owany do GameScriptSdk i wpisywany do nowych csproj gier, a żaden skrypt gry go nie używa.  
**Ścieżka:** `GameScriptSdk/GameScriptSdk.csproj`

## Prompt

```
Zrób ponytail fix: skrypty gier nie powinny dostawać Box2D.NetStandard. Fizyka 2D zostaje w silniku za IPhysicsQueries / komponentami.

Kontekst:
- GameScriptSdk/GameScriptSdk.csproj referencjonuje Box2D.NetStandard i kopiuje DLL do artifacts/GameScriptSdk
- Editor/Features/Project/GameProjectScriptBootstrapper.cs dopisuje Reference Include="Box2D.NetStandard" do generowanego csproj
- Engine nadal potrzebuje Box2D.NetStandard — NIE usuwaj paczki z Engine/Engine.csproj
- games/*/*.csproj nie referencjonują Box2D; skrypty używają SceneComponents.Physics i IPhysicsQueries
- IslandDash ma własny ColliderComponent, nie Box2D

Zadanie:
1. Grep Box2D w GameScriptSdk, bootstrapperze, games/, assets/scripts, docs/guide/scripting.
2. Usuń PackageReference i copy Box2D z GameScriptSdk.csproj.
3. Usuń wpis Box2D z generowanego csproj w GameProjectScriptBootstrapper.
4. Jeśli docs/guide/scripting/physics.md każe używać Box2D bezpośrednio, popraw na API silnika.
5. Istniejące wygenerowane .engine/sdk w projektach użytkownika nie są w repo — nie zgaduj migracji.
6. Zbuduj GameScriptSdk, Editor, Engine. Uruchom testy bootstrappera jeśli są.

Gotowe gdy: nowy projekt gry kompiluje skrypty bez Box2D, a silnik nadal tworzy świat Box2D.
```
