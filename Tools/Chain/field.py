"""Audit scripted native results, trajectory separation, control and recovery."""
import csv, gzip, re
from pathlib import Path
out=Path('Evidence/Chain')

def race(name,expected):
    txt=Path('Logs',name+'.log').read_text()
    assert 'FAIL' not in txt and 'Exception' not in txt
    lines=[x.rstrip() for x in txt.splitlines() if x.startswith(('TRIGGER ','TOTAL ','FIELD ','PASS ','AUDIO '))]
    verdict=next(l for l in lines if l.startswith('TOTAL '))
    assert all(x in verdict for x in expected.split()),verdict
    assert len([l for l in lines if l.startswith('PASS ')])>=11
    print('\n'+name,*lines,sep='\n')
    path=Path('Builds/QA',name,'stage.csv')
    rows=list(csv.DictReader(path.open()))
    if name not in ['stageSmall','stageWide','stageStay','stageLoss']:
        with gzip.GzipFile(out/(name+'-stage.csv.gz'),'wb',mtime=0) as g:g.write(path.read_bytes())
    assert all(r['gravel']=='False' for r in rows),name
    xs=[float(min(rows,key=lambda r:abs(float(r[z])-602))[x]) for x,z in [('x','z'),('ivaX','iva'),('radekX','radek')]]
    branch=[int(re.search('branch=(.)',l).group(1)) for l in lines if l.startswith('FIELD ')]
    assert [1 if x<56 else 2 for x in xs]==branch
    print('Gate 8 x • player / Iva / Radek',*xs)
    if name in ['stageFinal','stageMain','stageDrop']:assert max(xs)-min(xs)>16
    if 'shots=2' in verdict:
        for i in [1,2]:
            start=next(k for k,r in enumerate(rows) if int(r['shots'])==i)
            a,b=rows[start-1:start+1]
            assert abs(float(a['charge'])-float(b['charge'])-(3-i))<.10
            print('Spend at tick',a['tick'],'z',a['z'],'charge',a['charge'],'to',b['charge'])
            slow=[r for r in rows if int(r['shots'])==i and float(r['rate'])<=.31]
            assert 40<len(slow)<49 and len(set(v['steer'] for v in slow))>1
            def span(k):
                values=[float(v[k]) for v in slow]
                return k+' %.3f…%.3f'%(min(values),max(values))
            print('Rate ≤ .31',len(slow),'samples',span('turn'),span('steer'),span('speed'))
    if name=='stageDrop':
        first=next(j for j,r in enumerate(rows) if int(r['burst'])>0)
        speed=[float(v['ivaSpeed']) for v in rows[first:]]
        assert min(speed)<1 and max(speed[speed.index(min(speed)):])>10
        print('Iva after contact • slowest %.3f m/s • peak after recovery %.3f m/s'%(min(speed),max(speed[speed.index(min(speed)):])))
    if name in ['stageDrop','stageGold','stageMain']:
        fields=[int(re.search(r'finish=(\d+)',l)[1]) for l in lines if l.startswith('FIELD ')]
        assert min(fields)>0
        def dist(v,i,j):
            x,z=('x','ivaX','radekX'),('z','iva','radek')
            return ((float(v[x[i]])-float(v[x[j]]))**2+(float(v[z[i]])-float(v[z[j]]))**2)**.5
        clearance=min(dist(v,i,j) for i in range(2) for j in range(i+1,3) for v in rows if int(v['tick'])>=max(fields[i],fields[j]))
        print('Minimum centre distance between classified cars %.2f m'%clearance)
        assert clearance>2

for n,v in [('Gold','shots=2 route=1 result=1'),('Final','shots=2 route=1 result=2'),
            ('Main','route=2 misses=2'),('Drop','hits=1 self=0'),('Idle','route=2 shots=0'),
            ('Self','self=1'),('Loss','result=2'),('Small','shots=2'),('Wide','shots=2')]:
    race('stage'+n,v)
