"""Report wall time separately from the fixed game clock. Capture is always off."""
import csv, gzip, re, statistics as stats
from pathlib import Path
out=Path('Evidence/Chain')

def read(name,part):
    f=Path('Builds/QA',name,part+'.csv')
    if not name.startswith('atlas'):
        with gzip.GzipFile(out/(name+'-'+part+'.csv.gz'),'wb',mtime=0) as g:
            g.write(f.read_bytes())
    return list(csv.DictReader(f.open()))

def signatures(rows,exclude):
    return [tuple(v for k,v in row.items() if k not in exclude) for row in rows]

def report(label,t,lo=1,hi=None):
    if hi is None:hi=len(t)
    lo=max(lo,1)
    def delta(i):return float(t[i]['ms'])-float(t[i-1]['ms'])
    d=sorted(delta(i) for i in range(lo,hi))
    print('%-15s %4d'%(label,len(d)),*(f'{v:8.3f}' for v in (1000/stats.mean(d),stats.median(d),d[int(len(d)*.95)],d[int(len(d)*.99)],d[-1])))
    return max(range(lo,hi), key=delta)

def detail(t,i,label):
    a,b=t[i-1],t[i]
    pre=float(b['input'])-float(a.get('frameEnd',a['ms']))
    print('%s frame %s dt %.2f input %.1f pre-input %.2f camera %.2f gc +%s'%(label,b['frame'],float(b['ms'])-float(a['ms']),float(b['input']),pre,float(b['end'])-float(b['begin']),int(b['gc'])-int(a['gc'])))

def counters(t):
    print('Mean draws %.2f'%stats.mean(int(v['draws']) for v in t[1:]),'focus losses',sum(v['focus']=='False' for v in t),'collections',int(t[-1]['gc'])-int(t[0]['gc']))
    if 'used' in t[0]:
        live=[int(v['used']) for v in t]
        growth=[b-a for i,(a,b) in enumerate(zip(live,live[1:])) if t[i]['gc']==t[i+1]['gc']]
        print('Mono used range',min(live),max(live),'bytes, median delta excluding collection intervals',stats.median(growth))
    if 'alloc' in t[0]:
        print('Allocation counter max',max(int(r['alloc']) for r in t[1:]),'thread bytes delta',int(t[-1]['bytes'])-int(t[0]['bytes']))
    if 'input' in t[0]:
        window=[i for i in range(1,len(t)) if 11700<float(t[i]['input'])<12900]
        if window:detail(t,max(window,key=lambda i:float(t[i]['ms'])-float(t[i-1]['ms'])),'Startup probe')

def log(name):
    txt=Path('Logs',name+'.log').read_text()
    assert 'FAIL' not in txt and 'Exception' not in txt and 'Apple M2' in txt,name
    return txt

print('1280 × 800 • Metal • wall-clock intervals • no readback')
print('Range            n      FPS   median      p95      p99      max (ms)')
print('Vela 240 Club • ABBA • 600 moving frames discarded for warm figures')
prior={}
for name,active in [('stageClock',False),('stageLoaded',True),('stageRepeat',True),('stagePlain',False)]:
    txt=log(name)
    print('\n'+name)
    t=read(name,'stage')
    sig=signatures(t,{'ms','input','begin','end','draws','gc','used','focus'})
    if active in prior:
        assert sig==prior[active]
        print('PASS repeated field telemetry matches')
    prior[active]=sig
    go=next(i for i,v in enumerate(t) if int(v['tick'])>=0)
    detail(t,report('whole',t),'Peak')
    report('warm',t,go+600)
    counters(t)
    def at(tick):return next(i for i,v in enumerate(t) if int(v['tick'])>=tick)
    report('ridge',t,at(1600),at(3050))
    if active:
        timber,stone=map(int,re.search('TRIGGER timber=(\\d+) stone=(\\d+)',txt).groups())
        for label,tick in [('breach',timber+87),('rockfall',stone+207)]:
            detail(t,report(label,t,at(tick-60),at(tick+61)),label)
    print(next(l for l in txt.splitlines() if l.startswith('TOTAL ')))
n=next(i for i,r in enumerate(prior[True]) if r[7]=='1')
assert n>0 and prior[True][:n]==prior[False][:n]
print('PASS first',n,'samples before first trigger identical across ABBA')

print('\nWave 22b control vs candidate • fitted Runa, night rain, pinned Two Banks')
prev=None
for name in ['atlasPin','s23Pin']:
    print(name)
    f=read(name,'frames')
    t=read(name,'trace')
    assert len(t)==len(f)
    sig=signatures(f,{'ms'})
    if prev:assert prev==sig
    prev=sig
    detail(t,report('whole',t),'Peak')
    report('warm',t,600)
    counters(t)
    print(*[s for s in log(name).splitlines() if s.startswith(('COST ','RUN '))],sep='\n')
print('PASS identical non-clock values in all',len(prev),'samples')
print('\nMap probe • Wave 22b vs candidate • 150 warm then 900 intervals per view')
for name in ['atlasActive','atlasActiveReverse','s23Map','s23MapReverse','s23MapRepeat']:
    print(name)
    for view in ('map','overview','navigator','drive'):
        if not Path('Builds/QA',name,view+'.csv').exists():
            print(view,'not recorded')
            continue
        t=read(name,view)
        assert len(t)==901
        i=report(view,t)
        print('Over 25 ms',sum(float(b['ms'])-float(a['ms'])>25 for a,b in zip(t,t[1:])),
              'peak interval',i,'gc +'+str(int(t[i]['gc'])-int(t[i-1]['gc'])))

        counters(t)
