# 21 — Usuń IPropertiesPanel

**Tag:** `yagni`  
**Finding:** `IPropertiesPanel` jest zaimplementowany i nigdy resolve'owany.  
**Ścieżka:** `Editor/Panels/IPropertiesPanel.cs`

## Prompt

```
Zrób ponytail fix: usuń martwy IPropertiesPanel. Zostaw PropertiesPanel i IEditorPanel.

Kontekst:
- Editor/Panels/IPropertiesPanel.cs — tylko Draw()
- PropertiesPanel : IPropertiesPanel, IEditorPanel
- Grep IPropertiesPanel trafia tylko w interfejs i deklarację klasy
- Panele są rejestrowane jako RegisterMany<PropertiesPanel> / IEditorPanel, nie przez IPropertiesPanel
- IConsolePanel ZOSTAJE — jest resolve'owany i używany przez sink logów

Zadanie:
1. Grep IPropertiesPanel.
2. Zdejmij interfejs z PropertiesPanel i usuń IPropertiesPanel.cs.
3. Nie ruszaj IEditorPanel ani IConsolePanel.
4. Zbuduj Editor.

Gotowe gdy: panel właściwości działa, IPropertiesPanel nie istnieje.
```
