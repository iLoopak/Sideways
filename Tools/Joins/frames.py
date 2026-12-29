import csv
from pathlib import Path
def pick(route):
 rows=list(csv.DictReader(Path("Builds/QA/old"+route+"1/frames.csv").open()))
 sites={'Hill':[(0,220),(0,241),(0,251),(0,262),(0,276),(0,265),(0,243),(0,221)],'Ridge':[(-22,411),(-27,432),(-41,451),(-55,468),(65,704),(55,458),(29,439),(24,421)],'Port':[(80,-34),(117,-21),(540,-36),(364,-124),(215,-67),(211,-36),(133,-14),(81,-34)]}[route.replace("Back","")]
 if route.endswith('Back'):sites=sites[::-1]
 def choose(j,x,z):
  ran=range(len(rows)//2) if j<(5 if route in ['Hill','Ridge'] else 3) else range(len(rows)//2,len(rows))
  if route.endswith('Back'):ran=range(len(rows)//2) if j<(4 if route=="RidgeBack" else 5) else range(len(rows)//2,len(rows))
  if route.startswith('Ridge') and z==704:ran=range(len(rows))
  i=min(ran,key=lambda i:(float(rows[i]['z'])-z)**2+(0 if route=='Hill' else (float(rows[i]['x'])-x)**2))
  return 'f%05d.jpg'%round(i/3)
 return [choose(j,*p) for j,p in enumerate(sites)]
if __name__=='__main__':
 for r in ['Hill','Ridge','Port']:print(r,*pick(r))
