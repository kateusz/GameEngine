# 02 — Wspólny helper OpenAL EFX

**Tag:** `shrink`  
**Finding:** klasy efektów EFX kopiują ten sam `GetProc`, delegaty i cykl życia slotu.  
**Ścieżka:** `Engine/Platform/OpenAL/Effects/`

## Prompt

```
Zrób ponytail fix: wytnij duplikację w OpenAL EFX. Zachowanie efektów ma zostać takie samo.

Kontekst:
- Engine/Platform/OpenAL/Effects/OpenALReverbEffect.cs (~153)
- Engine/Platform/OpenAL/Effects/OpenALEchoEffect.cs (~121)
- Engine/Platform/OpenAL/Effects/OpenALLowPassEffect.cs (~109)
- Reverb i Echo powtarzają: delegaty alGenEffects/alDeleteEffects/alEffecti/alEffectf/alGenAuxiliaryEffectSlots/alDeleteAuxiliaryEffectSlots/alAuxiliaryEffectSloti, GetProc, tworzenie effect+slot, Dispose slot/effect.
- LowPass używa filtrów (alGenFilters), nie slotów aux — nie wciskaj go na siłę w ten sam typ, jeśli to wydłuży kod. Wspólny GetProc i ewentualnie wspólny Dispose helper wystarczą.
- OpenALAudioEffectFactory tworzy efekty i przy braku EFX zwraca NoOpAudioEffect. Tego nie zmieniaj.
- EFX jest ładowane przez AL.GetProcAddress, nie przez paczki Silk.NET.OpenAL.Extensions.

Zadanie:
1. Przeczytaj trzy klasy efektów i fabrykę.
2. Wyciągnij tylko realnie powtórzony kod (GetProc + ewentualnie wspólny lifecycle effect/slot dla Reverb i Echo) do jednego internal helpera w tym samym folderze.
3. Zostaw stałe i Apply() specyficzne dla efektu w klasach efektów.
4. Nie zmieniaj mapowania amount→parametry, fallbacku EAX reverb na macOS, ani logów poza tym, co wynika z przeniesienia.
5. Nie dodawaj interfejsów, fabryk ani paczek.
6. Uruchom testy Engine.Tests związane z audio, jeśli istnieją. Zbuduj Engine.

Gotowe gdy: trzy efekty działają jak wcześniej, a wspólny kod EFX żyje w jednym miejscu.
```
