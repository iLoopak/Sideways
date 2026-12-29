from pathlib import Path
import subprocess as sp,csv,sys
sys.path.insert(0,"Tools/Joins")
from frames import pick
base=Path('Builds/QA')
out=Path('Evidence/Finish')
def grid(name,items,width=720,cols=2):
 tmp=base/'surface-list.txt'
 tmp.write_text(''.join(f"file '{p.resolve()}'\n" for p in items))
 sp.run(['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',tmp,'-vf',f'scale={width}:-2,tile={cols}x{len(items)//cols}:padding=4:color=0x142331','-frames:v','1','-q:v','2',out/(name+'.jpg')],check=True)
def rows(d):
 with (d/'frames.csv').open() as f:return [[v for k,v in row.items() if k!='ms'] for row in csv.DictReader(f)]
if not sys.argv[1:]:
 for sky in '15':
  grid('Close'+sky,[base/(v+'Low'+sky)/f'Close{i}.png' for i in range(7) for v in ['surfBase','surface']],860)
  dirs=[base/('knock'+v+sky) for v in ['base','asphalt','soil','contact']]
  ref=rows(dirs[0])
  assert all(rows(d)==ref for d in dirs[1:])
  print('Knockout',sky,len(ref),'matching driving samples on all four passes')
  grid('Isolation'+sky,[d/f'Study{i}.png' for i in [128,1582,2341,2641] for d in dirs],540,4)
 grid('Sightline',[base/(v+'Kiln')/f'View{i}.png' for i in [5,9,13,16] for v in ['join','finish']],720)
 assert rows(base/'mistOld')==rows(base/'mistNew')
 grid('Mist',[base/('mist'+v)/f'Study{i}.png' for i in [128,1582,2641] for v in ['Old','New']],720)
for route in sys.argv[1:] or ['Hill','Ridge','PortBack']:
 for sky in '15':
  name=route+sky
  dirs=[base/(v+name) for v in ['new','surface']]
  r=rows(dirs[0])
  assert r==rows(dirs[1])
  n=(len(r)+2)//3
  for d in dirs:
   assert all((d/f'f{i:05}.jpg').exists() for i in range(n))
  shots=pick(route)
  if route=='Hill':shots=[f'f{i:05}.jpg' for i in [42,79,176,527,780,910,1210,1396]]
  if route=='Ridge':shots=[f'f{i:05}.jpg' for i in [1088,1199,1374,1599,1920,2582,3079,3282]]
  grid(name,[d/p for p in shots for d in dirs],710)
  clip=out/(name+'.mp4')
  cmd=['ffmpeg','-v','error','-y']
  for d in dirs:cmd+=['-framerate','20','-i',str(d/'f%05d.jpg')]
  rate={'Hill':'3100k','Port':'2450k','Ridge':'1600k'}[route.replace('Back','')]
  sp.run(cmd+['-filter_complex','[0:v]scale=736:460[l];[1:v]scale=736:460[r];[l][r]hstack=inputs=2','-frames:v',str(n),'-c:v','libx264','-threads','4','-preset','veryfast','-pix_fmt','yuv420p','-b:v',rate,'-movflags','+faststart',clip],check=True)
  count=sp.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=nb_read_frames','-of','csv=p=0',clip])
  assert int(count)==n
  print(name,len(r),'matched drive samples',n,'decoded frames',n/20,'seconds',clip.stat().st_size,'bytes',flush=True)
