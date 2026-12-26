"""Compare complete 90-second camera runs from the native player."""
import csv, sys, statistics
from pathlib import Path
base = None
def profile(folder):
    global base
    with open(folder/'route.csv') as src:
        rows=list(csv.DictReader(src))
    assert len(rows)==5401 and int(rows[-1]['ticks'])==16200
    assert all(int(r['frame'])==i and r['resets']=='0' and float(r['hit'])==0 for i,r in enumerate(rows))
    states=[list(r.values())[:-2] for r in rows]
    if base is None:
        base=states
    else:
        assert base==states,'gameplay or camera divergence'
    shots={int(p.stem) for p in folder.glob('*.png')}
    exclude={n+d for n in shots for d in range(-1,5)}
    print(folder.name,len(rows),'samples',len(shots),'shots',rows[-1]['links'],'links',rows[-1]['score'],'points')
    gaps=[(i,float(r['ms'])-float(rows[i-1]['ms'])) for i,r in enumerate(rows) if i>=120 and i not in exclude]
    for name,lo,hi in [('all',0,5401),('orbit',510,860),('pass',2700,4650)]:
        a=sorted(d for i,d in gaps if lo<=i<hi)
        print('%s  %.1f fps  %.2f mean  %.2f median  %.2f p95  %.2f p99  %.2f max ms'%(name,1000/statistics.mean(a),statistics.mean(a),statistics.median(a),a[int(len(a)*.95)],a[int(len(a)*.99)],a[-1]))
    print('peak particles',max(int(r['particles']) for r in rows),'gravel frames',sum(r['gravel']=='True' for r in rows))
for arg in sys.argv[1:]:
    profile(Path(arg))
