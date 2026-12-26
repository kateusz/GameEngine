# 09 — Benchmark używa pickera folderów z Editora

**Tag:** `shrink`  
**Finding:** Benchmark kopiuje folder picker Editora.  
**Ścieżka:** `Benchmark/Platform/`

## Prompt

```
Zrób ponytail fix: Benchmark nie powinien utrzymywać własnej kopii folder pickera.

Kontekst:
- Editor/Platform: FilePicker, FolderPicker, WindowsFilePicker(+Unsupported), WindowsFolderPicker(+Unsupported)
- Benchmark/Platform: FolderPicker.cs, WindowsFolderPicker.cs, WindowsFolderPicker.Unsupported.cs — ten sam wzorzec FolderBrowserEx na Windows
- Benchmark.csproj NIE referencjonuje Editor.csproj. Ma UseWindowsForms i FolderBrowserEx na Windows, jak Editor.
- Benchmark nie potrzebuje file pickera, tylko folder pickera.

Zadanie:
1. Porównaj pliki pickera w Editor/Platform i Benchmark/Platform.
2. Najmniejszy działający ruch: Benchmark kompiluje pliki Editora przez Compile Include Link, bez referencji całego Editora. Jeśli to się gryzie z namespace Editor.Platform, zmień using w Benchmark — nie przenoś całego Editora.
3. Alternatywa tylko jeśli linkowanie nie działa: wspólny mały zestaw plików. Nie twórz nowego projektu, jeśli link wystarczy.
4. Usuń zduplikowane pliki z Benchmark/Platform.
5. Zostaw FolderBrowserEx na Windows w Benchmark, jeśli picker nadal go używa.
6. Zbuduj Benchmark i Editor na tej maszynie.

Gotowe gdy: Benchmark otwiera folder tym samym kodem co Editor, bez kopii w Benchmark/Platform.
```
