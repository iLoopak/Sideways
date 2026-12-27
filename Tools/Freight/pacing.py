"""Unfiltered Freight Loop frame intervals. No stills or video during the timed run."""
import csv, statistics, sys
with open(sys.argv[1]) as f:
    rows=list(csv.DictReader(f))
race=[r for r in rows if int(r['ticks'])>=0]
ticks=[int(r['ticks']) for r in race]
assert ticks[0]<=12 and all(0<b-a<=3 for a,b in zip(ticks,ticks[1:]))
ms=[float(r['ms']) for r in race]
dt=sorted(b-a for a,b in zip(ms,ms[1:]))
print(len(dt),'intervals, after start input through result, no exclusions')
print('%.2f fps, %.3f mean, %.3f median, %.3f p95, %.3f p99, %.3f max ms'%(1000/statistics.mean(dt),statistics.mean(dt),statistics.median(dt),dt[int(.95*len(dt))],dt[int(.99*len(dt))],dt[-1]))
assert int(race[-1]['sector'])==5
assert all(float(r['impact'])==int(r['gravel'])==int(r['restarts'])==0 for r in race)
for s in range(1,6):
    row=next(r for r in race if int(r['sector'])==s)
    print(s,round(int(row['ticks'])/180,3),'s',row['points'],'points')
