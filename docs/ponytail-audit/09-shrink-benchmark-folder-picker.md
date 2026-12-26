# 09 — Benchmark reuses the Editor folder picker

**Tag:** `shrink`  
**Finding:** Benchmark copies the Editor folder picker.  
**Path:** `Benchmark/Platform/`

## Prompt

```
Do a ponytail fix: Benchmark should not keep its own copy of the folder picker.

Context:
- Editor/Platform: FilePicker, FolderPicker, WindowsFilePicker(+Unsupported), WindowsFolderPicker(+Unsupported)
- Benchmark/Platform: FolderPicker.cs, WindowsFolderPicker.cs, WindowsFolderPicker.Unsupported.cs — same FolderBrowserEx pattern on Windows
- Benchmark.csproj does NOT reference Editor.csproj. It has UseWindowsForms and FolderBrowserEx on Windows, like Editor.
- Benchmark needs the folder picker, not the file picker.

Task:
1. Compare the picker files in Editor/Platform and Benchmark/Platform.
2. Smallest working move: Benchmark compiles the Editor files via Compile Include Link, without referencing all of Editor. If that clashes with the Editor.Platform namespace, change the using in Benchmark — do not move all of Editor.
3. Alternative only if linking fails: a small shared set of files. Do not create a new project if the link is enough.
4. Delete the duplicated files from Benchmark/Platform.
5. Keep FolderBrowserEx on Windows in Benchmark if the picker still uses it.
6. Build Benchmark and Editor on this machine.

Done when: Benchmark opens a folder with the same code as Editor, with no copy under Benchmark/Platform.
```
