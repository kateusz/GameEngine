"""Self-authored CC0 fixture. Run with Python, then Blender --background --python this.py -- --fbx."""
import json, struct, pathlib, sys
root = pathlib.Path(__file__).resolve().parent
if '--fbx' in sys.argv:
    import bpy
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    bpy.context.scene.render.fps = 24
    bpy.ops.import_scene.gltf(filepath=str(root / 'two-bones.glb'))
    bpy.context.scene.frame_start = 0
    bpy.context.scene.frame_end = 24
    bpy.ops.object.select_all(action='DESELECT')
    for obj in bpy.context.scene.objects:
        obj.select_set(obj.type in {'ARMATURE', 'EMPTY'} or obj.name in {'skinMesh', 'rigidAccessory'})
    bpy.ops.export_scene.fbx(filepath=str(root / 'two-bones.fbx'), bake_anim_use_all_actions=False,
        bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0.0, add_leaf_bones=False,
        axis_forward='-Z', axis_up='Y', use_selection=True)
    sys.exit(0)
binary = bytearray()
views, accessors = [], []
def data(fmt, rows, kind, component, minimum=None, maximum=None):
    while len(binary) % 4: binary.append(0)
    start = len(binary)
    for row in rows: binary.extend(struct.pack('<' + fmt, *(row if isinstance(row, (list, tuple)) else [row])))
    views.append({'buffer':0, 'byteOffset':start, 'byteLength':len(binary)-start})
    accessor = {'bufferView':len(views)-1, 'componentType':component, 'count':len(rows), 'type':kind}
    if minimum is not None: accessor['min'] = minimum
    if maximum is not None: accessor['max'] = maximum
    accessors.append(accessor)
    return len(accessors)-1
pos = data('3f', [(0,0,0),(1,0,0),(0,1,0)], 'VEC3',5126,[0,0,0],[1,1,0])
norm = data('3f', [(0,0,1)]*3,'VEC3',5126)
joints = data('4H', [(0,0,0,0),(0,0,0,0),(1,0,0,0)],'VEC4',5123)
weights = data('4f', [(1,0,0,0)]*3,'VEC4',5126)
indices = data('H',[0,1,2],'SCALAR',5123)
identity = [1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1]
offset = identity.copy(); offset[13] = -1
binds = data('16f',[identity,offset],'MAT4',5126)
times = data('f',[0,1],'SCALAR',5126,[0],[1])
values = data('3f',[(0,0,0),(1,0,0)],'VEC3',5126)
doc = {'asset':{'version':'2.0','generator':'GameEngine self-authored animation fixture'},
 'scene':0,'scenes':[{'nodes':[0]}],
 'nodes':[{'name':'helper','translation':[2,0,0],'children':[1,3,4]},
          {'name':'bone0','children':[2]}, {'name':'bone1','translation':[0,1,0]},
          {'name':'skinMesh','mesh':0,'skin':0}, {'name':'rigidAccessory','mesh':1,'translation':[0,0,1]}],
 'meshes':[{'name':'skinMesh','primitives':[{'attributes':{'POSITION':pos,'NORMAL':norm,'JOINTS_0':joints,'WEIGHTS_0':weights},'indices':indices}]},
           {'name':'accessory','primitives':[{'attributes':{'POSITION':pos,'NORMAL':norm},'indices':indices}]}],
 'skins':[{'joints':[1,2],'inverseBindMatrices':binds,'skeleton':1}],
 'animations':[{'name':'move','samplers':[{'input':times,'output':values,'interpolation':'LINEAR'}],
                'channels':[{'sampler':0,'target':{'node':1,'path':'translation'}}]}],
 'buffers':[{'byteLength':len(binary),'uri':'two-bones.bin'}], 'bufferViews':views,'accessors':accessors}
(root/'two-bones.bin').write_bytes(binary)
(root/'two-bones.gltf').write_text(json.dumps(doc,indent=2),encoding='utf-8')
del doc['buffers'][0]['uri']
js = json.dumps(doc,separators=(',',':')).encode(); js += b' ' * (-len(js)%4)
payload = bytes(binary); payload += b'\0' * (-len(payload)%4)
(root/'two-bones.glb').write_bytes(struct.pack('<III',0x46546C67,2,12+8+len(js)+8+len(payload))+struct.pack('<II',len(js),0x4E4F534A)+js+struct.pack('<II',len(payload),0x004E4942)+payload)
