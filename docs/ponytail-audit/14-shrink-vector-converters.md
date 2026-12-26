# 14 — Jeden konwerter JSON wektorów

**Tag:** `shrink`  
**Finding:** trzy prawie identyczne Vector2/3/4Converter.  
**Ścieżka:** `Engine/Scene/Serializer/Vector2Converter.cs`

## Prompt

```
Zrób ponytail fix: scal konwertery JSON Vector2/Vector3/Vector4. Format scen musi zostać [x,y] / [x,y,z] / [x,y,z,w], a NaN/Infinity przy zapisie nadal ma iść jako 0.

Kontekst:
- Engine/Scene/Serializer/Vector2Converter.cs, Vector3Converter.cs, Vector4Converter.cs
- Rejestracja w SerializerOptions
- Vector4Converter jest public, V2/V3 internal — po scaleniu zachowaj widoczność wymaganą przez callery
- System.Text.Json nie ma wbudowanych konwerterów Vector* — NIE usuwaj konwersji, tylko duplikację
- Testy: tests/Engine.Tests/SerializationTests.cs

Zadanie:
1. Przeczytaj trzy konwertery i SerializerOptions.
2. Zastąp je jednym internal helperem/konwerterem z parametrem liczby składowych, albo trzema cienkimi klasami wołającymi wspólną Read/Write. Wybierz mniejszy diff.
3. Zachowaj błąd "Expected start of array" i sanityzację NaN/Infinity.
4. Nie zmieniaj JSON scen ani prefabów.
5. Uruchom SerializationTests i testy serializacji scen.

Gotowe gdy: roundtrip wektorów jest identyczny, a trzy kopie Read/Write zniknęły.
```
