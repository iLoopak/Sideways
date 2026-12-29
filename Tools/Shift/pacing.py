"""Measure full frame intervals. Keep every outlier in the matched range."""
from pathlib import Path
import csv,gzip,statistics
root=Path("Evidence/Shift")
def sample(name,part):
    f=Path("Builds/QA",name,part+".csv")
    with gzip.GzipFile(root/(name+"-"+part+".csv.gz"),"wb",mtime=0) as out:out.write(f.read_bytes())
    return list(csv.DictReader(f.open()))
for event in ['Loop','Summit']:
    before=None
    for side in ['Pre','Post']:
        name='shift'+side+event
        log=Path('Logs',name+'.log').read_text()
        assert 'FAIL' not in log and 'Exception' not in log
        f=sample(name,'frames')
        states=[tuple(v for k,v in row.items() if k!='ms') for row in f]
        if before is not None:assert before==states
        before=states
        dt=[float(b['ms'])-float(a['ms']) for a,b in zip(f,f[1:])]
        d=sorted(dt)
        print(name,len(f),'samples | FPS, median, p95, p99, max ms, worst sample')
        print(*(round(v,3) for v in [1000/statistics.mean(d),statistics.median(d),d[int(len(d)*.95)],d[int(len(d)*.99)],d[-1],dt.index(d[-1])+2]))
        if event=='Loop':
            t=sample(name,'trace')
            print('Mean draws',round(statistics.mean(int(r['draws']) for r in t),2),'focus losses',sum(r['focus']=='False' for r in t),'collections',int(t[-1]['gc'])-int(t[0]['gc']))
        print(*[s for s in log.splitlines() if s.startswith(('COST ','RACER ','RUN '))],sep='\n')
    print("PASS identical non-clock driving samples")
