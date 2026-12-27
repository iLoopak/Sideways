import csv,sys,statistics
from pathlib import Path
base=None
for folder in sys.argv[1:]:
    with open(Path(folder)/'drive.csv') as f: rows=list(csv.DictReader(f))
    states=[list(r.values())[:-1] for r in rows]
    if base is None:base=states
    else:assert base==states,"driving, score or traffic divergence"
    print(Path(folder).name,len(rows),'frames')
    for stage,name in enumerate(('Clean','Glance','Impact')):
        run=[r for r in rows if int(r['stage'])==stage]
        assert len(run)>650 and all(int(r['frame'])==i and int(r['ticks'])==3*i for i,r in enumerate(run))
        hits=max(int(r['hits']) for r in run)
        assert hits==(stage>0) and int(run[-1]['passes'])==(stage==0)
        print(name,len(run),'frames, contacts',hits,'loss',run[-1]['loss'],'cost',run[-1]['cost'])
        if not (Path(folder)/'film').exists():
            ms=sorted(float(r['ms'])-float(run[i-1]['ms']) for i,r in enumerate(run)
                      if i>=100 and all(abs(i-j)>5 for j in (120,210,270,360,480)))
            print('%.1f fps, %.2f mean, %.2f p95, %.2f p99, %.2f max ms'%(1000/statistics.mean(ms),statistics.mean(ms),ms[int(.95*len(ms))],ms[int(.99*len(ms))],max(ms)))

            for i, row in enumerate(run[1:], 1):
                if row['hits'] != run[i-1]['hits']:
                    elapsed = float(row['ms']) - float(run[i-1]['ms'])
                    print('Contact frame %d, %.2f ms' % (i, elapsed))
