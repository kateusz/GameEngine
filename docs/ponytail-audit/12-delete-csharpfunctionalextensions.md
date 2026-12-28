# 12. Delete the unused CSharpFunctionalExtensions package

- **Tag:** `delete`
- **Paths:** `Engine/Engine.csproj`
- **Estimated cut:** 1 dependency
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`CSharpFunctionalExtensions` appears only in `Engine/Engine.csproj`. C# code has no `using CSharpFunctionalExtensions`, `Result<T>`, or `Maybe`. The publisher uses its own `Editor/Publisher/PublishResult.cs`.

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
`delete:` unused `CSharpFunctionalExtensions` package. Replacement: nothing.

## Goal
Remove the dead NuGet dependency from Engine.

## Scope
1. Grep `CSharpFunctionalExtensions`, `LanguageExt`, and whether Engine actually uses `Result`/`Maybe` from this library.
2. Remove the `PackageReference` from `Engine/Engine.csproj`.
3. Do not replace `PublishResult` with a new library.
4. Do not add a custom Result type.

## Verification
- `dotnet restore Engine/Engine.csproj`
- `dotnet build Engine/Engine.csproj`
- grep of the package in `*.csproj` = 0

## Done when
Engine builds without this package.
```

