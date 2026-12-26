# Ponytail audit — prompty do fixów

Jeden plik na finding z audytu over-engineeringu na `perf-impr`.
Każdy plik zawiera opis findingu i prompt do wklejenia agentowi, który ma zrobić **tylko ten** fix.

Kolejność = ranking audytu (największy cut pierwszy). Fixy są niezależne, z wyjątkami:

- `07` (OpenAL props) i `01` (Sandbox): jeśli Sandbox już usunięty, pomiń jego csproj.
- `08` (duplikat pickera) przed albo razem z `15` (FolderBrowserEx); po `08` zmieniaj jedną implementację.
- `05` i `10` aktualizują te same docs DI/physics — nie łącz ich w jeden PR, chyba że świadomie.

## Pliki

- [01. Usuń nieużywany host Sandbox](01-delete-sandbox-host.md) — `delete`
- [02. Usuń nieużywane API TableDrawer](02-delete-unused-tabledrawer-apis.md) — `delete`
- [03. Usuń nieużywany TreeDrawer](03-delete-treedrawer.md) — `delete`
- [04. Zwiń 8 mikroklas IFieldEditor](04-shrink-field-editors.md) — `shrink`
- [05. Usuń konfigurację i fabryki pod jeden backend Silk.NET](05-yagni-renderer-api-config-factories.md) — `yagni`
- [06. Usuń nieużywane metody ButtonDrawer](06-delete-unused-button-drawer-apis.md) — `delete`
- [07. Scal zduplikowane targety kopiowania OpenAL](07-shrink-openal-msbuild-copy.md) — `shrink`
- [08. Usuń zduplikowany folder picker Benchmark](08-shrink-benchmark-folder-picker.md) — `shrink`
- [09. Usuń nieużywany RenderConfirmationModal](09-delete-render-confirmation-modal.md) — `delete`
- [10. Usuń konfigurację backendu fizyki przy jednym Box2D](10-yagni-physics-backend-config.md) — `yagni`
- [11. Usuń proxy AudioPlaybackService](11-shrink-audio-playback-service.md) — `shrink`
- [12. Usuń nieużywany pakiet CSharpFunctionalExtensions](12-delete-csharpfunctionalextensions.md) — `delete`
- [13. Usuń nieużywane pakiety Silk.NET OpenAL Extensions](13-delete-openal-extensions-packages.md) — `delete`
- [14. Zamień ZLinq na System.Linq](14-stdlib-zlinq.md) — `stdlib`
- [15. Zamień FolderBrowserEx na WinForms FolderBrowserDialog](15-native-folderbrowserex.md) — `native`
- [16. Usuń nieużywany StbImageSharp z Editora](16-delete-editor-stbimagesharp.md) — `delete`
- [17. Usuń nieużywany Bogus z ECS.Tests](17-delete-ecs-tests-bogus.md) — `delete`
- [18. Usuń zdublowany MeshOptimizer z Engine.Tests](18-delete-engine-tests-meshoptimizer-ref.md) — `delete`
- [19. Scal zduplikowaną listę wbudowanych komponentów](19-shrink-builtin-component-catalog.md) — `shrink`
- [20. Usuń IContentScaleProvider](20-yagni-content-scale-provider.md) — `yagni`
- [21. Usuń property bag ViewportComponents](21-yagni-viewport-components.md) — `yagni`
- [22. Usuń nieużywany IPropertiesPanel](22-delete-iproperties-panel.md) — `delete`
- [23. Usuń nieużywany NoOpAudioEffectFactory](23-delete-noop-audio-effect-factory.md) — `delete`
- [24. Przestań wciskać Box2D do GameScriptSdk i szablonów gier](24-yagni-gamescriptsdk-box2d.md) — `yagni`
- [25. Usuń martwy Compile Remove OpenTK](25-delete-opentk-compile-remove.md) — `delete`
- [26. Usuń nieużywany TextDrawer.DrawSuccessText](26-delete-drawsuccesstext.md) — `delete`

Te pliki są instrukcją do kolejnych fixów. Kod silnika w tym PR zostaje bez zmian.
