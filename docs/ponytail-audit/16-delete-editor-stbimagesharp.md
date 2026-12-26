# 16. Delete unused StbImageSharp from Editor

- **Tag:** `delete`
- **Paths:** `Editor/Editor.csproj`
- **Estimated cut:** redundant PackageReference (package stays on Engine)
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

`StbImageSharp` is used in `Engine/Platform/OpenGL/TextureFileDecoder.cs`. `Editor/Editor.csproj` also references it, but no Editor file imports `StbImageSharp`. Editor gets the decoder through Engine.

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
`delete:` redundant `StbImageSharp` on Editor. Replacement: decoding stays in Engine.

## Goal
Remove the dead PackageReference from Editor. Texture loading stays the same.

## Scope
1. Grep `StbImage` / `ImageResult` in `Editor/`.
2. Remove the package only from `Editor/Editor.csproj`.
3. Keep the package on `Engine/Engine.csproj`.

## Verification
- `dotnet build Editor/Editor.csproj`
- grep `StbImageSharp` in `Editor/` = 0

## Done when
Editor builds without its own StbImageSharp reference.
```

