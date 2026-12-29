"""Full drive statistics, without removing slow frames or capture windows."""
import csv,gzip,re,sys
import statistics as st
from pathlib import Path
out=Path('Evidence/Depth')
def read(name,file):
 p=Path('Builds/QA',name,file+'.csv')
 if name.startswith('d'):
  with gzip.GzipFile(out/(name+'-'+file+'.csv.gz'),'wb',mtime=0) as stream:stream.write(p.read_bytes())
 return list(csv.DictReader(p.open()))
def states(f):
 return [[v for k,v in row.items() if k!='ms'] for row in f]
def metrics(name,ref=None,part=None):
 f,t=read(name,'frames'),read(name,'trace')
 assert len(f)==len(t)
 assert not list(Path('Builds/QA',name).glob('*.png')),name
 if ref: assert states(f)==states(ref),name
 log=Path('Logs',name+'.log').read_text()
 assert 'FAIL' not in log and 'Exception' not in log and 'KIT runa 1,1,1,1,1,1' in log
 if len(f)>8000 or len(f) in [4907,7313]:assert 'PASS return' in log,name
 cost=[float(k) for k in re.search(r'COST runa mean draw ([0-9.]+) peak ([0-9]+) allocated ([0-9]+)',log).groups()]
 dt=[float(b['ms'])-float(a['ms']) for a,b in zip(t,t[1:])]
 d=sorted(dt)
 data=[1000/st.mean(d),st.median(d),d[int(len(d)*.95)],d[int(len(d)*.99)],d[-1]]+cost
 print(name,len(t),'FPS median p95 p99 max ms | draws peak bytes',*(round(x,3) for x in data))
 print('unfocused',sum(row['focus']=='False' for row in t),'collections',int(t[-1]['gc'])-int(t[0]['gc']),'worst frame',dt.index(d[-1])+2)
 if Path('Builds/QA',name,'cost.csv').exists():
  c=read(name,'cost')
  assert len(c)==len(f)
  tri=st.mean(float(r['triangles']) for r in c)
  print('triangles mean',round(tri),'peak particles',max(int(r['live']) for r in c))
  if part=='effects' and 'offroad' in c[0]:print('rear wheel unpaved frames',sum(int(r['offroad'])>0 for r in c))
  if part=='works':
   data.append(tri)
  if part=='effects':
   print('peak slip',max(float(r['slip']) for r in c),'first particle',next((r['frame'] for r in c if int(r['live'])),None),'peak contact',max(float(r['impact']) for r in f))
 if part in ['Hill','Ridge']:
  k=7740 if part=='Ridge' else 384
  region=sorted(dt[k-122:k+119])
  print('local',k,'p99 max',round(region[-3],3),round(region[-1],3),'frames',k-5,k,round(dt[k-7],3),round(dt[k-2],3))
  if part=='Hill':print('estate max',round(max(dt[2540:2601]),3))
 return f,data
def summary(key,runs):
 print('SUMMARY',key,*(round(st.median(column),3) for column in zip(*runs)),'absolute worst',round(max(v[4] for v in runs),3))
if __name__=='__main__':
 for test in sys.argv[1:]:
  if test=='air':
   f,_=metrics('dLightbase')
   for k in ('dAirHill','dLightplay','dLoopAmber'):metrics(k,f)
  if test=='motion':
   for env in ('smoke','rain','dust'):
    ref=None
    for v in ['dLight' if env=='dust' else 'd19','dWake','d20','dRelease']:
     n=v+env+'nocapture'
     if not Path('Builds/QA',n,'trace.csv').exists():continue
     ref,_=metrics(n,ref,'effects')
  if test in ('scale','repeat'):
   ref=None
   for v in ('base','play'):
    runs=[]
    for letter in 'ABC':
     ref,results=metrics(('dFast' if test=='scale' else 'dLoop')+v+letter,ref,'works')
     runs.append(results)
    summary(v,runs)
  if test=='final':
   for route in ['Hill','Ridge','Port']:
    for sky in '15':
     ref=None
     for v in ('before','after'):
      runs=[]
      for letter in ('ABC' if route=='Hill' or route+sky=='Ridge1' else 'A'):
       n='dFinal'+route+sky+letter
       if v=='before':
        n='finishplay'+route+sky+(letter if route=='Hill' else '')
        if route+sky=='Ridge1':n='surfNewProbe'+letter
       ref,results=metrics(n,ref,route)
       runs.append(results)
      summary(route+sky+' '+v,runs)
  if test=='banks':
   ref=None
   for v in ('base','play'):
    runs=[]
    for n in (['finishplayPort5'] if v=='base' else ['dFinalPort5A'])+['dQuay'+v+k for k in 'BC']:
     ref,results=metrics(n,ref,'Port')
     runs.append(results)
    summary('PORT5 '+v,runs)
