import sys
sys.path.insert(0,"Tools")
from mesh import *
for i in range(12):
 b.ops.mesh.primitive_cone_add(vertices=36,radius1=2.2-i*.095,radius2=2.105-i*.095,depth=2,location=(0,0,1+i*2));part(0xb55232 if i<7 or i%2 else 0xffebcc)
 if i in (5,10,11):
  b.ops.mesh.primitive_cylinder_add(vertices=36,radius=2.55-i*.095,depth=.21,location=(0,0,2+i*2));part(black)
box(steel,0,1.72,12,.45,.1,24,0,.048)
save('Kiln')
