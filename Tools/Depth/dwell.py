import csv
from pathlib import Path
from measure import states,read
ref=read('finishplayHill1A','frames')
print('case | drive index | tick | x z | wall ms | before input ms | since fleet start ms | GC delta | focus')
for name in ['finishplayHill1'+l for l in 'ABC']+['dFinalHill1'+l for l in 'ABC']+['depthblankHill','depthnohudHill','depthnoshadowHill','depthnovfxHill']+['dDwell'+v+l for v in ['base','play'] for l in 'AB']:
 f,t=[read(name,file) for file in ('frames','trace')]
 offset=(int(f[0]['ticks'])-int(ref[0]['ticks']))//3
 assert states(f)==states(ref[offset:offset+len(f)])
 assert not list(Path('Builds/QA',name).glob('*.png'))
 def dt(i):return float(t[i]['ms'])-float(t[i-1]['ms'])
 def gap(i):return float(t[i]['input'])-float(t[i-1]['frameEnd'])
 for j in range(1,min(640,len(t))):
  if gap(j)<25:continue
  print(name,j+1,f[j]['ticks'],f[j]['x'],f[j]['z'],round(dt(j),3),round(gap(j),3),round(float(t[j]['input']),1),int(t[j]['gc'])-int(t[j-1]['gc']),t[j]['focus'])
