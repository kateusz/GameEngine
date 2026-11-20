# Animacja szkieletowa — użycie i odbiór

Data: 2026-11-20. Zakres: wspólny runtime animacji, natywny graf ImGui, pakowanie i gracz IslandDash.

## Użycie

1. Umieść GLB, glTF lub FBX ze szkieletem i klipami w `assets/models`. Obsługiwane są liniowe kanały translation/rotation/scale, do 256 joints na binding i cztery największe dodatnie wpływy wierzchołka. Import normalizuje zredukowane wagi. Niedozwolone dane powodują błąd zamiast cichego obcinania szkieletu.
2. Przeciągnij model do sceny. Model zawierający dane animacji tworzy pojedynczy host z Model Renderer i Animatorem. Zwykłe modele zachowują dotychczasowy import hierarchii. Szkielet bez Animatora jest rysowany w bind pose.
3. W menu kontekstowym modelu w Content Browser wybierz **Utwórz kontroler animacji**. Alternatywnie użyj **Nowy kontroler animacji...** na folderze i wskaż model. Powstaje niezapisany dokument; **Zapisz** tworzy `.animcontroller` obok modelu lub w wybranym folderze.
4. Przeciągaj klipy z lewej listy na graf. Połącz prawy port stanu z lewym portem drugiego stanu. W Inspectorze wybierz klip, pętlę i tempo; dla strzałki ustaw warunki, priorytet, kolejność, czas mieszania i opcjonalne oczekiwanie na koniec klipu. Warunki pojedynczej krawędzi łączą się przez AND; kilka krawędzi wyraża alternatywne drogi. Najpierw wygrywa większy priorytet, potem mniejsza zapisana kolejność. Jeden tick rozpoczyna najwyżej jedno przejście.
5. Ustaw stan wejściowy i parametry typu Float, Int, Bool lub Trigger. Nazwy parametrów są dowolne; powiązania używają trwałych identyfikatorów. Usunięcie wejścia albo używanego parametru wymaga naprawy lub Undo przed zapisem. Historia kontrolera ma 100 pozycji i jest niezależna od historii sceny.
6. Podgląd na dole rysuje rzeczywisty model. Odtwórz/Pauza/Stop dotyczą jego własnej instancji. Wybór pojedynczego klipu udostępnia suwak czasu; **Kontroler** wraca do grafu. Parametry testowe nie są zapisywane. Prawy przycisk obraca podgląd, kółko przybliża. Środkowy przycisk przesuwa graf, a kółko nad grafem zmienia jego skalę. Drag węzła tworzy jedną operację Undo.
7. W Animatorze encji przypisz kontroler przez picker albo przeciągnięcie assetu. Można też odtwarzać pojedynczy klip startowy bez kontrolera. Sceny i prefaby zapisują konfigurację, bez zegarów, triggerów i pozy runtime. Podczas Editor Play definicja grafu jest tylko do odczytu; Inspector wybranej encji pokazuje stan, klip, czas i mieszanie. Odizolowany podgląd działa własnym czasem.

Przykład sterowania z kodu gry, bez zależności od Engine ani edytora:

```csharp
using SceneComponents.Animation;

var animator = visual.GetComponent<AnimatorComponent>();
animator.SetFloat("Speed", horizontalSpeed / maxRunSpeed);
animator.SetBool("Grounded", grounded);
animator.SetFloat("VerticalSpeed", verticalSpeed);
animator.SetBool("Dead", dead);
animator.Pause();
animator.Resume();
animator.PlayClip("walk");      // jawny tryb pojedynczego klipu
animator.CrossFadeClip("idle", .15f);
animator.TransitionToState("Move", .15f); // nazwany stan, z zachowaniem przejść grafu
animator.UseController();       // powrót do świeżego kontrolera
animator.Stop();                // bind pose, domyślne parametry, wyczyszczone triggery
animator.Play();
```

Nazwy `Speed`, `Grounded`, `VerticalSpeed`, `Dead` oraz czasy przejść należą do IslandDash i jego assetu, nie do silnika. Ustawienia i polecenia można przekazać przed zakończeniem ładowania modelu. Jedynym właścicielem aktualizacji zegarów jest AnimationSystem; rendering i dodatkowe viewporty tylko odczytują snapshot pozy.

## Reimport i publikowanie

Istniejące rozpakowane sceny z MeshIndex/Pivot/SuppressDraw pozostają statyczne. **Reimportuj jako model animowany...** w Model Renderer wyświetla informację o zastąpieniu poddrzewa. Undo odtwarza komponenty, lokalne edycje dzieci i oryginalne identyfikatory encji; kolizja identyfikatorów jest sprawdzana przed częściowym odtworzeniem. Po reeksporcie modelu użyj **Reimportuj model** w grafie. Zmiana generacji resetuje podgląd i wymaga ponownego wyboru brakujących klipów. Unikalne nazwy klipów są stabilnymi identyfikatorami; anonimowe lub powtarzające się klipy mają identyfikator wynikający z danych kanałów.

Publisher i IslandDash MeshCook używają `AnimationAssetPreparation.Prepare`. Sprawdzają wszystkie kontrolery w `assets`, także nieużywane przez scenę, przygotowują brakujące/stare `.mesh` i walidują model, klipy i parametry. Błąd zawiera ścieżkę assetu i zatrzymuje publikowanie przed podmianą ukończonego outputu. Normalne źródła pozostają w projekcie. `Prepare(root, cookModels: false)` sprawdza przygotowaną paczkę bez importowania źródeł. IslandDash uruchamia przygotowanie przez `run.ps1 -NoRun` lub `run.sh --no-run`.

Format `.mesh` ma wersję 3 i znacznik importera 11; reader zachowuje odczyt statycznych wersji 1 i 2. Osobna sekcja animacji przechowuje szkielet, bindingi, wagi, klipy i bounds. Animowane siatki mają dodatkowy strumień GPU i nie trafiają do statycznego merge/instancingu ani uproszczonych skinned LOD. Statyczny pipeline zachowuje dotychczasowe grupowanie i LOD.

## Weryfikacja Windows

Sprzęt: NVIDIA GeForce RTX 5060, sterownik 621.01, kontekst **OpenGL 4.1.0**, Windows. Testy importu obejmują oddzielne GLB, glTF i FBX z helperem, dwoma kośćmi i sztywnym akcesorium. macOS **nie jest zweryfikowany**; użytkownik jawnie odłożył ten test w tej sesji.

| Sprawdzenie | Wynik |
|---|---|
| Pełny build Release | Przechodzi; istniejące ostrzeżenia repozytorium pozostają widoczne w logu |
| Engine.Tests | 900 testów, zero błędów w końcowym przebiegu z wyłączoną równoległością kolekcji; uwaga poniżej |
| Editor.Tests | 187 testów, zero błędów |
| ECS.Tests | 54 testy, zero błędów |
| Engine.GraphicsTests | 47 testów na rzeczywistym GL, zero błędów i pominięć |
| IslandDash SelfCheck | Przechodzi; 425 elementów poziomu, 107 kryształów oraz kontrola właściciela transformacji/collidera |
| IslandDash staging | Przechodzi; jeden kontroler zwalidowany wobec rzeczywistych klipów Ooli |
| Source-free standalone | 500 klatek, zero źródłowych GLB/glTF/FBX w osobnej paczce; idle/walk/jump/fall/die, spin, pauza, śmierć i respawn bez błędu Animatora/GL |
| Rzeczywisty Editor | 730 klatek; graf ImGui z modelem Ooli, parametry, Undo/Redo przesunięcia, Editor Play z ruchem/skokiem/spinem/śmiercią/respawnem/pauzą, Stop/Play, reload generacji modelu i zamknięcie projektu |
| Dwie postacie | Ten sam model, idle i walk z tempem 0.5; zatrzymana pierwsza postać zachowuje czas, druga kontynuuje; ruchome światło punktowe i kierunkowe |
| Skinning GPU | Znane przesunięcie X=0.5, picking, color/PBR, emissive, directional i point depth, zero-weight rigid fallback oraz przełączanie hostów renderowania |

Uruchomienia akceptacyjne używają rzeczywistych klas Editor/Runtime, okien Silk.NET, shaderów i framebufferów. Zewnętrzny harness steruje publicznymi poleceniami edytora oraz wejściem gry i zapisuje obraz z własnego framebufferu. Jest to odbiór programowy w natywnym procesie; nie stanowi ręcznego przeklikania wszystkich gestów myszą. Matematyka drag/drop, portów, zoom i Undo ma osobne testy interakcji.

W poprzednim odbiorze w powtórzeniu równoległym wystąpił jeden błąd `BoxCollider2DComponent_SetFriction_ShouldNotBumpRevision`: wspólny statyczny licznik zmienił się z 37 na 45 podczas asercji. Setter Friction nie zwiększa licznika; inne kolekcje testów równolegle zmieniają ten sam globalny stan. Kod fizyki i ten test są niezmienione względem bazy. Wcześniejsze przebiegi równoległe przechodziły, a ówczesny pełny przebieg z `<xUnit><ParallelizeTestCollections>false</ParallelizeTestCollections></xUnit>` w runsettings przeszedł 883/883. Log `final-engine-serial.log` i konfiguracja `final-serial.runsettings` są w archiwum `execution-record-followup/` wskazanego niżej katalogu dowodów. Nie traktujemy nieudanego przebiegu równoległego jako zielonego wyniku.

Lokalny katalog dowodów (poza repozytorium):

`C:/Users/matku/.codex/visualizations/2026/11/20/01a1f844-9722-7391-9b87-f588b4031065/skeletal-acceptance/`

- `sourcefree-complete/runtime-result.json`, `runtime.log`, `runtime-*.png`: uruchomienie bez źródeł, snapshoty i historia rzeczywiście wybieranych klipów.
- `editor-complete/editor-result.json`, `editor.log`, `editor-*.png`: rzeczywisty panel i Editor Play; `editor-final/editor-180.png` pokazuje układ z polskimi znakami oraz stale widocznymi parametrami.
- `control-bind-final/`, `control-animated-final/`: scena dwóch postaci, czasy każdej instancji, cienie i statystyki.
- `baseline-instanced-serial.json`, `current-instanced-serial.json`: pomiary istniejącego benchmarka na kodzie bazowym `f3ae24c5` oraz implementacji, 1000 obiektów, 640×480, seed 12345, 2 s rozgrzewki i 3×3 s pomiaru.
- `baseline-allocations.json`, `current-allocations.json`: odczyt liczników istniejącego benchmarka przez zewnętrzny sampler; bez zmiany frameworka benchmarków.
- `harness/`, `perf-sampler/`, `baseline-code/`: źródła narzędzi akceptacji i wyeksportowany bazowy kod umożliwiają odtworzenie pomiarów.

## Koszt i zachowanie statycznego renderingu

| Metryka, statyczny InstancedMesh | Baza | Po zmianie |
|---|---:|---:|
| Średni czas klatki | 3.492 ms | 3.458 ms |
| Mediana klatki | 3.453 ms | 3.411 ms |
| Color draw calls | 7 | 7 |
| Instanced draws | 6 | 6 |
| Widoczne instances | 477 | 477 |
| Merge groups | 0 | 0 |
| Color CPU | 0.058 ms | 0.065 ms |
| Scene CPU, dodatkowy sampler | 0.242 ms | 0.275 ms |
| Scene allocated bytes/frame | 80 120 | 40 120 |
| Cała klatka allocated bytes, sampler | ok. 98 536 | ok. 58 523 |

To krótki lokalny pomiar, nie deklaracja wzrostu FPS ani progu wydajności na innym sprzęcie. Zachowano liczbę draw calls i instancingu. Testy StaticMeshMerging i istniejące testy LOD przechodzą. Scena dwóch postaci przy tej samej kamerze i ruchu świateł ma około 0.460 ms Scene CPU / 6180 B na klatkę w bind pose oraz 0.506 ms / 7872 B z animacją. Rysuje około 14 draw calls, w tym 3 directional depth i 8 point depth; skinned instancing/merge są celowo wyłączone. Różnice liczby widocznych casterów wynikają z aktualnej pozy i cullingu.

## Ograniczenia pierwszej wersji

Pełny niezależny przegląd zakresu `f3ae24c5..35e92b55` został ukończony przez nowego recenzenta po wcześniejszym przerwaniu przez limit usługi. Zgłosił jeden błąd krytyczny, 14 ważnych i cztery drobne uwagi. Krytyczne i ważne ustalenia sprawdzono i poprawiono w jednym przebiegu po review. Poprawek nie przedstawiamy jako ponownie zatwierdzonych przez niezależnego recenzenta; ich dowodem są regresje oraz poniższe przebiegi.

| Ustalenie | Poprawka i pokrycie |
|---|---|
| C1 — spóźnione przypisanie modelu do innej sceny o tych samych ID | Snapshot sceny, projektu, encji, komponentów i całego zaznaczenia; anulowanie przed uploadem GPU i przed zmianą historii; dodatkowa kontrola tożsamości w reimporcie |
| I1 — jedna geometria używana z różnymi skinami lub sztywno | Oddzielne definicje mesh dla każdej pary mesh/skin przed importem Assimp; regresje GLB i glTF z dwoma szkieletami i sztywnym użyciem, bez modyfikowania źródła |
| I2 — zerowa skala i shear w bind transform | Zerowa skala TRS jest obsługiwana; shear odrzucany przy walidacji assetu, przed utworzeniem pozy i cookowaniem |
| I3 — nieaktualny cache po zmianie zewnętrznego `.bin` | Hash glTF obejmuje lokalne bufory; reload i pakowanie sprawdzają te same zależności, także przy zachowaniu timestampów; brak bufora blokuje przygotowanie |
| I4 — utrata wielu celów przy zimnym ładowaniu / brak ostrzeżenia | Niezmienny zestaw celów gestu, potwierdzenie usunięcia poddrzew, jedna operacja historii z walidacją wszystkich celów i odwróceniem zmian; zwykłe statyczne przypisanie wielu modeli zachowuje dzieci |
| I5 — Redo odłącza komponenty używane przez późniejsze komendy | Zachowane oryginalne i docelowe obiekty reprezentacji; regresja Reimport → Clear → Undo ×2 → Redo ×2 |
| I6 — zapis bez metadanych lub z metadanymi poprzedniego modelu | Zapis wymaga metadanych dokładnie bieżącego powiązania; stary plik pozostaje nietknięty po odmowie |
| I7 — brudny dokument i oczekujące akcje po zmianie projektu | Zamknięcie usuwa oczekujące akcje i zawiesza dokument; bez rozwiązywania jego modelu w nowym projekcie; zapis dotyczy oryginalnego pliku i oryginalnego zweryfikowanego powiązania |
| I8 — nakładające się strzałki OR | Oddzielne krzywe równoległych przejść, test wyboru każdej krawędzi przez ścieżkę hit-testu używaną przez canvas |
| I9 — mieszanie do stanu z tempem zero nie kończy się | Zegar mieszania niezależny od tempa klipu, pauza nadal zamraża całą instancję |
| I10 — błędny kontroler odczytywany i rzucający wyjątek w każdym ticku | Cache błędu według tożsamości/configu/generacji modelu i stempla pliku; ponowna próba po zmianie, test naprawy kontrolera; poprawna instancja zachowuje szybki odczyt bez dostępu do pliku |
| I11 — przeładowanie usuwa polecenia już wysłane w tej klatce | Wymiana runtime tego samego komponentu zachowuje jego kolejkę; regresja Pause wysłanej przed zmianą generacji |
| I12 — podgląd ignoruje reimport wykonany przez innego właściciela | Obserwacja generacji cache przed podglądem; wspólna podmiana modelu i listy klipów, bezpieczne wycofanie podglądu po usunięciu szkieletu i powrót po jego przywróceniu |
| I13 — brak API nazwanego stanu | Kolejkowane `TransitionToState(name, fadeSeconds)` utrzymuje tryb kontrolera i jego wyjścia; walidacja nazwy i czasu, test polecenia przed załadowaniem i późniejszego triggera |
| I14 — ujemne/NaN wagi cicho odfiltrowywane | Walidacja surowych accessorów glTF przed filtrowaniem Assimp oraz natywnych wag kości i redukcji; zerowe wagi nadal oznaczają geometrię sztywną |

Końcowy przebieg po poprawkach: build Release bez błędów; Engine 900/900 (kolekcje szeregowo), Editor 187/187, ECS 54/54, Graphics 47/47 bez pominięć, SelfCheck i staging IslandDash przechodzą. Ponowiono natywny odbiór: source-free runtime 500 klatek i Editor 730 klatek, oba `Failed: false`, z przeładowaniem modelu i zamknięciem projektu. Artefakty są w `followup-runtime/`, `followup-editor/`, `run-followup/`; logi testów `followup-*.log` w archiwum `execution-record-followup/` wskazanego wyżej katalogu dowodów. Pierwszy start harnessu Editor z katalogu repozytorium nie znalazł względnego zasobu `Resources/Icons/Hierarchy/Node.png`; uruchomienie z katalogu zbudowanej aplikacji przeszło. Nie zaliczono nieudanego startu jako odbioru.

Cztery drobne uwagi odłożono zgodnie z przebiegiem wykonywania planu:

- Inspector triggera nadal oferuje `IsNotSet`, które walidator odrzuca; należy wybrać `IsSet`.
- W dropdownach klipów anonimowe/powtarzające się nazwy nie mają jeszcze osobnych ImGui ID i czytelnych etykiet; listę grafu można przeciągać, a w stanie wpisać dokładny ID klipu.
- Graf nadal serializuje i waliduje dokument częściej niż wymaga zmiana rewizji; optymalizacja pozostaje osobnym zadaniem.
- Skinned normal mapping nie zachowuje znaku tangent frame na lustrzanych UV/odbiciach. To ograniczona wada oświetlenia materiału; nie zmienia pozy, kości ani sterowania animacją. Zachowano ocenę minor z review, a taki materiał wymaga osobnej poprawki i odbioru GPU.

Nie rozszerzano zatwierdzonego zakresu o IK, retargeting, root-motion physics, blend trees, skinned instancing/LOD, edycję klatek ani nieliniową interpolację. Wyniki programowego odbioru Windows nie dowodzą ręcznego przeklikania wszystkich gestów ani działania macOS.

Jeden płaski graf i jedna warstwa; klipy wyłącznie z przypisanego modelu. Nie ma IK, retargetingu, root motion sterującego encją, morph targets, blend trees, Any State ani importu STEP/CUBICSPLINE. Ujemne tempo jest błędem; tempo zero nie zastępuje pauzy grafu. Przejścia automatyczne nie nakładają się na trwające mieszanie. Animator odrzucony przez błędną konfigurację pokazuje błąd, a renderer używa bind pose zgodnej generacji modelu. Sprawdzenie macOS jest odłożone decyzją użytkownika i wymaga osobnego hosta.
