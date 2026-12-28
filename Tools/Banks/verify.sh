#!/bin/bash
set -eu
out=Evidence/Banks
python3 Tools/Scene/compare.py Builds/QA/{ridgeLegacy,quayLegacy} > "$out/Matched.txt"
python3 Tools/Traffic/check.py Builds/QA/{ridgeStreet,quayStreet} > "$out/Traffic.txt"
test "$(grep -c ^PASS Logs/quayStreet.log)" = 80
diff <(grep ^RACER Logs/ridgeSummit.log) <(grep ^RACER Logs/quaySummit.log)
diff <(grep ^RACER Logs/divideFinal.log) <(grep ^RACER Logs/quayRival.log)
grep -E '^(PASS|RACER|RUN|FAIL)' Logs/quay{Summit,Proof,Stock,Workshop,Sky,Estate,Kiln,Rival,Freight}.log > "$out/Legacy.txt"
grep -E '^(PASS|RUN|FAIL|RETRY)' Logs/quay{Loop,Best,Arches,Reopen,Local,Sun,Night,Compact,Long}.log > "$out/Runs.txt"
if grep -E 'FAIL|Exception' Logs/quay{Loop,Best,Arches,Reopen,Local,Sun,Night,Compact,Long,Legacy,Street,Summit,Proof,Stock,Workshop,Sky,Estate,Kiln,Rival,Freight}.log;then exit 1;fi
python3 - <<'PY' >> "$out/Legacy.txt"
import csv
from pathlib import Path
for old,new in [('ridgeEstate','quayEstate'),('quarryFinal','quayKiln'),('divideFinal','quayRival')]:
 def read(n):
  with Path('Builds/QA',n,'frames.csv').open() as src:
   return [[v for k,v in row.items() if k!='ms'] for row in csv.DictReader(src)]
 rows=read(old)
 current=read(new)
 # Wave 16 film fixtures wait longer after launch before opening their CSV.
 # Retain every original tick, requiring exact equality through the finish.
 offset=len(current)-len(rows)
 assert rows and offset>=0 and rows==current[offset:],new
 print(new,offset,"additional initial samples before reference starts at tick",rows[0][0])
 print("PASS",old,new,len(rows),"identical samples except wall time")
print("PASS 80 native traffic checks and identical Summit and Ridge Duel racer results")
PY
python3 - <<'PY' > "$out/Probe.txt"
import csv,gzip,statistics
from pathlib import Path
path=Path('Builds/QA/quayRidgeProbe')
def load(p):return list(csv.DictReader(p.open()))
r=load(path/'frames.csv')
t=load(path/'trace.csv')
def states(rows):return [[v for k,v in row.items() if k!='ms'] for row in rows]
assert states(r)==states(load(Path('Builds/QA/highDayA/frames.csv'))) and len(t)==len(r)==12722
for name in ['trace','frames']:
 with gzip.GzipFile("Evidence/Banks/ridge-"+name+".csv.gz","wb",mtime=0) as f:f.write((path/(name+'.csv')).read_bytes())
gaps=[(float(b['ms'])-float(a['ms']),int(b['frame']),row['x'],row['z'],b['focus'],int(b['gc'])-int(a['gc']),int(b['draws'])) for a,b,row in zip(t,t[1:],r[1:])]
print('PASS',len(r),'Wave 16 highDayA states excluding ms. Unfocused samples',sum(row['focus']=='False' for row in t))
dt=sorted(v[0] for v in gaps)
print('FPS mean median p95 p99 worst ms',*[round(x,3) for x in (1000/statistics.mean(dt),statistics.mean(dt),statistics.median(dt),dt[int(.95*len(dt))],dt[int(.99*len(dt))],dt[-1])])
print('Longest (ms, frame, x, z, focus, collections, draws)')
for g in sorted(gaps,reverse=True)[:6]:print(g)
print('Max near the earlier hitch',max(g for g in gaps if abs(float(g[2])-71)<5 and abs(float(g[3])-704)<5))
PY
