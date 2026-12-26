# 21 — Delete IPropertiesPanel

**Tag:** `yagni`  
**Finding:** `IPropertiesPanel` is implemented and never resolved.  
**Path:** `Editor/Panels/IPropertiesPanel.cs`

## Prompt

```
Do a ponytail fix: delete the dead IPropertiesPanel. Keep PropertiesPanel and IEditorPanel.

Context:
- Editor/Panels/IPropertiesPanel.cs — only Draw()
- PropertiesPanel : IPropertiesPanel, IEditorPanel
- Grep IPropertiesPanel hits only the interface and the class declaration
- Panels are registered as RegisterMany<PropertiesPanel> / IEditorPanel, not through IPropertiesPanel
- KEEP IConsolePanel — it is resolved and used by the log sink

Task:
1. Grep IPropertiesPanel.
2. Remove the interface from PropertiesPanel and delete IPropertiesPanel.cs.
3. Do not touch IEditorPanel or IConsolePanel.
4. Build Editor.

Done when: the properties panel works, and IPropertiesPanel does not exist.
```
