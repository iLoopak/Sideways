"""Check the QA player's complete route sequence or two-run movie."""
from pathlib import Path
import csv, statistics, sys
folder=Path(sys.argv[1])
movie=(folder/'film').exists()
with (folder/'drive.csv').open() as f:
    data=list(csv.DictReader(f))
stages=['First','Retry'] if movie else ['Forest','Factory','Riverside','Full']
for index,name in enumerate(stages):
    rows=[r for r in data if int(r['stage'])==index]
    assert rows and all(int(r['frame'])==i and int(r['ticks'])==3*i for i,r in enumerate(rows))
    count=lambda key:sum(r[key]=='True' for r in rows)
    print(name,len(rows),'frames, links',rows[-1]['links'],'ghost frames',count('ghost'),'peak impact',max(float(r['hit']) for r in rows),'gravel frames',count('gravel'))
    if movie:
        assert int(rows[-1]['links'])>=2
        if index: assert count('ghost')>len(rows)*.8
        continue
    shots=[180,430,630,740,1020,1450,1860]
    gaps=sorted(float(r['ms'])-float(rows[i-1]['ms']) for i,r in enumerate(rows)
                if i>=120 and all(abs(i-s)>5 for s in shots))
    print('%.1f fps, %.2f mean, %.2f p95, %.2f p99, %.2f worst ms'%
          (1000/statistics.mean(gaps),statistics.mean(gaps),gaps[int(.95*len(gaps))],gaps[int(.99*len(gaps))],max(gaps)))
