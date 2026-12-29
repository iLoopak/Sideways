from pathlib import Path
import subprocess as sp,csv,sys
from frames import pick
base=Path('Builds/QA')
out=Path('Evidence/Joins')
def grid(name,items,width=720):
 tmp=base/'join-list.txt'
 tmp.write_text(''.join(f"file '{p.resolve()}'\n" for p in items))
 sp.run(['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',tmp,'-vf',f'scale={width}:-2,tile=2x{len(items)//2}:padding=4:color=0x142331','-frames:v','1','-q:v','2',out/(name+'.jpg')],check=True)
if not sys.argv[1:]:grid('Low',[base/(v+'Low')/f'Low{i}.png' for i in range(7) for v in ['old','new']],618)
for route in sys.argv[1:] or ['Hill','Ridge','Port']:
 for sky in '15':
  name=route+sky
  dirs=[base/(v+name) for v in ['old','new']]
  def rows(d):
   with (d/'frames.csv').open() as f:return [[v for k,v in row.items() if k!='ms'] for row in csv.DictReader(f)]
  r=rows(dirs[0])
  assert r==rows(dirs[1])
  n=(len(r)+2)//3
  for d in dirs:
   assert all((d/f'f{i:05}.jpg').exists() for i in range(n))
  grid(name,[d/p for p in pick(route) for d in dirs],608)
  clip=out/(name+'.mp4')
  cmd=['ffmpeg','-v','error','-y']
  for d in dirs:cmd+=['-framerate','20','-i',str(d/'f%05d.jpg')]
  rate={'Hill':'3200k','Port':'2500k','Ridge':'1670k'}[route.replace('Back','')]
  sp.run(cmd+['-filter_complex','[0:v]scale=736:460[l];[1:v]scale=736:460[r];[l][r]hstack=inputs=2','-frames:v',str(n),'-c:v','libx264','-threads','4','-preset','veryfast','-pix_fmt','yuv420p','-b:v',rate,'-movflags','+faststart',clip],check=True)
  count=sp.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=nb_read_frames','-of','csv=p=0',clip])
  assert int(count)==n
  print(name,len(r),'matched drive samples',n,'decoded frames',n/20,'seconds',clip.stat().st_size,'bytes',flush=True)
