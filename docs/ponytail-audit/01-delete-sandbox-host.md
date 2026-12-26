# 01. Delete the unused Sandbox host

- **Tag:** `delete`
- **Paths:** `Sandbox/`, `GameEngine.sln`, comment in `Engine/Core/Application.cs`
- **Estimated cut:** ~239 C# lines + project + asset
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

The `Sandbox` host is a separate exe with a 2D tile map. It is listed in `GameEngine.sln`, so `dotnet build` of the solution compiles it, but:
- CI does not run Sandbox and has no dedicated job for it,
- README and `docs/` do not describe it,
- no other project references it.

This is a leftover playground. Editor, Runtime, and Benchmark cover the real hosts.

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
`delete:` unused Sandbox host. Replacement: nothing.

## Goal
Remove the `Sandbox` project from the repository. CI, docs, and other projects do not use it.

## Scope
1. Delete the `Sandbox/` directory (Program, Application, Layer, csproj, assets).
2. Remove the Sandbox project from `GameEngine.sln` (Project entry, configurations, NestedProjects if present).
3. Update the comment in `Engine/Core/Application.cs` that lists `(Editor, Runtime, Sandbox)`.
4. Grep the whole repo for `Sandbox` and clean remaining dead references (leave git history alone).
5. Do not change Editor, Runtime, or Benchmark.

## Verification
- `dotnet build GameEngine.sln`
- `dotnet test tests/Engine.Tests/Engine.Tests.csproj --no-restore` if restore already ran; otherwise plain `dotnet test`
- grep: no `Sandbox` in source files and the solution, except CHANGELOG if you leave it untouched

## Done when
The solution builds without the Sandbox project, and no production host depends on the deleted files.
```

