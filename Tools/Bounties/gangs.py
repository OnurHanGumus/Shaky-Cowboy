"""Build campaign accessories with Blender 3.4 --background --factory-startup --python Tools/Bounties/gangs.py."""
import math
from pathlib import Path
import bpy

out = Path(__file__).resolve().parents[2] / "Assets" / "Resources" / "Bounties"
bpy.ops.wm.read_factory_settings(use_empty=True)


def make(name, sides, rows, tails=False):
    vertices, faces = [], []
    for row, (height, radius, lift) in enumerate(rows):
        for i in range(sides):
            a = i * math.tau / sides
            z = height + lift * (max(0, math.cos(a)) ** 4 if tails else math.sin(a) ** 4)
            vertices.append((radius * math.sin(a), -radius * math.cos(a), z))
            if row:
                j = (row - 1) * sides + i
                k = (row - 1) * sides + (i + 1) % sides
                faces.append((j, k, k + sides, j + sides))
    faces += [tuple(reversed(range(sides))), tuple(range(len(vertices)-sides, len(vertices)))]
    if tails:
        # Two triangular folds blowing back from the knot.
        for dz, tip in [(.03, .10), (-.03, -.12)]:
            n = len(vertices)
            vertices.extend([(-.04,.16,dz-.034),(.04,.16,dz-.034),(0,.165,dz+.044),(0,.38,tip)])
            faces.extend(tuple(n+i for i in f) for f in [(0,1,2),(0,3,1),(1,3,2),(2,3,0)])
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.calc_loop_triangles()
    print(name, len(mesh.loop_triangles), 'tris')
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.obj(filepath=str(out/(name+'.obj')), use_selection=True,
        use_materials=False, axis_forward='-Z', axis_up='Y', use_normals=True, use_triangles=True)


make('GangHat', 9, [(.217,.20,0),(.222,.382,.05),(.258,.382,.05),(.27,.203,0),(.43,.166,0),(.464,.121,0)])
make('GangScarf', 8, [(-.068,.223,-.11),(.069,.237,0)], True)
make('GangBand', 8, [(.075,.24,0),(.178,.24,0)])
