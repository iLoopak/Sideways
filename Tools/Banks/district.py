"""Full, unfiltered clock and state comparison for the longer drive."""
import csv,gzip,statistics as st,re
from pathlib import Path
ref=None
for name in ['water'+condition+round for round in 'ABC' for condition in ['Day','Rain']]:
 path=Path('Builds/QA',name,'frames.csv')
 rows=list(csv.DictReader(path.open()))
 log=Path('Logs',name+'.log').read_text()
 assert 'PASS return to forest road' in log and 'KIT runa 1,1,1,1,1,1' in log
 with gzip.GzipFile("Evidence/Banks/"+name+".csv.gz","wb",mtime=0) as f:f.write(path.read_bytes())
 states=[[v for k,v in row.items() if k!='ms'] for row in rows]
 if ref is None:ref=states
 assert ref==states and all(r['impact']==r['gravel']==r['restarts']=='0' for r in rows)
 print(name,re.search(r'COST runa .+',log)[0])
 for label,lower in [('whole',-99),('banks',81)]:
  times=[(float(b['ms'])-float(a['ms']),a['x'],a['z']) for a,b in zip(rows,rows[1:]) if float(a['x'])>lower]
  dt=sorted(x[0] for x in times)
  mean=st.mean(dt)
  print(label,len(dt),'FPS mean median p95 p99 worst ms',*(round(x,3) for x in (1000/mean,mean,st.median(dt),dt[int(.95*len(dt))],dt[int(.99*len(dt))],dt[-1])),'worst at',max(times)[1:])
print('PASS',len(ref),'identical driving samples per run')
for name in ['water'+condition+round for round in 'ABC' for condition in ['Day','Rain']]:
 path=Path('Builds/QA',name,'trace.csv')
 samples=list(csv.DictReader(path.open()))
 assert len(samples)==len(ref)
 with gzip.GzipFile("Evidence/Banks/"+name+"-trace.csv.gz","wb",mtime=0) as f:f.write(path.read_bytes())
 gaps=[(float(b['ms'])-float(a['ms']),int(b['frame']),b['focus'],int(b['gc'])-int(a['gc']),int(b['draws'])) for a,b in zip(samples,samples[1:])]
 print(name,'unfocused',sum(row['focus']=='False' for row in samples),'collections',sum(g[3] for g in gaps),'>50ms',sum(g[0]>50 for g in gaps),'worst (ms, frame, focus, collections, draws)',max(gaps))
