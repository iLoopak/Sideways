"""Compare the continuous estate drive with the retained Wave 14 binary."""
import csv, re, statistics, gzip
from pathlib import Path
from statistics import median
reference=None
summary={k:[] for k in ['Old','Day','Rain']}
for r in 'Warm A B C'.split():
 for k in summary:
  n='climate'+k+r
  path=Path('Builds/QA',n)
  log=Path('Logs',n+'.log').read_text()
  assert 'PASS return to forest road' in log and 'KIT runa 1,1,1,1,1,1' in log
  rows=list(csv.DictReader((path/'frames.csv').open()))
  states=[tuple(v for key,v in row.items() if key!='ms') for row in rows]
  if reference is None:reference=states
  assert states==reference,n
  assert all(row['impact']==row['gravel']==row['restarts']=='0' for row in rows)
  dt=list(float(b['ms'])-float(a['ms']) for a,b in zip(rows,rows[1:]))
  with gzip.GzipFile("Evidence/Climate/"+n+".csv.gz","wb",mtime=0) as archive:
   archive.write((path/'frames.csv').read_bytes())
  # Mirror the shutter conditions in Estate/qa.py. Keep raw figures primary.
  stage=0
  shutters=[]
  for i,row in enumerate(rows):
   x,z=float(row['x']),float(row['z'])
   if stage==0 and 230<z<230.22:shutters.append(i)
   if (z>=249,z>=275,z>=308,z>=345,z>=386,x<0,z<361,z<319,z<276,z<220,False)[stage]:
    shutters.append(i)
    stage+=1
  assert stage==10
  skip={i+j for i in shutters for j in range(-1,5)}
  moving=sorted(t for i,t in enumerate(dt) if i not in skip)
  offset=min((dt.index(max(dt))-i for i in shutters),key=abs)
  dt.sort()
  mean=statistics.mean(dt)
  values=[1000/mean,mean,median(dt),dt[int(.95*len(dt))],dt[int(.99*len(dt))],dt[-1]]
  draw,peak,mem=re.search(r'COST runa mean draw ([0-9.]+) peak (\d+) allocated (\d+)',log).groups()
  print(n,len(dt),'intervals, FPS / mean / median / p95 / p99 / worst ms',*(round(x,3) for x in values),'draw avg/peak',draw,peak,'peak sampled Unity bytes',mem)
  print('  worst frame offset from nearest capture',offset,'without capture windows',len(moving),'intervals, FPS / median / p95 / p99 / worst',*(round(x,3) for x in (1000/statistics.mean(moving),median(moving),moving[int(.95*len(moving))],moving[int(.99*len(moving))],moving[-1])))
  if r!='Warm':summary[k].append(values)
print(len(reference),'matching telemetry samples per run including ticks, position, slip, speed, distance, sector, points and incidents')
for k,series in summary.items():
 summary[k]=[median(values) for values in zip(*series)]
 print(k,'median across three runs',*(round(x,3) for x in summary[k]))
for a,b,i,limit in [('Old','Day',2,1),('Old','Day',3,2),('Day','Rain',3,3)]:
 diff=summary[b][i]-summary[a][i]
 print(a,'to',b,'median' if i==2 else 'p95',round(diff,3),'ms, target +',limit,'ms','PASS' if diff<=limit else 'MISS')
