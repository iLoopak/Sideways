"""Reapply bounded fascia smoothing from the original Wave 12 AI-derived meshes."""
import struct, subprocess, math
from pathlib import Path
from collections import defaultdict
for car in ['Vesper','Nami','Flint']:
 p=Path('Assets/Resources',car+'.bytes')
 buf=bytearray(subprocess.check_output(['git','show','60daa7b:'+str(p)]))
 assert buf[:4]==b'SV12'
 links=defaultdict(set)
 ids=defaultdict(list)
 for i in range(8,len(buf),64):
  if not buf[i+15]: continue
  face=[struct.unpack_from('<fff',buf,i+j*20) for j in range(3)]
  for j,v in enumerate(face):
   ids[v].append(i+j*20)
   links[v].update(w for w in face if w!=v)
 moves=[]
 for v,neighbors in links.items():
  x,y,z=v
  if y>.8 or y<.13 or abs(z)<1.86 or (car=='Nami' and z<0) or len(neighbors)<4:continue
  near=[w for w in neighbors if math.dist(v,w)<.16]
  if len(near)<4:continue
  delta=[sum(w[k]-v[k] for w in near)/len(near) for k in range(3)]
  scale=min(.64,.014/max(1e-8,math.hypot(*delta)),(abs(z)-1.86)*7)
  moves.append(scale*math.hypot(*delta))
  for offset in ids[v]:struct.pack_into('<fff',buf,offset,*(a+b*scale for a,b in zip(v,delta)))
 print(car,len(moves),max(moves))
 p.write_bytes(buf)
