"""Build a local, dependency-free evidence viewer from native frame intervals."""
from pathlib import Path
import csv, json, statistics as st
out=Path('Evidence/Endurance')
qa=Path('Builds/QA')
tests=['riverTiming','preDent2','preDent3','contactA','contactB','contactC']
series=[]
for name in tests:
    rows=list(csv.DictReader((qa/name/'drive.csv').open()))
    groups=[]
    for stage in ['1','2']:
        r=[v for v in rows if v['stage']==stage]
        k=next(i for i,v in enumerate(r) if int(v['hits']))
        groups.append([round(float(r[i]['ms'])-float(r[i-1]['ms']),2) for i in range(k-4,k+13)])
    series.append(groups)
shots=sorted(int(p.stem) for p in (out/'Stills').glob('*.jpg'))
samples=[]
with (qa/'river30'/'drive.csv').open() as f:
    for r in csv.DictReader(f):
        if len(samples)<len(shots) and float(r['elapsed'])>=shots[len(samples)]:
            samples.append([shots[len(samples)],round(float(r['distance'])/1000,2),int(r['contacts']),round(100-100*float(r['loss']))])
assert len(samples)==len(shots)>0
html=(Path(__file__).with_name('viewer.html')).read_text().replace('DATA_SERIES',json.dumps(series)).replace('DATA_STILLS',json.dumps(samples))
(out/'Performance.html').write_text(html)
