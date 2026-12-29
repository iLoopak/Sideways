"""Focus, elapsed callback partitions and complete matched states at the highland bend."""
import csv,gzip,statistics as st,sys
from pathlib import Path
out=Path('Evidence/Finish')
def read(name,kind):
 src=Path('Builds/QA',name,kind+'.csv')
 with gzip.GzipFile(out/(name+'-'+kind+'.csv.gz'),'wb',mtime=0) as f:f.write(src.read_bytes())
 return list(csv.DictReader(src.open()))
def states(r):return [[v for k,v in row.items() if k!='ms'] for row in r]
reference=states(list(csv.DictReader(open('Builds/QA/paceplayRidge1A/frames.csv'))))
for letter in 'ABC':
 name=sys.argv[1]+'Probe'+letter
 assert not list(Path('Builds/QA',name).glob('*.png'))
 log=Path('Logs',name+'.log').read_text()
 assert 'PASS return to forest road' in log and 'KIT runa 1,1,1,1,1,1' in log
 print(next(l for l in log.splitlines() if l.startswith('COST ')))
 t=read(name,'trace')
 r=read(name,'frames')
 assert len(t)==len(r)==12722 and states(r)==reference
 dt=[float(b['ms'])-float(a['ms']) for a,b in zip(t,t[1:])]
 def summary(a):
  d=sorted(a)
  return [round(x,3) for x in (1000/st.mean(d),st.median(d),d[int(.95*len(d))],d[int(.99*len(d))],d[-1])]
 print(name,'FPS median p95 p99 max ms',summary(dt),'unfocused',sum(row['focus']=='False' for row in t))
 lo,hi=7740-120,7740+120
 region=dt[lo-2:hi-1]
 i=region.index(max(region))+lo-1
 a,b=t[i-1:i+1]
 ts=[float(a['frameEnd'])]+[float(b[k]) for k in ['input','begin','end','frameEnd']]
 print('local',lo,hi,summary(region),'worst frame',i+1,r[i]['x'],r[i]['z'],'GC',int(b['gc'])-int(a['gc']),'draws',b['draws'],'phases',*[round(y-x,3) for x,y in zip(ts,ts[1:])])
 print('frame 7740',round(dt[7738],3),'ms')
 for j,diff in enumerate(dt):
  if diff<40 or j==7738:continue
  first,last=t[j:j+2]
  ts=[float(first['frameEnd'])]+[float(last[k]) for k in ['input','begin','end','frameEnd']]
  print('also >=40 ms',j+2,r[j+1]['x'],r[j+1]['z'],round(diff,3),'GC',int(last['gc'])-int(first['gc']),'phases',*[round(y-x,3) for x,y in zip(ts,ts[1:])])
