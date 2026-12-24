"""Run from project root with Blender 3.4 --background --factory-startup --python Tools/Bounties/outlaws.py"""
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector

out = Path(__file__).resolve().parents[2] / "Assets" / "Resources" / "Bounties"
out.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = 'CYCLES'
scene.cycles.samples = 6
scene.cycles.use_denoising = False
scene.render.film_transparent = True
scene.render.resolution_x = scene.render.resolution_y = 256
scene.render.resolution_percentage = 100
scene.view_settings.view_transform = 'Standard'
world = bpy.data.worlds.new("Prairie")
world.use_nodes = True
world.node_tree.nodes['Background'].inputs[0].default_value = (.54,.43,.35,1)
scene.world = world

palette = ['241927','412832','985026','ffb636','ffe5a1','ca2719','521c23','334c66',
           '7396a6','d9efff','652158','ed4389','126860','66eec6','dd7438','fff6dc']
materials = []
pixels = []
for i, hexcode in enumerate(palette):
    rgb = [pow(int(hexcode[k:k+2],16)/255,2.2) for k in (0,2,4)]
    mat = bpy.data.materials.new('Dye'+str(i))
    mat.diffuse_color = (*rgb,1)
    materials.append(mat)
    pixels.extend([*rgb,1]*8)
atlas = bpy.data.images.new('Dyes',width=128,height=8,float_buffer=True)
atlas.pixels = pixels*8
atlas.filepath_raw = str(out/'Dyes.png')
atlas.file_format = 'PNG'
legendary_only = '--legends' in sys.argv
if not legendary_only:
    atlas.save_render(atlas.filepath_raw,scene=scene)

def aim(obj, pos, target):
    obj.location = pos
    obj.rotation_euler = (Vector(target)-obj.location).to_track_quat('-Z','Y').to_euler()

bpy.ops.object.camera_add()
cam = scene.camera = bpy.context.object
cam.data.type='ORTHO'
cam.data.ortho_scale=1.12
aim(cam,(.86,-3.9,.52),(0,0,.12))
bpy.ops.object.light_add(type='SUN')
sun = bpy.context.object
sun.data.energy=3.3
aim(sun,(-3,-4,6),(0,0,0))
bpy.ops.object.light_add(type='SUN')
rim=bpy.context.object
rim.data.energy=4.2
rim.data.color=(1,.68,.33)
aim(rim,(2,3,2),(0,0,0))

def rings(levels,n=12):
    verts,faces,inks=[],[],[]
    for j,(z,r,c,bend) in enumerate(levels):
        for k in range(n):
            a=k*2*math.pi/n
            verts.append((r*math.sin(a),-r*math.cos(a),z+bend*math.sin(a)**4))
            if j:
                u=(j-1)*n+k
                v=(j-1)*n+(k+1)%n
                faces.append((u,v,v+n,u+n))
                inks.append(c)
    faces.extend([tuple(reversed(range(n))),tuple(range(len(verts)-n,len(verts)))])
    inks.extend([levels[0][2],levels[-1][2]])
    mesh=bpy.data.meshes.new('Gear')
    mesh.from_pydata(verts,[],faces)
    ob=bpy.data.objects.new('Gear',mesh)
    scene.collection.objects.link(ob)
    for m in materials: mesh.materials.append(m)
    uv=mesh.uv_layers.new()
    for face,ink in zip(mesh.polygons,inks):
        face.material_index=ink
        for loop in face.loop_indices: uv.data[loop].uv=((ink+.5)/16,.5)
    return ob

def export(ob,name):
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active=ob
    ob.select_set(True)
    bpy.ops.export_scene.obj(filepath=str(out/(name+'.obj')),use_selection=True,
        use_materials=False,axis_forward='-Z',axis_up='Y',use_normals=True,use_triangles=True)

def piece(loc,scale,c,tilt=0):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=loc)
    obj=bpy.context.object
    obj.scale=scale
    obj.rotation_euler.y=tilt
    obj.data.materials.append(materials[c])

for i,(name,ink,band,radius,bend,top,coat) in enumerate([
        ('Dan',0,3,.45,.065,.55,2),('Hank',7,9,.33,.005,.51,8),
        ('Tom',2,5,.405,.11,.54,6),('Widow',10,11,.47,.025,.61,0),
        ('Ghost',9,12,.42,.08,.53,12),
        ('Diablo',5,3,.47,.153,.585,6),('Undertaker',0,8,.386,.008,.655,0),
        ('Quinn',12,4,.49,.047,.50,7)]):
    if legendary_only and i < 5:
        continue
    hat=rings([(.235,.21,ink,0),(.234,radius,ink,bend),(.263,radius,band if i==1 else ink,bend),
        (.277,.226,ink,0),(.332,.222,band,0),(.346,.218,3 if i==2 else ink,0),
        (top-.04,.238 if i in (3,6) else .17,ink,0),(top,.224 if i in (3,6) else .131,ink,0)])
    export(hat,name)
    if i==1:
        armor=rings([(-.37,.14,7,0),(-.343,.154,3,0),(-.18,.181,7,0),
                     (-.153,.186,9,0),(.025,.204,8,0),(.07,.176,9,0)],8)
        export(armor,'Plate')
        armor.location.z=-.21
    # Portrait bust and scarf are render-only. The game uses its existing animated rig.
    piece((0,0,-.38),(.51,.24,.263),coat)
    piece((0,0,.059),(.227,.215,.254),0)
    for s in (-1,1):
        piece((s*.083,-.207,.113),(.054,.018,.013),4,-s*.25)
    piece((0,-.123,-.013),(.231,.136,.112),band)
    piece((0,-.154,-.077),(.172,.118,.143),band)
    piece((-.215,-.03,-.09),(.132,.068,.045),band,-.5)
    piece((.02,-.245,.302),(.032,.01,.033),4)
    scene.render.filepath=str(out/('Poster'+name+'.png'))
    bpy.ops.render.render(write_still=True)
    for ob in list(scene.objects):
        if ob.type=='MESH': bpy.data.objects.remove(ob,do_unlink=True)
