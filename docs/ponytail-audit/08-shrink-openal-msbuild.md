# 08 — Shared MSBuild for OpenAL Soft

**Tag:** `shrink`  
**Finding:** OpenAL Soft copy targets are duplicated across host `.csproj` files.  
**Path:** `Engine/Engine.csproj`

## Prompt

```
Do a ponytail fix: one shared MSBuild file for copying native OpenAL Soft. Do not change which libraries get copied.

Context:
- Engine/Engine.csproj, Editor/Editor.csproj, Sandbox/Sandbox.csproj copy CopyOpenALNative (Windows) and CopyOpenALSoftMacOS
- Benchmark/Benchmark.csproj has only Windows CopyOpenALNative
- Runtime/Runtime.csproj has CopyOpenALNative plus AddOpenALToPublish (Windows NuGet, Linux native/openal-soft, macOS Homebrew)
- Engine already has Engine/Engine.Shaders.props imported by hosts — same pattern
- Windows paths: USERPROFILE\.nuget\packages\openal.soft\1.23.1\... or NuGetPackageRoot on publish
- macOS: /opt/homebrew/... and /usr/local/...
- Linux publish: native/openal-soft/$(RuntimeIdentifier)/libopenal.so.1

Task:
1. Read every OpenAL block in the listed csproj files. Keep host vs publish differences.
2. Extract shared targets into one .props file (for example Engine/OpenAL.Native.props). Hosts import it. The publish-specific target may stay in Runtime or in the same props under a RuntimeIdentifier condition.
3. Remove the duplicated targets from the csproj files.
4. Do not change the OpenAL.Soft version or the vendored Linux binary.
5. Build Engine, Editor, Runtime, Sandbox, Benchmark on this machine. If publish targets cannot run, at least confirm Runtime.csproj still defines AddOpenALToPublish with the same paths.

Done when: every host still gets OpenAL, and the copy logic lives in one props file.
```
