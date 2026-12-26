# Ponytail audit — fix prompts

One file per over-engineering finding from the audit on `perf-impr`.
Each file describes the finding and includes a prompt to paste into an agent that should apply **only that** fix.

Order matches the audit ranking (largest cut first). Fixes are independent, with these exceptions:

- `07` (OpenAL props) and `01` (Sandbox): if Sandbox is already gone, skip its csproj.
- Do `08` (duplicate picker) before or together with `15` (FolderBrowserEx); after `08`, change the one shared implementation.
- `05` and `10` update the same DI/physics docs. Do not combine them into one PR unless you mean to.

## Files

- [01. Delete the unused Sandbox host](01-delete-sandbox-host.md) — `delete`
- [02. Delete unused TableDrawer APIs](02-delete-unused-tabledrawer-apis.md) — `delete`
- [03. Delete unused TreeDrawer](03-delete-treedrawer.md) — `delete`
- [04. Collapse the eight IFieldEditor micro-classes](04-shrink-field-editors.md) — `shrink`
- [05. Remove API config and factories for the single Silk.NET backend](05-yagni-renderer-api-config-factories.md) — `yagni`
- [06. Delete unused ButtonDrawer methods](06-delete-unused-button-drawer-apis.md) — `delete`
- [07. Deduplicate OpenAL copy targets](07-shrink-openal-msbuild-copy.md) — `shrink`
- [08. Remove the duplicated Benchmark folder picker](08-shrink-benchmark-folder-picker.md) — `shrink`
- [09. Delete unused RenderConfirmationModal](09-delete-render-confirmation-modal.md) — `delete`
- [10. Remove physics backend config for the single Box2D backend](10-yagni-physics-backend-config.md) — `yagni`
- [11. Remove the AudioPlaybackService proxy](11-shrink-audio-playback-service.md) — `shrink`
- [12. Delete the unused CSharpFunctionalExtensions package](12-delete-csharpfunctionalextensions.md) — `delete`
- [13. Delete unused Silk.NET OpenAL Extensions packages](13-delete-openal-extensions-packages.md) — `delete`
- [14. Replace ZLinq with System.Linq](14-stdlib-zlinq.md) — `stdlib`
- [15. Replace FolderBrowserEx with WinForms FolderBrowserDialog](15-native-folderbrowserex.md) — `native`
- [16. Delete unused StbImageSharp from Editor](16-delete-editor-stbimagesharp.md) — `delete`
- [17. Delete unused Bogus from ECS.Tests](17-delete-ecs-tests-bogus.md) — `delete`
- [18. Delete the duplicate MeshOptimizer reference from Engine.Tests](18-delete-engine-tests-meshoptimizer-ref.md) — `delete`
- [19. Merge the duplicated built-in component list](19-shrink-builtin-component-catalog.md) — `shrink`
- [20. Remove IContentScaleProvider](20-yagni-content-scale-provider.md) — `yagni`
- [21. Remove the ViewportComponents property bag](21-yagni-viewport-components.md) — `yagni`
- [22. Delete unused IPropertiesPanel](22-delete-iproperties-panel.md) — `delete`
- [23. Delete unused NoOpAudioEffectFactory](23-delete-noop-audio-effect-factory.md) — `delete`
- [24. Stop shipping Box2D on the GameScriptSdk and game templates](24-yagni-gamescriptsdk-box2d.md) — `yagni`
- [25. Delete the dead OpenTK Compile Remove](25-delete-opentk-compile-remove.md) — `delete`
- [26. Delete unused TextDrawer.DrawSuccessText](26-delete-drawsuccesstext.md) — `delete`

These files are instructions for later fixes. Engine code in this PR stays unchanged.
