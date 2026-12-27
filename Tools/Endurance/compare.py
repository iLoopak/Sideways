"""Use the existing Traffic/check.py sample exclusions plus a post-contact window."""
import csv, statistics as st, sys
from pathlib import Path
base=None
for arg in sys.argv[1:]:
    rows=list(csv.DictReader((Path(arg)/'drive.csv').open()))
    states=[list(r.values())[:-1] for r in rows]
    if base is None:base=states
    assert states==base, f'CSV mismatch {arg}'
    assert len(rows)==3093
    print(Path(arg).name)
    for stage,name in enumerate(('clean','scrape','heavy')):
        run=[r for r in rows if int(r['stage'])==stage]
        gaps=[float(r['ms'])-float(run[i-1]['ms']) for i,r in enumerate(run)]
        valid=sorted(dt for i,dt in enumerate(gaps) if i>=100 and all(abs(i-j)>5 for j in (120,210,270,360,480)))
        print(f'{name:6s} mean {st.mean(valid):.2f} p95 {valid[int(.95*len(valid))]:.2f} p99 {valid[int(.99*len(valid))]:.2f} max {max(valid):.2f}',end='')
        if stage:
            idx=next(i for i,r in enumerate(run) if int(r['hits']))
            print(f' contact {gaps[idx]:.2f} max through +12 {max(gaps[idx:idx+13]):.2f}',end='')
        print()
