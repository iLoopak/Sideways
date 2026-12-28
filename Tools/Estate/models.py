"""Brick garden district. Building faces local -Y. Dimensions in metres."""
import sys
sys.path.insert(0,'Tools')
from mesh import *
b.context.preferences.filepaths.save_version=0
ivory=0xffe6bd; slate=0x46525b; pine=0x31564f; stone=0xbeb199
def pane(x,y,z,w,h,trim):
 box(trim,x,y,z,w+.18,.115,h+.18)
 box(glass,x,y-.065,z,w,.06,h)
 box(trim,x,y-.117,z,.062,.088,h)
 box(trim,x,y-.119,z+.21*h,w,.087,.069)
 box(stone,x,y-.089,z-h/2-.099,w+.32,.37,.11)
for k,name in enumerate(['ElmPair','RoseVilla','ReadingHall']):
 hall=k==2
 w=[11.6,8.7,17][k];h=[6.35,6.6,7.8][k]
 wall=[0xb55a39,0x983f2d,0xc46942][k]
 box(stone,0,0,-.25,w+.24,8.23,1.52)
 box(wall,0,0,(h+.46)/2,w,8,h-.46)
 for z in [.53,3.32,h-.23]:box(0xd69565,0,0,z,w+.09,8.09,.105)
 box(slate,0,0,h,w+.48,8.48,.21)
 if k==1:
  for s in [-1,1]:
   box(0x9e422c,0,s*2.15,h+.67,w+.82,4.52,.19,a=-s*.284)
   box(slate,0,s*4.31,h+.066,w+.88,.176,.2)
  loft(wall,[(-4,4.34,h-.2,h+.06,4.34),(0,4.34,h-.2,h+1.23,4.34),(4,4.34,h-.2,h+.06,4.34)])
 else:
  for s in [-1,1]:
   box(stone,s*w/2,0,h+.16,.17,8.21,.38)
   box(stone,0,s*4,h+.16,w,.17,.38)
  box(0x787c77,0,0,h+.103,w-.2,7.82,.045)
 for x in [-w*.31,w*.31]:
  box(wall,x,1,h+.7,.76,.74,1.66)
  box(stone,x,1,h+1.56,.91,.94,.18)
 for x in ([-6,-3,0,3,6] if hall else [-w*.32,0,w*.32]):
  pane(x,-4,h-1.72,1.84 if hall else 1.53,2.1 if hall else 1.34,ivory)
  if x!=0:pane(x,-4,2,1.83,1.61,ivory)
 for s in [-1,1]:
  for z in [1.97,h-1.73]:
   for y in [-1.6,1.6]:
    box(ivory,s*(w/2+.033),y,z,.117,1.57,1.58)
    box(glass,s*(w/2+.103),y,z,.054,1.41,1.42)
    box(ivory,s*(w/2+.145),y,z,.074,.067,1.48)
  box(slate,s*(w/2-.31),-4.1,h*.5,.092,.13,h)
  box(0x95633e,s*w*.31,2,h+.23,1.43,1.84,.23)
  box(glass,s*w*.31,2,h+.36,1.26,1.66,.08)
 box(pine,0,-4.08,1.61,2.02,.16,2.34)
 for s in [-1,1]:
  box(glass,s*.49,-4.19,1.96,.79,.07,1.26)
  box(ivory,s*.11,-4.24,1.39,.05,.058,.33)
 for j in range(3):box(stone,0,-4.56-j*.23,.49-.155*j,3.2 if hall else 2.45,1.41,.176)
 box(ivory,0,-4.88,2.96,9 if hall else 2.84,2.13,.185)
 if hall:
  for x in [-4,4]:box(stone,x,-5.64,1.42,.24, .24,3.02)
  box(wall,5.9,1,7,3.42,4,8)
  box(slate,5.9,1,11,3.79,4.44,.35)
  b.ops.mesh.primitive_cylinder_add(vertices=32,radius=1.18,depth=.18,location=(5.9,-1.14,9.43),rotation=(pi/2,0,0))
  part(ivory)
  for a in range(12):box(slate,5.9+sin(a*pi/6)*.96,-1.26,9.43+cos(a*pi/6)*.96,.087,.09,.112)
  box(slate,5.9,-1.29,9.82,.082,.08,.87)
  box(slate,6.19,-1.29,9.43,.67,.08,.09)
 save(name)
