# Component Inspector

Reference for every component available in the engine.

## Overview

The **Properties** panel lists components on the **current selection** (one or many entities). Use **Search** at the top to filter fields by name across the selection.

- **Add Component** — dropdown of built-in types plus **Game Component** for scripted types.
- **Remove** — **"-"** on a component header (single selection only; hidden during multi-select).
- **Save as Prefab** — top of the panel when one entity is selected.

When **nothing** is selected, Properties is empty. Scene **background color** is under **Scene → Settings**. Project window/title/startup scene/FPS live in **Project → Settings** (`game.config.json`).

**Multi-select:** Shift/Ctrl in the hierarchy. Properties shows *Multiple selection (N)*, shared name edit, and components/fields that support bulk edit. Script (`IGameComponent`) blocks appear only if **every** selected entity has that component type.

---

## TransformComponent

Stores the **local** position, rotation, and scale of an entity (relative to parent, or world if root). World matrices are updated by the hierarchy system.

| Property | Type | Default | Description |
|---|---|---|---|
| `Translation` | Vector3 | (0, 0, 0) | Local position |
| `Rotation` | Vector3 | (0, 0, 0) | Euler angles stored in **radians**; the editor displays and edits **degrees** (X = pitch, Y = yaw, Z = roll) |
| `Scale` | Vector3 | (1, 1, 1) | Size multiplier per axis |
| `Visible` | bool | true | Local render visibility; cascades to `EffectiveVisible` for descendants |

> **Rotation in the editor is shown in degrees.** Values are converted to radians internally when saved to the component.

---

## SpriteRendererComponent

Renders a 2D textured quad at the entity's transform. The quad is colored by the tint and optionally textured.

| Property | Type | Default | Description |
|---|---|---|---|
| `Color` | Vector4 (RGBA) | (1, 1, 1, 1) | Tint color applied to the sprite. White means no tint. |
| `TexturePath` | string | — | Path to the texture file. Drag from the Content Browser to assign. |
| `TilingFactor` | float | 1.0 | How many times the texture repeats across the quad. |

**When to use:** Any 2D visual — characters, backgrounds, props, UI elements. For sprite sheets, use SubTextureRendererComponent instead.

---

## SubTextureRendererComponent

Renders a rectangular region of a texture atlas (sprite sheet) rather than the whole texture. The region is defined by a grid-cell coordinate system.

| Property | Type | Default | Description |
|---|---|---|---|
| `TexturePath` | string | — | Path to the atlas texture file. |
| `Coords` | Vector2 | (0, 0) | Grid-cell coordinates of the desired sprite within the atlas. |
| `CellSize` | Vector2 | (16, 16) | Pixel dimensions of each cell in the atlas. |
| `SpriteSize` | Vector2 | (1, 1) | Size of the sprite in cells. Use (2, 2) for a sprite that spans four cells. |

**When to use:** Sprite sheets where multiple frames are packed into a single texture. Update `Coords` from scripts to switch frames manually.

---

## CameraComponent

Defines a viewpoint for rendering the scene. The scene is rendered from the camera marked as Primary.

| Property | Type | Default | Description |
|---|---|---|---|
| `Primary` | bool | false | Designates this as the active game camera. Only one camera should be Primary at a time. |
| `FixedAspectRatio` | bool | false | When enabled, the camera maintains its aspect ratio regardless of viewport size. |
| `ProjectionType` | enum | Orthographic | `Orthographic` for 2D; `Perspective` for 3D models. |

**Orthographic** (default):

| Property | Default | Description |
|---|---|---|
| `OrthographicSize` | 10.0 | Half-height of the view volume. Smaller values zoom in. |
| `OrthographicNear` | -1.0 | Near clip plane. |
| `OrthographicFar` | 1.0 | Far clip plane. |

**Perspective:**

| Property | Default | Description |
|---|---|---|
| `PerspectiveFOV` | 45° | Vertical field of view (stored as radians). |
| `PerspectiveNear` | 0.01 | Near clip plane. |
| `PerspectiveFar` | 1000.0 | Far clip plane. |

**When to use:** Every scene must have at least one entity with a CameraComponent where `Primary` is true, or nothing will render. Use perspective for 3D meshes.

See also: [Cameras and Rendering](../concepts/cameras-and-rendering.md)

---

## ModelRendererComponent

Draws either a unit cube or a static imported 3D model at the entity's transform.

| Property | Type | Default | Description |
|---|---|---|---|
| `Color` | Vector4 (RGBA) | (1, 1, 1, 1) | Tint. White means no tint. |
| `ModelPath` | string | — | `.glb`, `.gltf`, or `.fbx`. Drag from Content Browser, viewport, or asset picker. Empty → cube. First assign on an entity can **import a full hierarchy** (see [Content Browser](content-browser.md)). |
| `TexturePath` | string | — | Cube albedo only (ignored when `ModelPath` is set). |
| `TilingFactor` | float | 1.0 | Cube texture repeat (ignored for imported models). |
| `Metallic` | float | 0 | 0 dielectric, 1 metal. Clamped 0–1. Always used for **unit cubes**. On imported meshes, textures drive shading; these factors tint unless seeded from the asset (below). |
| `Roughness` | float | 0.5 | 0 mirror, 1 fully matte. Same rules as Metallic. |
| `AO` | float | 1 | Ambient occlusion factor (not copied from import; editor value always used). |
| `MeshIndex` | int? | — | When set, draw only that imported submesh index. |
| `SuppressDraw` | bool | false | Skip drawing this renderer (children may still draw unpacked meshes). |
| `Pivot` | Vector3 | (0,0,0) | Set by hierarchy import so the entity origin sits on the geometry; usually not edited manually. |
| `FactorsSeeded` | bool | false | Internal: import copied metallic/roughness once; stops a later draw from overwriting inspector edits. |
| `VisibilityZoneEntityId` | int | -1 | Optional zone entity id; when set, draws only while the camera is inside that zone. |

Imported models use Cook-Torrance (albedo, normal, metallic-roughness, occlusion maps). For an unpacked submesh still at defaults (metallic 0, roughness 0.5), the **first draw** copies metallic and roughness from that submesh. Skinning, animation clips, and image-based lighting are not supported.

**When to use:** 3D props and environments. Pair with a perspective primary camera and optional `AmbientLightComponent` / `DirectionalLightComponent`.

See also: [Cameras and Rendering](../concepts/cameras-and-rendering.md)

---

## AmbientLightComponent

Scene-wide ambient term for 3D shading. The render pass uses the **first** ambient light in the scene.

| Property | Type | Default | Description |
|---|---|---|---|
| `Color` | Vector4 | (1, 1, 1, 1) | Ambient color (RGB). |
| `Strength` | float | 0.1 | Scale. If no ambient component exists, the pipeline uses white at 0.1. |

**When to use:** One per 3D scene. 2D sprites ignore this.

---

## DirectionalLightComponent

Scene-wide directional light for 3D diffuse/specular. The render pass uses the **first** directional light in the scene.

| Property | Type | Default | Description |
|---|---|---|---|
| `Direction` | Vector3 | (0, -1, 0) | Light direction (normalized at draw). |
| `Color` | Vector4 | (1, 1, 1, 1) | Light color (RGB). If none exists, directional contribution is black. |
| `Intensity` | float | 1 | Scales the directional contribution. |

**When to use:** One “sun” per 3D scene.

---

## PointLightComponent

Local point light for 3D shading (up to eight per scene). Position comes from the entity transform (plus optional offset).

| Property | Type | Default | Description |
|---|---|---|---|
| `Color` | Vector4 | (1, 1, 1, 1) | Light color (RGB). |
| `Intensity` | float | 1 | Brightness scale. |
| `Range` | float | 10 | Falloff distance (≤ 0 skipped). |
| `CastsShadow` | bool | false | Enable point-light cubemap shadows. |
| `ApplyOffset` | bool | false | When true, add `Offset` to the world position. |
| `Offset` | Vector3 | (0, 0, 0) | Local offset applied when `ApplyOffset` is set. |

**When to use:** Lamps, torches, localized fills. Pair with a transform.

---

## VisibilityZoneComponent

Local AABB used for zone-based 3D visibility. Place on a zone entity; reference it from `ModelRendererComponent.VisibilityZoneEntityId`.

| Property | Type | Default | Description |
|---|---|---|---|
| `Min` | Vector3 | (-0.5, -0.5, -0.5) | Local AABB minimum |
| `Max` | Vector3 | (0.5, 0.5, 0.5) | Local AABB maximum |

**When to use:** Interior rooms / portals so meshes only draw while the camera is inside the zone.

---

## RigidBody2DComponent

Registers the entity with the 2D physics simulation. The physics system reads this component each frame to apply forces, velocity, and collision response.

| Property | Type | Default | Description |
|---|---|---|---|
| `BodyType` | enum | Static | Controls how physics acts on the body (see below). |
| `FixedRotation` | bool | false | When enabled, physics cannot rotate this entity. Useful for top-down characters. |
| `GravityScale` | float | 1.0 | Scales gravity for this body (1.0 = default). |
| `IsBullet` | bool | false | Continuous collision detection (helps fast movers). |
| `Velocity` | Vector2 | (0, 0) | Linear velocity; written to the physics body each step for Dynamic/Kinematic bodies. |

**BodyType values:**

| Value | Behavior |
|---|---|
| `Static` | Does not move. Use for walls, floors, and terrain. |
| `Dynamic` | Fully simulated — responds to gravity, forces, and collisions. Use for players and projectiles. |
| `Kinematic` | Moved by code only; not affected by gravity or forces. Use for moving platforms and scripted objects. |

**When to use:** Any entity that needs to participate in physics. Pair with exactly one 2D collider (`BoxCollider2DComponent`, `CircleCollider2DComponent`, or `EdgeCollider2DComponent`).

See also: [Physics Scripting](../scripting/physics.md)

---

## BoxCollider2DComponent

Defines a rectangular collision shape for the entity. Works in conjunction with RigidBody2DComponent to produce physical interactions.

| Property | Type | Default | Description |
|---|---|---|---|
| `Size` | Vector2 | (0.5, 0.5) | Half-extents of the box (width and height). |
| `Offset` | Vector2 | (0, 0) | Offset of the collider center relative to the entity's Transform position. |
| `Density` | float | 1.0 | Mass per unit area. Higher density produces a heavier body. |
| `Friction` | float | 0.5 | Surface friction coefficient. 0.0 is frictionless (ice); 1.0 is high friction (rubber). |
| `Restitution` | float | 0.7 | Bounciness. 0.0 = no bounce; 1.0 = perfectly elastic. |
| `RestitutionThreshold` | float | 0.5 | Minimum collision velocity required for bouncing to occur. |
| `IsTrigger` | bool | false | When true, the collider detects overlaps but does not produce physical collision response. |

**When to use:** Pair with RigidBody2DComponent on every entity that needs physical collision. Enable collider visualization in Debug Settings to see box bounds in the viewport. Use `IsTrigger` for pick-ups, zones, and sensors that should detect presence without blocking movement.

---

## CircleCollider2DComponent

Circular collision shape. Same material fields as the box collider (`Density`, `Friction`, `Restitution`, `IsTrigger`).

| Property | Type | Default | Description |
|---|---|---|---|
| `Radius` | float | 0.5 | Circle radius in world units |
| `Offset` | Vector2 | (0, 0) | Offset from the entity transform |

**When to use:** Balls, wheels, round characters, or trigger discs. Pair with `RigidBody2DComponent`.

---

## EdgeCollider2DComponent

Open polyline collider (chain of segments). Requires at least two points.

| Property | Type | Default | Description |
|---|---|---|---|
| `Points` | list of Vector2 | (-0.5, 0) → (0.5, 0) | Vertices in local space; consecutive pairs form segments |
| `Density` | float | 1.0 | Mass per unit length (when used with a dynamic body) |
| `Friction` | float | 0.5 | Surface friction |
| `Restitution` | float | 0.7 | Bounciness |
| `IsTrigger` | bool | false | Overlap-only sensor |

**When to use:** Ground segments, one-way platforms, slopes. Often paired with a **Static** `RigidBody2DComponent`.

See also: [Physics Scripting](../scripting/physics.md)

---

## AudioSourceComponent

Emits audio from the entity's world position. Supports both non-positional and spatial audio with distance-based attenuation.

| Property | Type | Default | Description |
|---|---|---|---|
| `AudioClipPath` | string | — | Path to the audio file. WAV and OGG formats are supported. |
| `Volume` | float | 1.0 | Playback volume from 0.0 (silent) to 1.0 (full). |
| `Pitch` | float | 1.0 | Playback speed and pitch multiplier. 0.5 = half speed; 2.0 = double speed. |
| `Loop` | bool | false | Restart playback automatically when the clip finishes. |
| `PlayOnAwake` | bool | false | Begin playback automatically when the scene starts. |
| `Is3D` | bool | true | Enable spatial audio. When false, the sound plays at a fixed volume regardless of listener position. |
| `MinDistance` | float | 1.0 | Distance from the source at which audio is heard at full volume. |
| `MaxDistance` | float | 100.0 | Distance beyond which the audio is silent. |
| `Effects` | list | — | Audio effects applied to this source (see below). |

**Audio effects** — each entry in the `Effects` list represents one effect:

| Effect Type | Description |
|---|---|
| `Reverb` | Adds room reverberation. |
| `LowPass` | Attenuates high frequencies, producing a muffled sound. |
| `Echo` | Produces a repeating delay. |

Each effect has an `Enabled` toggle and an `Amount` slider (default 0.5).

**Note:** Use `PlayOnAwake` and `Loop` for declarative playback. The inspector also provides a **Play** button to preview the clip in the editor.

**When to use:** Sound effects, music, ambient audio, and positional sounds. Disable `Is3D` for UI sounds and background music that should not attenuate with distance.

---

## AudioListenerComponent

Acts as the ears of the scene for spatial audio. The audio system calculates volume and panning relative to the active listener's world position.

| Property | Type | Default | Description |
|---|---|---|---|
| `IsActive` | bool | true | Designates this as the active listener. Only one listener should be active per scene. |

**When to use:** Attach to the primary camera entity so the player hears audio from their viewpoint. If no listener is present, spatial audio will not function correctly.

---

## Entity Name (Hierarchy)

The Scene Hierarchy panel shows each entity's **name** in a field labeled **Tag**. This edits `entity.Name` for identification in the hierarchy and in scripts (`other.Name`, `context.GetByName(...)`). It is not a separate `TagComponent` in the Add Component menu.

`TagComponent` exists in the engine codebase but is not exposed in the editor or serialized in scene files today.

---

## Game Components (`IGameComponent`)

Custom serializable data components created from **Add Component → Game Component** (or the Content Browser **Add Component** action on the `scripts` folder). Fields on these types are saved in scene/prefab JSON and edited in the Properties panel.

See [Scripting Tiers](../scripting/scripting-tiers.md) for when to use game components vs `IGameSystem`.

## Animacja szkieletowa

`AnimatorComponent` współpracuje z Modelem Rendererem na tej samej encji. Ustaw kontroler `.animcontroller` przez picker/drag-drop albo wybierz klip startowy z modelu. Autoodtwarzanie, pętla i tempo są konfiguracją; bieżące stany, czas i mieszanie są tylko danymi runtime. W Play pola konfiguracji są zablokowane, a Inspector pokazuje stan wybranej postaci oraz błąd niezgodnego modelu lub brakującego klipu. Stary MeshIndex/Pivot wymaga jawnego **Reimportuj jako model animowany...** z pełnym Undo poddrzewa.

Pełny przepływ: [animacja i graf kontrolera](../../animation/SKELETAL_ANIMATION_ACCEPTANCE.md).
