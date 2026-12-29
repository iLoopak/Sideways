"""Lossless-source photo pairs and uncut time-aligned drives at simulation speed."""
from pathlib import Path
import subprocess as sp,sys,csv
from measure import states
base=Path('Builds/QA')
out=Path('Evidence/Depth')
def grid(name,items,width=710,cols=2):
 assert len(items)%cols==0 and all(p.exists() for p in items),name
 tmp=base/'depth-list.txt'
 tmp.write_text(''.join(f"file '{p.resolve()}'\n" for p in items))
 sp.run(['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',tmp,'-vf',f'scale={width}:-2,tile={cols}x{len(items)//cols}:padding=4:color=0x142331','-frames:v','1','-q:v','2',out/(name+'.jpg')],check=True)
def film(name,left,right,motion=False):
 def rows(d):
  with (d/'frames.csv').open() as f:return states(csv.DictReader(f))
 a,b=rows(left),rows(right)
 assert a==b,name
 n=(len(a)+2)//3
 clip=out/(name+'.mp4')
 cmd=['ffmpeg','-v','error','-y']
 for d in (left,right):
  cmd+=['-framerate','20','-start_number',str(int(motion)),'-i',str(d/('motion%03d.jpg' if motion else 'f%05d.jpg'))]
 sp.run(cmd+['-filter_complex','[0:v]scale=832:520[l];[1:v]scale=832:520[r];[l][r]hstack=inputs=2','-frames:v',str(n),'-c:v','libx264','-threads','4','-preset','veryfast','-pix_fmt','yuv420p','-b:v','5400k' if motion else '3550k','-movflags','+faststart',clip],check=True)
 count=sp.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=nb_read_frames','-of','csv=p=0',clip])
 assert int(count)==n
 print(name,len(a),'identical driving telemetry except wall time',n,'decoded frames',n/20,'seconds',clip.stat().st_size,'bytes',flush=True)
for chapter in sys.argv[1:]:
 if chapter=='air':
  def shot(v,sky,i,angle):return base/(v+'Tour'+sky)/f'site{i:02}-{angle}.png'
  for sky in '125':
   for view,sites,name in [(1,[0,1,3,5,7,8,10],'View'),(0,[0,2,4,5,6,8,10,12],'Drive')]:
    grid(name+sky,[shot(v,sky,i,view) for i in sites for v in ['d19','dRelease']])
  grid('LightStudy',[shot(v,'2',i,j) for i,j in [(0,0),(2,0),(3,1),(8,1),(10,0)] for v in ['d19','dAir','dRelease']],556,3)
  grid('FreightQuay',[shot('dRelease',sky,i,1) for i in [9,11,13] for sky in '125'],576,3)
  grid('Scale',[shot(v,'1',i,j) for i,j in [(0,0),(0,1),(1,1),(13,1)] for v in ['dLight','dRelease']])
 if chapter=='motion':
  for k,frames in [('smoke',[33,43,52,60,78,97]),('rain',[33,43,52,60,78,97]),('dust',[5,11,17,25])]:
   before='dLight' if k=='dust' else 'd19'
   pair=[base/(v+k+'film') for v in [before,'dRelease']]
   grid(k,[d/f'motion{i:03}.jpg' for i in frames for d in pair])
   film(k,*pair,True)
  grid('SprayStudy',[base/(v+'rainfilm')/f'motion{i:03}.jpg' for i in [37,49,60,78] for v in ['d19','dWake','dRelease']],560,3)
 if chapter=='drives':
  for sky in '125':
   pair=[base/(v+'Hill'+sky) for v in ['d19' if sky=='2' else 'surface','d20']]
   grid('Run'+sky,[d/f'f{i:05}.jpg' for i in [42,126,180,527,760,910,1210] for d in pair])
   film('Run'+sky,*pair)
 if chapter=='events':
  grid('Mastery',[base/(v+event)/(photo+'.png') for event,photo in [('Freight','Slide'),('Estate','Street4'),('Kiln','View13'),('Loop','Quay10')] for v in ['finish','dCheck']])
