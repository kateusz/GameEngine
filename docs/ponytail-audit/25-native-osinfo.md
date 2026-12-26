# 25 — OperatingSystem instead of OSInfo

**Tag:** `native`  
**Finding:** `OSInfo` wraps `RuntimeInformation`.  
**Path:** `Engine/Platform/OSInfo.cs`

## Prompt

```
Do a ponytail fix: delete OSInfo and call OperatingSystem / RuntimeInformation directly.

Context:
- Engine/Platform/OSInfo.cs — IsWindows, IsMacOS, OSDescription, OSArchitecture
- OSDescription and OSArchitecture have no callers
- IsWindows/IsMacOS: PathBuilder, Editor FilePicker/FolderPicker, NewProjectPopup
- PlatformDetection already uses OperatingSystem.IsWindows/IsMacOS/IsLinux
- OSInfo is internal in Engine; check whether Editor can see it via InternalsVisibleTo / public. If Editor uses OSInfo, Engine must keep exporting the needed API OR Editor calls OperatingSystem itself — Editor can use OperatingSystem without OSInfo.

Task:
1. Grep OSInfo.
2. At every call site use OperatingSystem.IsWindows() / IsMacOS().
3. Delete OSInfo.cs.
4. PathBuilder.NormalizeSlashes must keep current slash behavior on Windows and macOS.
5. Build Engine and Editor.

Done when: pickers and PathBuilder behave as before, and OSInfo does not exist.
```
