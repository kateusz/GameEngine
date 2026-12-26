# 24. Stop shipping Box2D on the GameScriptSdk and game templates

- **Tag:** `yagni`
- **Paths:** `GameScriptSdk/GameScriptSdk.csproj`, `Editor/Features/Project/GameProjectScriptBootstrapper.cs`, `Editor/Scripting/ScriptCompilationReferences.cs`
- **Estimated cut:** 1 SDK package + template references
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

No script under `games/**` has `using Box2D`. Scripts use components and `IPhysicsQueries`. Even so:
- `GameScriptSdk` takes `Box2D.NetStandard` and copies the DLL into staging
- `GameProjectScriptBootstrapper` writes a Box2D HintPath into the generated game csproj
- `ScriptCompilationReferences.AddBox2D` adds the reference when compiling scripts

Engine still needs Box2D. This finding is about the script surface, not runtime physics.

## Fix prompt

Copy the entire block below and paste it as the task for the agent that will apply the fix.

```text
## Shared rules for the agent applying the fix

- Repo: GameEngine (C# / .NET 10). Base branch: `perf-impr`.
- Fix **only this one finding**. Do not touch the other audit items.
- Read the listed files and grep callers first. Then make the smallest working diff.
- Do not add new abstractions, packages, or layers for future use.
- Keep runtime behavior the same, unless the finding explicitly deletes dead code.
- Update tests and docs that would otherwise be wrong after the change.
- Build and run the tests this change can break.
- Do not commit secrets. Do not touch `bin/`, `obj/`, or `artifacts/`.

## Finding
`yagni:` Box2D on the script surface. Replacement: scripts stay on components + `IPhysicsQueries`; Engine keeps Box2D.

## Goal
Stop packing Box2D into the SDK and newly generated game projects, as long as no existing script needs it. 2D physics runtime stays the same.

## Scope
1. Grep `Box2D` in `games/`, `Editor/Scripting`, the bootstrapper, and `GameScriptSdk`.
2. If no script uses Box2D types:
   - remove the PackageReference and copy from `GameScriptSdk.csproj`
   - remove the HintPath from the csproj generator in `GameProjectScriptBootstrapper`
   - remove `AddBox2D` from `ScriptCompilationReferences`
3. Keep `Box2D.NetStandard` on `Engine/Engine.csproj`.
4. If you find a script that uses Box2D, do not remove the references; describe the exception and stop.
5. Update docs/guide only if they say scripts reference Box2D.

## Verification
- `dotnet build GameScriptSdk/GameScriptSdk.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj` (script compilation, if covered)
- Engine physics tests still pass

## Done when
New game projects and SDK staging do not carry Box2D, and the engine still simulates 2D through Box2D.
```

