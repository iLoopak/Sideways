"""Report every timed interval through the results, excluding capture runs."""
import csv,statistics,sys
from pathlib import Path
for d in map(Path,sys.argv[1:]):
 rows=list(csv.DictReader(open(d/'frames.csv')))
 assert int(rows[-1]['sector'])==5 and int(rows[-1]['points'])>=550
 assert all(float(r['impact'])==int(r['gravel'])==int(r['restarts'])==0 for r in rows)
 assert all(0<int(b['ticks'])-int(a['ticks'])<=3 for a,b in zip(rows,rows[1:]))
 dt=sorted(float(b['ms'])-float(a['ms']) for a,b in zip(rows,rows[1:]))
 avg=statistics.mean(dt)
 print(d.name,len(dt),'intervals',rows[-1]['points'],'pts',round(int(rows[-1]['ticks'])/180,3),'s')
 print('%.2f fps %.3f mean %.3f p95 %.3f p99 %.3f worst ms'%(1000/avg,avg,dt[int(len(dt)*.95)],dt[int(len(dt)*.99)],dt[-1]))
