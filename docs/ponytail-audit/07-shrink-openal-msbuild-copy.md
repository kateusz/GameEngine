# 07. Deduplicate OpenAL copy targets

- **Tag:** `shrink`
- **Paths:** `Engine/Engine.csproj`, `Editor/Editor.csproj`, `Runtime/Runtime.csproj`, `Sandbox/Sandbox.csproj`, `Benchmark/Benchmark.csproj`
- **Estimated cut:** ~75–130 MSBuild lines
- **Source:** ponytail-audit on branch `perf-impr`

## Finding

The `CopyOpenALNative` (Windows) and `CopyOpenALSoftMacOS` targets are pasted into several csproj files. Engine already has them in `Engine/Engine.csproj`. Hosts repeat the same code. Benchmark omits the macOS target. Runtime also has a unique `AddOpenALToPublish` target; leave that alone except for importing a shared file.

The repo already has a shared-props pattern: `Engine/Engine.Shaders.props`.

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
`shrink:` duplicated native OpenAL copy targets. Replacement: one imported `.props`, same pattern as `Engine.Shaders.props`.

## Goal
One source of truth for copying `OpenAL32.dll` / `libopenal*.dylib` into host output. Windows/macOS audio behavior stays the same.

## Scope
1. Compare the targets in `Engine/Engine.csproj`, `Editor/Editor.csproj`, `Runtime/Runtime.csproj`, `Sandbox/Sandbox.csproj`, `Benchmark/Benchmark.csproj`.
2. If finding 01 (Sandbox) is not done yet, include Sandbox; if the directory is already gone, skip it.
3. Extract a shared file, for example `Engine/Engine.OpenAL.props`, and import it from Engine plus the hosts that copy native libs today.
4. Keep `AddOpenALToPublish` in `Runtime.csproj` (RID publish, vendored Linux lib). It may stay local.
5. Do not change the `OpenAL.Soft` package version. Do not touch the C# OpenAL loader.
6. Add the missing macOS copy to Benchmark only if the shared props already provides it; do not add new platforms.

## Verification
- `dotnet build Engine/Engine.csproj`
- `dotnet build Editor/Editor.csproj`
- `dotnet build Runtime/Runtime.csproj`
- `dotnet build Benchmark/Benchmark.csproj`
- grep `CopyOpenALNative`: definition only in the shared props (plus Runtime publish if needed)

## Done when
Hosts still get native OpenAL in output, and the duplicated targets are gone from the csproj files.
```

