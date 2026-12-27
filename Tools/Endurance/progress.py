import csv,sys
from pathlib import Path
src=Path(sys.argv[1])/'drive.csv'
with src.open() as f:
    fields=next(csv.reader(f))
    f.seek(max(0,src.stat().st_size-600000))
    f.readline()
    rows=[dict(zip(fields,v)) for v in csv.reader(f) if len(v)==len(fields)]
r=rows[-1]
print(' '.join(k+'='+r[k] for k in ('elapsed','frame','ticks','lap','node','speed','distance','resets','flowTicks','enabled','moving','contacts','loss','area','pending','marked')))
print('Last %.1f s, %.1f m, %d node changes'%(float(r['elapsed'])-float(rows[0]['elapsed']),float(r['distance'])-float(rows[0]['distance']),sum(a['node']!=b['node'] for a,b in zip(rows,rows[1:]))))
