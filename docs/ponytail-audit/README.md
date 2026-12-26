# Ponytail audit — prompty napraw

Jeden plik na finding z audytu over-engineering. Każdy plik zawiera prompt do wklejenia agentowi, który ma zrobić **tylko ten** fix.

Kolejność jak w audycie: największy cut pierwszy.

| # | Plik | Finding |
|---|------|---------|
| 01 | [01-delete-audioutils.md](01-delete-audioutils.md) | Usuń martwe `AudioUtils` i testy |
| 02 | [02-shrink-openal-efx.md](02-shrink-openal-efx.md) | Wspólny helper EFX zamiast kopii |
| 03 | [03-delete-camera-controller-scripts.md](03-delete-camera-controller-scripts.md) | Usuń nieużywane `CameraController` |
| 04 | [04-stdlib-mathhelpers.md](04-stdlib-mathhelpers.md) | `System.Numerics` zamiast ręcznego math |
| 05 | [05-yagni-buffer-factories.md](05-yagni-buffer-factories.md) | Usuń pass-through factory buforów |
| 06 | [06-yagni-renderer-api-config.md](06-yagni-renderer-api-config.md) | Usuń warstwę `ApiType` / config renderera |
| 07 | [07-yagni-physics-backend-config.md](07-yagni-physics-backend-config.md) | Usuń warstwę backendu fizyki |
| 08 | [08-shrink-openal-msbuild.md](08-shrink-openal-msbuild.md) | Wspólny `.props` kopiowania OpenAL |
| 09 | [09-shrink-benchmark-folder-picker.md](09-shrink-benchmark-folder-picker.md) | Benchmark używa pickera z Editora |
| 10 | [10-delete-lighting-showcase-hdr.md](10-delete-lighting-showcase-hdr.md) | Usuń nieużywany `sky.hdr` |
| 11 | [11-shrink-drawquad-overloads.md](11-shrink-drawquad-overloads.md) | Zetnij nieużywane `DrawQuad` |
| 12 | [12-delete-unused-packages.md](12-delete-unused-packages.md) | Usuń martwe paczki NuGet |
| 13 | [13-delete-vector2int.md](13-delete-vector2int.md) | Usuń `Vector2Int` |
| 14 | [14-shrink-vector-converters.md](14-shrink-vector-converters.md) | Jeden konwerter JSON wektorów |
| 15 | [15-shrink-field-editors.md](15-shrink-field-editors.md) | Field editory jako lambdy |
| 16 | [16-delete-rendering-exception.md](16-delete-rendering-exception.md) | Usuń `RenderingException` |
| 17 | [17-yagni-audio-loader-registry.md](17-yagni-audio-loader-registry.md) | Stała tablica loaderów audio |
| 18 | [18-yagni-box2d-gamescriptsdk.md](18-yagni-box2d-gamescriptsdk.md) | Nie wystawiaj Box2D skryptom gier |
| 19 | [19-delete-noop-audio-effect-factory.md](19-delete-noop-audio-effect-factory.md) | Usuń `NoOpAudioEffectFactory` |
| 20 | [20-yagni-iapplication.md](20-yagni-iapplication.md) | Usuń `IApplication` |
| 21 | [21-yagni-ipropertiespanel.md](21-yagni-ipropertiespanel.md) | Usuń `IPropertiesPanel` |
| 22 | [22-shrink-texture2d.md](22-shrink-texture2d.md) | `Texture2D` → `Texture` |
| 23 | [23-shrink-framebuffer-abstract.md](23-shrink-framebuffer-abstract.md) | `OpenGLFrameBuffer` bez abstrakcji |
| 24 | [24-shrink-serializer-options.md](24-shrink-serializer-options.md) | Rejestruj `JsonSerializerOptions` |
| 25 | [25-native-osinfo.md](25-native-osinfo.md) | `OperatingSystem` zamiast `OSInfo` |
| 26 | [26-shrink-world-delta-to-local.md](26-shrink-world-delta-to-local.md) | Wspólny `WorldDeltaToLocal` |
| 27 | [27-yagni-gameioc-scoped.md](27-yagni-gameioc-scoped.md) | Usuń `GameIocLifetime.Scoped` |
| 28 | [28-delete-small-leftovers.md](28-delete-small-leftovers.md) | `CheckErrorAlways`, OpenTK, Platformer |
| 29 | [29-yagni-win-x86-rid.md](29-yagni-win-x86-rid.md) | Usuń RID `win-x86` |
| 30 | [30-shrink-icontentscaleprovider.md](30-shrink-icontentscaleprovider.md) | `IGameWindow` zamiast `IContentScaleProvider` |
| 31 | [31-shrink-serializable-exceptions.md](31-shrink-serializable-exceptions.md) | Zwykły `Exception` bez serializacji |

Ten PR dodaje tylko prompty. Nie implementuje findingów.
