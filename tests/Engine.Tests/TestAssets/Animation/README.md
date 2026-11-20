# Linear skin fixture

Self-authored; dedicated to the public domain under CC0-1.0.
Two weighted joints, a translated helper parent, a rigid accessory and one one-second
linear translation of bone0 by +1 X. No textures or external licensed assets.

Regenerate GLB/glTF/bin with `python generate-fixture.py`.
Regenerate FBX using Blender 5.1:
`blender --background --python generate-fixture.py -- --fbx`.
The FBX exporter bakes to 24 fps; its armature wrapper can differ while the motion
and the two weighted joints remain the same. Import tests compare the contract.
