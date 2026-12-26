# 04. Collapse the eight IFieldEditor micro-classes

- **Tag:** `shrink`
- **Paths:** `Editor/UI/FieldEditors/`, `Editor/UI/Elements/UIPropertyRenderer.cs`, `Editor/DI/EditorIoCContainer.cs`
- **Estimated cut:** ~120 net lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

There are 8 classes of about 16–29 lines: Int/Float/Double/Bool/String/Vector2/Vector3/Vector4. Each implements `IFieldEditor` and calls one ImGui widget or `VectorPanel`. Registration is 8× `RegisterMany`. The only consumer of the editor dictionary is `UIPropertyRenderer`.

`IFieldEditor` is the script-inspector contract (reflection types). Keep the interface if `UIPropertyRenderer` still maps `Type → editor`. You can keep the interface and replace the 8 files with one built-in set or a switch in the renderer.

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
`shrink:` eight `IFieldEditor` micro-classes. Replacement: one built-in set or a switch in `UIPropertyRenderer`.

## Goal
Reduce field-editor boilerplate without changing inspector appearance or breaking script field editing (`GameComponentEditor` uses `UIPropertyRenderer`).

## Scope
1. Read every file in `Editor/UI/FieldEditors/`, `UIPropertyRenderer`, the registration in `EditorIoCContainer`, and `GameComponentEditor`.
2. Keep the current widgets:
   - int/float/double/bool/string as today
   - Vector2/Vector3 through `VectorPanel`
   - Vector4 through `LayoutDrawer.DrawColorEdit4`
3. Simplest form: one `BuiltinFieldEditors` class or a switch in `UIPropertyRenderer`. Do not add a new plugin registry.
4. `IFieldEditor` may stay if the renderer still takes `IEnumerable<IFieldEditor>`. If after the collapse the interface has one implementation and zero external callers, you may delete it too, but only when the diff is smaller and nothing outside Editor uses it.
5. Remove dead `RegisterMany` lines and unused files.
6. Do not change `IComponentEditor` or component editors.

## Verification
- `dotnet build Editor/Editor.csproj`
- `dotnet test tests/Editor.Tests/Editor.Tests.csproj`
- grep: no leftover names of deleted classes

## Done when
The inspector still draws the same types, and the 8 nearly identical files are gone or collapsed into one place.
```

