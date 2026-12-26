import sys
sys.path.insert(0,"Tools")
from mesh import *
gold=0xffaa18
def drum(c,x,y,z,r,h,rot=(0,0,0)):
 b.ops.mesh.primitive_cylinder_add(vertices=24,radius=r,depth=h,location=(x,y,z),rotation=rot)
 part(c,.009)
box(black,0,0,.29,1,2.14,.24,.05)
box(gold,0,-.52,.68,1.12,1.22,.73,.145)
box(black,0,-1.1,.71,.9,.09,.26,.021)
box(gold,0,.38,.55,1.02,1.02,.28,.05)
box(black,0,-.17,1.07,.58,.51,.14,.07)
box(black,0,-.41,1.25,.56,.11,.44,.048,.12)
box(black,0,.58,1.05,.14,.13,.86,.025,.27)
drum(black,0,.445,1.42,.19,.047,(.28,0,0))
for s in [-1,1]:
 for y in [-.79,.77]:
  r=.32 if y>0 else .269
  for x,c,k in [(.51,black,1),(.625,steel,.55),(.636,black,.33)]:drum(c,x*s,y,r,r*k,.212 if x==.51 else .029,(0,pi/2,0))
 for y in [-.57,.62]:box(black,s*.495,y,1.51,.065,.09,1.34,.01,.065 if y>0 else -.035)
 box(black,.522*s,0,2.185,.1,1.42,.13,.012)
 box(white,.51*s,.7,2.14,.13,.12,.1,.02)
 box(black,.389*s,1.065,1.29,.125,.18,2.48,.01)
 box(steel,.28*s,1.14,1.33,.047,.09,2.21)
 box(black,.255*s,1.22,.49,.11,.08,.82)
 box(0x454957,.255*s,1.72,.1,.124,1.06,.062,.015)
 box(0xff3722,.391*s,-1.14,.82,.16,.03,.095)
for i in range(6):box(gold,0,-.57+i*.225,2.21,1,.115,.071,.011)
for z in [.45,.78,2.38]:box(black,0,1.093,z,.88,.154,.104)
drum(0xff5711,.418,-.58,2.33,.079,.173)
save("Lift")
