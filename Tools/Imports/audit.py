"""Audit emitted geometry using no Blender state."""
import struct,re,math
from pathlib import Path
src=Path('Assets/Drive/Vehicle.cs').read_text()
for name in ['Nami','Runa','Flint','Dvor','Vesper']:
 profile=src.split('Vehicle '+name+'=new(')[1].split(');')[0].splitlines()[1].strip()
 _,_,f,r,x,R,w,reach,*_=map(lambda a:float(a.rstrip('f')),profile.split(','))
 def resource(suffix):return Path('Assets/Resources/'+name+suffix)
 raw=resource('.bytes').read_bytes()
 assert raw[:4]==b'SV12' and (len(raw)-4)%64==0
 count=(len(raw)-4)//64
 rim=(resource('Rim.bytes').stat().st_size-4)//52
 vertices=[struct.unpack_from('<fff',raw,k+j) for k in range(8,len(raw),64) for j in (0,20,40)]
 # Check shell intrusion into tyre travel including steering, roll and pitch.
 worst=2
 for a,b,c in vertices:
  if abs(a)<x-R-.04:continue
  for axle in [f,-r]:
   if abs(c-axle)>R+.12:continue
   dx=abs(a)-x
   dz=c-axle
   for angle in ([i*.076 for i in range(-10,11)] if axle==f else [0]):
    if abs(dx*math.cos(angle)-dz*math.sin(angle))>R*.32+.008:continue
    worst=min(worst,math.hypot(dx*math.sin(angle)+dz*math.cos(angle),b-R)-R-.032)
 size=sum(resource(t).stat().st_size for t in ('.bytes','Rim.bytes','Coat.jpg','Finish.png'))
 print(name,count,rim,count+4*rim,size,round(worst*1000,1),'mm conservative vertex margin', [tuple(round(fn(d),3) for fn in (min,max)) for d in zip(*vertices)])
