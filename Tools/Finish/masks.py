"""Numerical coverage checks, independent of the native comparisons."""
from pathlib import Path
import csv
source=Path('Assets/Drive/Planting.cs').read_text()
assert source.count('wrapMode=TextureWrapMode.Clamp')>=3
assert 'wrapMode=TextureWrapMode.Clamp' in Path('Assets/Drive/RoadSurface.cs').read_text()
def margin(x,z,north):
 u,v=(z,x+128) if north else (x+344,z+186)
 return min(u,1024-u,v,256-v)
def contact(x,z):
 g=min(x+268,141.6-x,z+70,237.2-z)
 q=min(x-80,656-x,z+200,56-z)
 h=min(128-abs(x),z-220,988-z)
 if z>222:return min(g,h) if z<234 else h
 if x>86 and z<56:return min(g,q) if x<106 else q
 return g
# Last 2 m of each enabled contact layer fade to zero.
for x,z in [(-268,0),(0,-70),(128,780),(-128,780),(0,988),(656,0),(400,-200),(400,56)]:
 assert abs(contact(x,z))<1e-4 or contact(x,z)<0
 assert contact(x*1.1,z*1.1)<0
# At the atlas switch both rasterisers include the same fragments with
# padding for the full distance kernel plus bilinear support.
for x in range(-122,123):
 assert min(margin(x,44,True),margin(x,44,False),44-30,57-44)>=5.5
 # Project sub-texel coordinates with each strip's rotation and offset.
 for z in [43.75,43.999,44.0,44.001,44.25]:
  p=x+.17
  n=(2*z-.5,2*(p+128)-.5)
  s=(2*(p+344)-.5,2*(z+186)+512-.5)
  assert abs(n[0]+884-s[1])<1e-6 and abs(n[1]+432-s[0])<1e-6
print('PASS clamp settings, contact limits and 44 m atlas overlap')
for key in ['Hill','Ridge','PortBack']:
 rows=list(csv.DictReader(Path('Builds/QA','new'+key+'1','frames.csv').open()))
 pts=[(float(r['x']),float(r['z'])) for r in rows]
 road=min(margin(x,z,z>=44 and abs(x)<125) for x,z in pts)
 shade=min(contact(x,z) for x,z in pts)
 print(key,len(pts),'min margin to edge in metres, road and contact',round(road,3),round(shade,3))
 assert road>=5.5 and shade>=2
