# 15 — Field editory jako lambdy

**Tag:** `shrink`  
**Finding:** osiem klas IFieldEditor po jednym typie.  
**Ścieżka:** `Editor/UI/FieldEditors/`

## Prompt

```
Zrób ponytail fix: zetnij osiem klas field editorów do jednej rejestracji. Zachowaj wygląd inspektora skryptów.

Kontekst:
- Editor/UI/FieldEditors/: IFieldEditor + Bool, Double, Float, Int, String, Vector2, Vector3, Vector4
- Każdy prosty edytor to ~16 linii: ValueType + ImGui Draw
- Vector* używają VectorPanel / MultiField.SameFloat
- UIPropertyRenderer(IEnumerable<IFieldEditor>) buduje słownik po Type
- EditorIoCContainer robi RegisterMany dla każdej klasy
- IFieldEditor istnieje, bo typy są odkrywane dla pól skryptów — nie usuwaj strategii, jeśli UIPropertyRenderer jej potrzebuje. Możesz zostawić interfejs i jedną klasę z tablicą lambd.

Zadanie:
1. Przeczytaj UIPropertyRenderer i wszystkie FieldEditors.
2. Zastąp osiem klas jedną rejestracją (słownik Type → Draw). Zachowaj zachowanie: DragFloat/DragInt/Checkbox/InputDouble/InputText, VectorPanel dla wektorów, MaxTextInputLength dla string.
3. Zaktualizuj EditorIoCContainer.
4. Nie zmieniaj ComponentEditors ani layoutu inspektora komponentów, chyba że też biorą IFieldEditor.
5. Zbuduj Editor. Jeśli są testy field editorów / property renderer, uruchom je.

Gotowe gdy: inspektor pól skryptu rysuje te same kontrolki, a folder FieldEditors nie ma ośmiu prawie pustych klas.
```
