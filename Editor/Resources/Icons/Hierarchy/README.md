# Scene Hierarchy icons

Source: [Godot Engine 4.5 stable editor icons](https://github.com/godotengine/godot/tree/4.5-stable/editor/icons).
Copyright Godot Engine contributors; distributed under the MIT license in [LICENSE.txt](LICENSE.txt).

The SVG files are unmodified upstream originals. The transparent 32 × 32 PNGs were
rasterized with `@resvg/resvg-js` (fit-to-width 32) for the editor's existing texture
loader. They display at the current text-line height, immediately before entity names.
Both formats are bundled locally; no runtime download or SVG dependency is required.

Camera, light, renderer, audio, physics and visibility components determine the icon,
in that order. Entities with only a transform use Node3D; other empty entities use Node.
Supporting components do not override a camera, light or renderer icon.

GuiVisibilityVisible and GuiVisibilityHidden are used by the hierarchy visibility
button. Ruler is used by the viewport toolbar's measurement tool.
