# 25 — OperatingSystem zamiast OSInfo

**Tag:** `native`  
**Finding:** `OSInfo` owija `RuntimeInformation`.  
**Ścieżka:** `Engine/Platform/OSInfo.cs`

## Prompt

```
Zrób ponytail fix: usuń OSInfo i wołaj OperatingSystem / RuntimeInformation bezpośrednio.

Kontekst:
- Engine/Platform/OSInfo.cs — IsWindows, IsMacOS, OSDescription, OSArchitecture
- OSDescription i OSArchitecture nie mają callerów
- IsWindows/IsMacOS: PathBuilder, Editor FilePicker/FolderPicker, NewProjectPopup
- PlatformDetection już używa OperatingSystem.IsWindows/IsMacOS/IsLinux
- OSInfo jest internal w Engine; Editor go widzi? Sprawdź InternalsVisibleTo / public. Jeśli Editor używa OSInfo, Engine musi nadal eksportować potrzebne API ALBO Editor woła OperatingSystem sam — Editor może użyć OperatingSystem bez OSInfo.

Zadanie:
1. Grep OSInfo.
2. W każdym call site użyj OperatingSystem.IsWindows() / IsMacOS().
3. Usuń OSInfo.cs.
4. PathBuilder.NormalizeSlashes ma zachować obecne zachowanie slashy na Windows i macOS.
5. Zbuduj Engine i Editor.

Gotowe gdy: pickery i PathBuilder zachowują się jak wcześniej, a OSInfo nie istnieje.
```
