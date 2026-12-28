# 17. Delete unused Bogus from ECS.Tests

- **Tag:** `delete`
- **Paths:** `tests/ECS.Tests/ECS.Tests.csproj`
- **Estimated cut:** redundant PackageReference (Bogus stays on Engine.Tests)
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`tests/ECS.Tests/ECS.Tests.csproj` references Bogus, but no test under `tests/ECS.Tests` uses `Bogus` or `Faker`. Engine.Tests uses Bogus in several files; leave it there.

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
`delete:` unused `Bogus` on ECS.Tests. Replacement: nothing.

## Goal
Remove the dead package from ECS.Tests.

## Scope
1. Grep `Bogus` / `Faker` in `tests/ECS.Tests`.
2. Remove the PackageReference from `tests/ECS.Tests/ECS.Tests.csproj`.
3. Do not change `tests/Engine.Tests`.

## Verification
- `dotnet test tests/ECS.Tests/ECS.Tests.csproj`

## Done when
ECS.Tests pass without Bogus.
```

