# 15 — Field editors as lambdas

**Tag:** `shrink`  
**Finding:** eight one-type `IFieldEditor` classes.  
**Path:** `Editor/UI/FieldEditors/`

## Prompt

```
Do a ponytail fix: collapse the eight field editor classes into one registration. Keep the script inspector look.

Context:
- Editor/UI/FieldEditors/: IFieldEditor + Bool, Double, Float, Int, String, Vector2, Vector3, Vector4
- Each simple editor is ~16 lines: ValueType + ImGui Draw
- Vector* use VectorPanel / MultiField.SameFloat
- UIPropertyRenderer(IEnumerable<IFieldEditor>) builds a dictionary by Type
- EditorIoCContainer does RegisterMany for each class
- IFieldEditor exists because script fields are discovered by type — do not delete the strategy if UIPropertyRenderer needs it. You may keep the interface and one class with a table of lambdas.

Task:
1. Read UIPropertyRenderer and every FieldEditor.
2. Replace the eight classes with one registration (Type → Draw dictionary). Keep behavior: DragFloat/DragInt/Checkbox/InputDouble/InputText, VectorPanel for vectors, MaxTextInputLength for strings.
3. Update EditorIoCContainer.
4. Do not change ComponentEditors or the component inspector layout unless they also take IFieldEditor.
5. Build Editor. If field editor / property renderer tests exist, run them.

Done when: the script field inspector draws the same controls, and FieldEditors is not eight nearly empty classes.
```
