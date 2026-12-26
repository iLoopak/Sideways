import os
import bpy as b, math, struct
from math import sin,cos,pi
b.ops.wm.read_factory_settings(use_empty=True)
black=0x17202b
glass=0x24465c
paint=0xff391e
white=0xfff4dd
steel=0x889ea7
def part(c,r=0):
 o=b.context.object
 o.name='%06x'%c
 o.color=tuple(((c>>s&255)/255)**2.2 for s in (16,8,0))+(1,)
 if r:
  b.ops.object.transform_apply(location=False,rotation=False,scale=True)
  m=o.modifiers.new('Rolled edge','BEVEL')
  m.width=r;m.segments=3
 return o
def box(c,x,y,z,w,d,h,r=0,a=0):
 b.ops.mesh.primitive_cube_add(size=1,location=(x,y,z))
 o=b.context.object;o.scale=(w,d,h)
 part(c,r).rotation_euler.x=a
def loft(c,rows):
 v=[];f=[]
 for y,w,z,t,u in rows:
  p=len(v)
  v.extend([(x,y,h) for x,h in [(-w,z),(w,z),(u,t),(-u,t)]])
  if p:
   for j in range(4): f.append((p+j-4,p+(j+1)%4-4,p+(j+1)%4,p+j))
 f.extend([(0,1,2,3),(p+3,p+2,p+1,p)])
 m=b.data.meshes.new('pressing');m.from_pydata(v,[],[tuple(reversed(t)) for t in f])
 o=b.data.objects.new('shell',m);b.context.collection.objects.link(o);b.context.view_layer.objects.active=o
 part(c,.035)
def save(name):
 b.context.scene.display.shading.color_type='OBJECT'
 b.ops.wm.save_as_mainfile(filepath=os.path.abspath('Tools/'+name+'.blend'))
 with open('Assets/Resources/'+name+'.bytes','wb') as out:
  for o in b.context.scene.objects:
   m=o.evaluated_get(b.context.evaluated_depsgraph_get()).to_mesh()
   m.calc_loop_triangles()
   for tri in m.loop_triangles:
    out.write(struct.pack('<I',int(o.name[:6],16)))
    for i in tri.vertices:
     x,y,z=o.matrix_world@m.vertices[i].co
     out.write(struct.pack('<fff',x,z,y))
 b.ops.object.select_all(action='SELECT');b.ops.object.delete()
