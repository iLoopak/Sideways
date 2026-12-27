"""Original 1:1 yard furniture. Run from the repository root with Blender 4.5."""
import sys
sys.path.insert(0,"Tools")
from mesh import *
b.context.preferences.filepaths.save_version=0
brick=0xa25336; sandstone=0xe6c398;coal=0x29333a;teal=0x286061;tin=0x788782; oxide=0x803620
def lathe(c,h,t,r,u,n=16,x=0,y=0):
 b.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=u,depth=t-h,location=(x,y,(h+t)/2))
 part(c)
def ring(c,r,z,w,n=32):
 b.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=w,major_segments=n,minor_segments=6,location=(0,0,z))
 part(c)
def polar(c,a,r,z,w,d,h):
 box(c,r*cos(a),r*sin(a),z,d,w,h)
 b.context.object.rotation_euler.z=a
# Railway water tower, brick shaft with a plastered tank gallery and a folded zinc cap.
lathe(coal,0,.62,3.55,3.45)
lathe(brick,.62,9.7,3.3,2.7)
for z in [.72,4.2,8.48,9.22]:
 lathe(sandstone,z,z+.21,3.47-z*.06,3.47-z*.06)
for i in range(8):
 a=pi*(i+.5)/4
 for z in [2.4,6.6]:
  r=3.35-z*.065
  polar(sandstone,a,r,z,.92,.16,2.45)
  polar(coal,a,r+.092,z,.68,.09,2.11)
  for h in [-.48,0,.48]:polar(tin,a,r+.147,z+h,.67,.06,.062)
  polar(tin,a,r+.148,z,.047,.06,2.14)
lathe(oxide,9.35,10.48,2.95,4.54)
for z,r,c in [(10.42,4.6,coal),(10.67,4.44,sandstone),(13.6,4.42,teal)]:
 lathe(c,z,z+.24,r,r)
lathe(0xf4dfa9,10.8,13.7,4.21,4.21)
for i in range(16):
 a=pi*(i+.5)/8
 polar(teal,a,4.16,12.24,1.31,.1,1.62)
 polar(0x203841,a,4.22,12.24,1.14,.055,1.37)
 polar(sandstone,a,4.27,12.24,.076,.09,1.38)
 polar(sandstone,a,4.27,12.49,1.18,.09,.08)
 polar(oxide,a,4.56,10.96,.069,.069,1.04)
for z in [10.96,11.46]:ring(oxide,4.56,z,.045)
for c,h,t,r,u in [(coal,13.81,14,4.9,4.9),(teal,14,14.64,4.9,3.46),(0x48716b,14.64,17,3.46,.92),(coal,17,17.92,.91,.91),(teal,17.92,19.36,1.21,.06),(tin,19.36,20.3,.063,.05)]:
 lathe(c,h,t,r,u)
for i in range(16):
 a=i*pi/8
 box(tin,2.19*cos(a),2.19*sin(a),15.86,.049,.048,3.47)
 b.context.object.rotation_euler=(0,-.82,a)
ring(coal,3.45,14.65,.045)
save('Vodarna')
# Short works diesel with walkways, sprung bogies, cab visors and paired marker lamps.
def axle(x,y,z,r,w,c):
 b.ops.mesh.primitive_cylinder_add(vertices=18,radius=r,depth=w,location=(x,y,z),rotation=(pi/2,0,0))
 part(c)
for x in [-4.25,-2.62,2.62,4.25]:
 for s in [-1,1]:
  axle(x,.746*s,.52,.46,.18,black)
  axle(x,.92*s,.52,.235,.22,tin)
  box(coal,x,.971*s,.66,.68,.31,.32,.045)
box(coal,0,0,1.14,11.87,2.66,.56,.05)
box(0xc73520,0,0,1.49,12,2.81,.22,.025)
for x,l in [(-3.45,4.6),(3.8,3.61)]:
 box(0xe05328,x,0,2.31,l,1.99,1.47,.12)
 box(oxide,x,0,3.02,l-.32,1.52,.103,.038)
 for s in [-1,1]:
  box(sandstone,x,s,2.21,l-.08,.034,.23)
  for i in range(18):box(coal,x-.99+i*.113,s*1.007,2.64,.073,.042,.37)
box(oxide,.39,0,2.7,3.13,2.65,2.26,.08)
box(sandstone,.39,0,3.43,3.17,2.67,1.09,.04)
box(coal,.39,0,4.06,3.54,3.02,.22,.06)
for s in [-1,1]:
 for x in [-.37,.88]:box(0x1e3540,x,s*1.341,3.46,1.05,.05,.79)
 for y in [-.58,.58]:
  box(0x1d343c,.39+1.59*s,y,3.51,.075,.99,.73)
  axle(s*5.99,y,1.04,.177,.36,black)
  box(white,s*5.76,y,2.48,.06,.25,.24)
 for x in [-3.34,3.98]:
  for j in range(6):box(0xffc444,x-1.6+j*.64,s*1.321,2.09,.056,.055,1.02)
  box(0xffc444,x,s*1.321,2.58,3.29,.061,.061)
lathe(coal,3.03,3.6,.19,.16,12,-2.5)
save('WorksDiesel')
