"""Orthographic silhouettes from runtime triangle data. Run from repository root."""
from pathlib import Path
from struct import iter_unpack
from math import ceil
models=[
 ("Vela","Alloy","VELA 240","Low deck   /   split rectangles   /   ivory sevens",1.34,-1.34,.35),
 ("VelaRS","VelaRSRim","VELA RS","Tall wing   /   quad projectors   /   bronze forks",1.34,-1.34,.35),
 ("Pico","PicoRim","PICO 13","Upright hatch   /   round lamps   /   rally discs",1.08,-1.19,.302),
 ("Regent","RegentRim","REGENT 30","Long saloon   /   bright grille   /   turbine rims",1.40,-1.56,.352),
 ("Strix","StrixRim","STRIX GT","Low canopy   /   blade lamps   /   copper webs",1.34,-1.38,.366)]
def project(name,dy=0,dz=0):
 data=Path('Assets/Resources/'+name+'.bytes').read_bytes()
 assert data[:4]==b'SWV9'
 for tri in iter_unpack('<I'+3*'fff4x',data[4:]):
  points=[((tri[i+1]+dy)*200,(tri[i]+dz)*200) for i in [2,5,8]]
  for x in range(ceil(min(p[0] for p in points)),ceil(max(p[0] for p in points))):
   cuts=[b+(x-a)*(d-b)/(c-a) for (a,b),(c,d) in zip(points,points[1:]+points[:1]) if min(a,c)<=x<max(a,c)]
   if cuts:cols.setdefault(x,[]).append((round(min(cuts)),round(max(cuts))))
def union(intervals):
 lo,hi=intervals[0]
 for a,b in intervals[1:]:
  if a>hi+1:
   yield lo,hi
   lo=a
  hi=max(hi,b)
 yield lo,hi
with open('Evidence/Icons/Profiles.svg','w') as f:
 print('<svg xmlns="http://www.w3.org/2000/svg" width="1040" height="960" font-family="Helvetica, sans-serif"><rect width="100%" height="100%" fill="#f3eedf"/><text x="36" y="58" font-weight="900" font-style="italic" font-size="35">SIDEWAYS  /  09</text><text x="550" y="54" font-size="18" letter-spacing="3">SVIT WORKS     •     BODY PROFILES</text>',file=f)
 for i,(name,wheel,title,brief,front,rear,r) in enumerate(models):
  cols={}
  project(name)
  for y in (front,rear):project(wheel,y,r)
  d=''.join(f'M{x} {a}V{b}' for x,items in sorted(cols.items()) for a,b in union(sorted(items)))
  y=240+170*i
  print(f'<path stroke="#b3a78a" d="M30 {y}h980"/><path transform="translate(280 {y}) scale(.46 -.46)" stroke="#162333" stroke-width="1.25" d="{d}"/><text x="550" y="{y-72}" font-size="34" fill="#c63421" font-weight="900">{title}</text><text x="550" y="{y-36}" font-size="18">{brief}</text>',file=f)
 print('</svg>',file=f)
