# Ponytail audit — fix prompts

One file per over-engineering finding. Each file contains a prompt to paste to an agent that should implement **only that** fix.

Order matches the audit: largest cut first.

| # | File | Finding |
|---|------|---------|
| 01 | [01-delete-audioutils.md](01-delete-audioutils.md) | Delete dead `AudioUtils` and its tests |
| 02 | [02-shrink-openal-efx.md](02-shrink-openal-efx.md) | Shared EFX helper instead of copies |
| 03 | [03-delete-camera-controller-scripts.md](03-delete-camera-controller-scripts.md) | Delete unused `CameraController` scripts |
| 04 | [04-stdlib-mathhelpers.md](04-stdlib-mathhelpers.md) | `System.Numerics` instead of hand-rolled math |
| 05 | [05-yagni-buffer-factories.md](05-yagni-buffer-factories.md) | Remove pass-through buffer factories |
| 06 | [06-yagni-renderer-api-config.md](06-yagni-renderer-api-config.md) | Remove the `ApiType` / renderer config layer |
| 07 | [07-yagni-physics-backend-config.md](07-yagni-physics-backend-config.md) | Remove the physics backend config layer |
| 08 | [08-shrink-openal-msbuild.md](08-shrink-openal-msbuild.md) | Shared OpenAL copy `.props` |
| 09 | [09-shrink-benchmark-folder-picker.md](09-shrink-benchmark-folder-picker.md) | Benchmark reuses the Editor folder picker |
| 10 | [10-delete-lighting-showcase-hdr.md](10-delete-lighting-showcase-hdr.md) | Delete unused `sky.hdr` |
| 11 | [11-shrink-drawquad-overloads.md](11-shrink-drawquad-overloads.md) | Drop unused `DrawQuad` overloads |
| 12 | [12-delete-unused-packages.md](12-delete-unused-packages.md) | Remove unused NuGet packages |
| 13 | [13-delete-vector2int.md](13-delete-vector2int.md) | Delete `Vector2Int` |
| 14 | [14-shrink-vector-converters.md](14-shrink-vector-converters.md) | One JSON vector converter |
| 15 | [15-shrink-field-editors.md](15-shrink-field-editors.md) | Field editors as lambdas |
| 16 | [16-delete-rendering-exception.md](16-delete-rendering-exception.md) | Delete `RenderingException` |
| 17 | [17-yagni-audio-loader-registry.md](17-yagni-audio-loader-registry.md) | Fixed wav/ogg loader table |
| 18 | [18-yagni-box2d-gamescriptsdk.md](18-yagni-box2d-gamescriptsdk.md) | Stop exposing Box2D to game scripts |
| 19 | [19-delete-noop-audio-effect-factory.md](19-delete-noop-audio-effect-factory.md) | Delete `NoOpAudioEffectFactory` |
| 20 | [20-yagni-iapplication.md](20-yagni-iapplication.md) | Delete `IApplication` |
| 21 | [21-yagni-ipropertiespanel.md](21-yagni-ipropertiespanel.md) | Delete `IPropertiesPanel` |
| 22 | [22-shrink-texture2d.md](22-shrink-texture2d.md) | `Texture2D` → `Texture` |
| 23 | [23-shrink-framebuffer-abstract.md](23-shrink-framebuffer-abstract.md) | `OpenGLFrameBuffer` without the abstract base |
| 24 | [24-shrink-serializer-options.md](24-shrink-serializer-options.md) | Register `JsonSerializerOptions` |
| 25 | [25-native-osinfo.md](25-native-osinfo.md) | `OperatingSystem` instead of `OSInfo` |
| 26 | [26-shrink-world-delta-to-local.md](26-shrink-world-delta-to-local.md) | Shared `WorldDeltaToLocal` |
| 27 | [27-yagni-gameioc-scoped.md](27-yagni-gameioc-scoped.md) | Delete `GameIocLifetime.Scoped` |
| 28 | [28-delete-small-leftovers.md](28-delete-small-leftovers.md) | `CheckErrorAlways`, OpenTK, Platformer |
| 29 | [29-yagni-win-x86-rid.md](29-yagni-win-x86-rid.md) | Drop the `win-x86` RID |
| 30 | [30-shrink-icontentscaleprovider.md](30-shrink-icontentscaleprovider.md) | `IGameWindow` instead of `IContentScaleProvider` |
| 31 | [31-shrink-serializable-exceptions.md](31-shrink-serializable-exceptions.md) | Plain `Exception` without serialization |

This PR only adds the prompts. It does not implement the findings.
