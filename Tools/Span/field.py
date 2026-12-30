"""Audit the new clips and interruption test with the existing trajectory checks."""
from pathlib import Path
src=Path('Tools/Chain/field.py').read_text().split("for n,v in ")[0]
exec(src.replace('Evidence/Chain','Evidence/Span').replace('stageDrop','spanClose').replace('stageGold','spanGold').replace('stageMain','spanStay').replace('stageFinal','spanCommit'))
for n,v in [('Gold','shots=2 route=1 result=1'),('Hold','route=2 shots=0'),
            ('Stay','route=2 misses=2'),('Close','hits=1 self=0'),
            ('Self','self=1'),('Commit','route=1 result=2')]:
    race('span'+n,v)
def rows(name):
    with Path('Builds/QA',name,'stage.csv').open() as f:
        return [[a[k] for k in ('tick','x','z','slip','speed','charge','shots','rate','iva','radek','turn','steer','ivaX','radekX','gate')] for a in csv.DictReader(f)]
a,b,prior=map(rows,('spanGold','spanHold','stageGold'))
n=next(i for i,row in enumerate(a) if row[6]=='1')
assert n>0 and a[:n]==b[:n]==prior[:n]
print('PASS identical pre-decision inputs, field and charge',n,'samples',a[n-1])
print('Trigger through bridge • prior and revised trajectories equal',a==prior)
for name in ['spanGold','spanHold','spanClose','spanStay','spanCommit']:
    r=rows(name)
    assert sorted(set(int(x[-1]) for x in r))==list(range(11))
    print(name,'all ordered gates',*[next(int(x[0]) for x in r if int(x[-1])==i) for i in range(1,11)])
stop=Path('Logs/spanReset.log').read_text()
assert 'PASS interrupted\n' in stop and 'FAIL' not in stop
print(*[l for l in stop.splitlines() if l.startswith('PASS ')],sep='\n')
