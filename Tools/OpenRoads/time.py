"""One fixed input series. Record frame times before opening any captures."""
import csv, gzip, statistics as stats
from pathlib import Path
out=Path('Evidence/OpenRoads')
def read(name,part):
    f=Path('Builds/QA',name,part+'.csv')
    with gzip.GzipFile(out/(name+'-'+part+'.csv.gz'),'wb',mtime=0) as g:g.write(f.read_bytes())
    return list(csv.DictReader(f.open()))
def summary(delta):
    d=sorted(delta)
    return ' '.join(f'{v:.3f}' for v in (1000/stats.mean(d),stats.median(d),d[int(len(d)*.95)],d[int(len(d)*.99)],d[-1]))
prior=None
print("1280 x 800 Metal • equipped Runa • night rain • no pixel reads")
print("interval   FPS   median   p95   p99   maximum (ms)")
for name in ['atlasPre','atlasControl','atlasPost','atlasPin']:
    log=Path('Logs',name+'.log').read_text()
    assert 'FAIL' not in log and 'Exception' not in log and 'PASS return' in log
    f=read(name,'frames')
    t=read(name,'trace')
    assert len(t)==len(f)
    state=[tuple(v for k,v in row.items() if k!='ms') for row in f]
    if prior is not None:assert state==prior
    prior=state
    d=[float(b['ms'])-float(a['ms']) for a,b in zip(t,t[1:])]
    print('\n'+name, len(f),'samples')
    for label,values in {'full':d,'warm':d[599:],'viaduct':d[2039:2699],'bow':d[2999:3959],'lock':d[4979:5699]}.items():
        print(label,summary(values))
    print(next(l for l in log.splitlines() if l.startswith('GfxDevice:')))
    print('Mean draws %.2f'%stats.mean(int(r['draws']) for r in t),'focus losses',sum(r['focus']=='False' for r in t),'collections',int(t[-1]['gc'])-int(t[0]['gc']))
    print(*[s for s in log.splitlines() if s.startswith(('COST ','RUN '))],sep='\n')
    def note(i):
        r=t[i]; prev=t[i-1]
        return 'frame %s dt %.2f input %.1f pre-input %.2f camera %.2f gc +%s'%(r['frame'],d[i-1],float(r['input']),float(r['input'])-float(prev['frameEnd']),float(r['end'])-float(r['begin']),int(r['gc'])-int(prev['gc']))
    print('Peak',note(d.index(max(d))+1))
    early=[i for i in range(1,len(t)) if 11700<float(t[i]['input'])<12900]
    if early:print('Around 12.2s',note(max(early,key=lambda i:d[i-1])))
print('\nPASS identical non-clock samples in all four runs')
print("1280 x 800 • Vela stationary at hub • 150 frames warm per view, then 900 intervals")
for name in ['atlasMeter','atlasCheck','atlasSwitch','atlasActive','atlasActiveReverse']:
    if not Path('Builds/QA',name,'drive.csv').exists():continue
    print(name)
    for view in ('map','overview','navigator','drive'):
        t=read(name,view)
        assert len(t)==901
        d=[float(b['ms'])-float(a['ms']) for a,b in zip(t,t[1:])]
        start,end=int(t[0]['bytes']),int(t[-1]['bytes'])
        allocation='unavailable' if end==start==0 else f'{(end-start)/len(d):.1f}'
        if 'alloc' in t[0]:
            data=[int(r['alloc']) for r in t[1:]]
            if max(data)>0:allocation=f'{stats.mean(data):.1f} (GC Allocated In Frame, whole player)'
            live=[int(r['used']) for r in t]
            if max(live)>0:
                growth=[b-a for i,(a,b) in enumerate(zip(live,live[1:])) if t[i]['gc']==t[i+1]['gc']]
                print('Mono used range',min(live),max(live),'bytes, median delta excluding collection intervals',stats.median(growth))
        print(view,summary(d),'draws %.1f'%stats.mean(int(r['draws']) for r in t),
              'focus losses',sum(r['focus']=='False' for r in t),
              'collections',int(t[-1]['gc'])-int(t[0]['gc']),
              'main thread bytes/interval',allocation,'over 25ms',sum(v>25 for v in d))
