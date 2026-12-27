import bpy as b, json, numpy as np, os
from mathutils import Vector
D='Builds/QA/ImportStudy/'
for i,a in enumerate(json.load(open('Tools/Imports/manifest.json'))['assets']):
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.gltf(filepath=os.path.abspath('Builds/QA/TripoPilot/'+a['filename']))
 objs=[o for o in b.context.scene.objects if o.type=='MESH']
 for o in objs:
  print('MESH',i,o.name,tuple(o.dimensions),o.matrix_world,len(o.data.vertices),flush=True)
  vs=np.empty(len(o.data.vertices)*3,'f');o.data.vertices.foreach_get('co',vs)
  vs=vs.reshape(-1,3)@np.array(o.matrix_world)[:3,:3].T+np.array(o.matrix_world)[:3,3]
  print(vs.min(0),vs.max(0),flush=True); np.save(D+str(i),vs)
 s=b.context.scene;s.render.engine='BLENDER_WORKBENCH'
 sh=s.display.shading;sh.light='STUDIO';sh.color_type='TEXTURE';sh.show_cavity=True
 s.render.resolution_x=850;s.render.resolution_y=480;s.render.resolution_percentage=100
 b.ops.object.camera_add();s.camera=c=b.context.object;c.data.type='ORTHO'
 mid=Vector((vs.max(0)+vs.min(0))/2)
 for j,d in enumerate([(1,0,0),(0,-1,0),(.72,.76,.44),(-.74,-.82,.5),(.2,-.25,1)]):
  c.location=mid+Vector(d)*3;c.rotation_euler=Vector(d).to_track_quat('Z','Y').to_euler()
  c.data.ortho_scale=1.28 if j<4 else 2.2
  s.render.filepath=os.path.abspath(D+str(i)+str(j)+'.png');b.ops.render.render(write_still=True)
