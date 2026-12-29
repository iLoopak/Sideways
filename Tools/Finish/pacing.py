"""Compare complete native runs. No exclusion windows, recording runs kept separate."""
import csv,gzip,re,statistics as st
from pathlib import Path
out=Path('Evidence/Finish')
def read(name,kind):
 src=Path('Builds/QA',name,kind+'.csv')
 with gzip.GzipFile(out/(name+'-'+kind+'.csv.gz'),'wb',mtime=0) as f:f.write(src.read_bytes())
 return list(csv.DictReader(src.open()))
def states(r):
 return [[v for k,v in row.items() if k!='ms'] for row in r]
def report(name,reference,route):
 log=Path('Logs',name+'.log').read_text()
 assert 'PASS return to forest road' in log and 'KIT runa 1,1,1,1,1,1' in log,name
 assert not list(Path('Builds/QA',name).glob('*.png')),name
 f=read(name,'frames')
 assert all(r['gravel']==r['restarts']==r['impact']=='0' for r in f)
 if reference:assert states(f)==reference,name
 t=read(name,'trace')
 assert len(t)==len(f)
 dt=[float(b['ms'])-float(a['ms']) for a,b in zip(t,t[1:])]
 d=sorted(dt)
 rate=1000/st.mean(d)
 stats=[rate,st.mean(d),st.median(d),d[int(.95*len(d))],d[int(.99*len(d))],d[-1]]
 stats.extend(map(float,re.search('COST runa mean draw ([0-9.]+) peak ([0-9]+) allocated ([0-9]+)',log).groups()))
 print(name,len(t),'FPS mean median p95 p99 worst ms | draw avg peak bytes',*(round(x,3) for x in stats))
 print('unfocused',sum(row['focus']=='False' for row in t),'collections',int(t[-1]['gc'])-int(t[0]['gc']),'over 50 ms',sum(x>50 for x in dt))
 def detail(tag,i):
  a,b=t[i:i+2]
  print(tag,i+2,'x,z',f[i+1]['x'],f[i+1]['z'],'ms',round(dt[i],3),'focus',a['focus'],b['focus'],'GC delta',int(b['gc'])-int(a['gc']),'draws',b['draws'],end='')
  if 'begin' in b:
   times=[float(a['frameEnd'])]+[float(b[k]) for k in ['input','begin','end','frameEnd']]
   print(' phases',*[round(y-x,3) for x,y in zip(times,times[1:])])
  else:print()
 detail('worst',dt.index(d[-1]))
 if route=='Ridge':
  loc=[i for i in range(len(dt)) if abs(float(f[i]['x'])-71)<5 and abs(float(f[i]['z'])-704)<5]
  detail('ridge',max(loc,key=lambda i:dt[i]))
 if route=='Hill':
  detail('estate',max(range(2540,2601),key=lambda i:dt[i]))
 return states(f),stats
for route in ['Hill','Ridge','Port']:
 reference=None
 for sky in '15':
  if route=='Ridge' and sky=='1':continue  # Three full repeats in probe.py
  agg={'control':[],'play':[]}
  for r in ('ABC' if route=='Hill' else ['']):
   for ver in agg:
    reference,metrics=report('finish'+ver+route+sky+r,reference,route)
    agg[ver].append(metrics)
  for ver,values in agg.items():
   print('SUMMARY',route,sky,ver,*(round(st.median(column),3) for column in zip(*values)),'absolute worst',round(max(v[5] for v in values),3))
 print('PASS',route,len(reference),'matching driving samples except clock')
