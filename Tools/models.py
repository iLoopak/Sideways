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
loft(paint,[(-2.21,.83,.26,.81,.82),(-1.92,.94,.18,.89,.9),(-.95,.95,.17,.9,.89),(.9,.93,.17,.84,.89),(1.65,.96,.2,.79,.91),(2.18,.84,.23,.62,.81)])
loft(glass,[(-1.73,.8,.83,.91,.77),(-.77,.84,.83,1.35,.67),(.31,.83,.8,1.34,.66),(1.14,.81,.78,.85,.77)])
box(paint,0,-.23,1.351,1.365,1.17,.085,.042)
box(black,0,-2.22,.656,1.63,.045,.245,.02)
box(white,0,-2.25,.62,.38,.02,.11)
box(black,0,2.17,.37,1.52,.04,.18)
box(black,0,2.07,.2,1.85,.32,.08,.03)
box(black,0,-2.03,1.06,1.97,.24,.065,.025)
for s in [-1,1]:
 box(paint,.62*s,-2,.96,.065,.16,.2)
 box(0xff0823,.54*s,-2.25,.69,.52,.025,.12,.01)
 box(white,.61*s,2.07,.635,.37,.22,.07,.02,-.26)
 box(0xffb400,.83*s,2,.63,.079,.13,.06)
 box(paint,.741*s,.724,1.09,.076,1.03,.065,.02,-.54)
 box(paint,.738*s,-1.2,1.116,.13,1.12,.08,.02,.46)
 box(black,.755*s,-.41,1.09,.1,.09,.55)
 box(black,.95*s,.72,1,.23,.15,.13,.05)
 box(black,.94*s,0,.196,.1,2.2,.12)
 box(white,.94*s,0,.34,.02,2,.055)
 for y in [-1.34,1.34]:
  b.ops.mesh.primitive_cylinder_add(vertices=32,radius=.396,depth=.06,location=(.936*s,y,.335),rotation=(0,pi/2,0));part(black)
 for i in range(4):box(black,.305*s,1.24+i*.086,.83-i*.009,.345,.042,.024,0,-.1)
box(steel,-.628,-2.22,.28,.22,.18,.1,.04)
# Asymmetric rally stripes, white roof roundel and stencil 17
for x,w in [(-.52,.118),(-.39,.047)]:
 box(white,x,-.23,1.396,w,1.09,.009)
 box(white,x,1.49,.806,w,1,.012,0,-.106)
 box(white,x,-1.89,.901,w,.43,.01,0,.2)
b.ops.mesh.primitive_cylinder_add(vertices=40,radius=.438,depth=.009,location=(.092,-.23,1.399));part(white)
box(black,-.066,-.23,1.407,.096,.52,.008)
box(black,.20,-.009,1.407,.295,.088,.008)
o=box(black,.217,-.246,1.408,.09,.506,.008)
b.context.object.rotation_euler.z=-.29
for s in [-1,1]:
 box(0xff2914,.54*s,-2.269,.69,.45,.012,.05)
 box(0xffb400,.798*s,-2.27,.69,.073,.01,.095)
 box(black,.95*s,-.62,.76,.024,.195,.041)
 box(steel,.952*s,-.62,.774,.025,.134,.018)
 box(black,.81*s,-2.027,1.063,.036,.305,.125)
 box(0x26374a,.952*s,.1,.497,.026,.92,.17)
save('Vela')
for x,r,w,c in [(0,.346,.254,black),(0,.255,.26,white),(0,.222,.265,black),(0,.065,.29,steel)]:
 b.ops.mesh.primitive_cylinder_add(vertices=32,radius=r,depth=w,location=(x,0,0),rotation=(0,pi/2,0));part(c,.01)
for i in range(5):box(white,0,0,0,.274,.45,.04,0,i*pi/5)
save('Alloy')
for i in range(12):
 b.ops.mesh.primitive_cone_add(vertices=36,radius1=2.2-i*.095,radius2=2.105-i*.095,depth=2,location=(0,0,1+i*2));part(0xb55232 if i<7 or i%2 else 0xffebcc)
 if i in (5,10,11):
  b.ops.mesh.primitive_cylinder_add(vertices=36,radius=2.55-i*.095,depth=.21,location=(0,0,2+i*2));part(black)
box(steel,0,1.72,12,.45,.1,24,0,.048)
save('Kiln')
