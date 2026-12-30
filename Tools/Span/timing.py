"""Use the same probe clock and exclusions as the original release."""
from pathlib import Path
src=Path('Tools/Chain/time.py').read_text()
metrics=src.split('prior={}')[0].replace('Evidence/Chain','Evidence/Span').replace("name.startswith('atlas')","name.startswith('stage')")
exec(metrics)
for prefix in ('stage','span'):
    print('\n'+prefix+' • '+('3dac99b' if prefix=='stage' else 'folding crossing'))
    prior={}
    for suffix in ('Clock','Loaded','Repeat','Plain'):
        name=prefix+suffix
        txt=log(name)
        print(name)
        t=read(name,'stage')
        sig=signatures(t,{'ms','input','begin','end','draws','gc','used','focus'})
        active=suffix in ('Loaded','Repeat')
        if active in prior:
            assert sig==prior[active]
            print('PASS repeated field telemetry matches')
        prior[active]=sig
        go=next(i for i,v in enumerate(t) if int(v['tick'])>=0)
        detail(t,report('whole',t),'Peak')
        report('warm',t,go+600)
        counters(t)
        def at(tick):return next(i for i,v in enumerate(t) if int(v['tick'])>=tick)
        report('approach',t,at(3300),at(3670))
        report('fork',t,at(3700),at(4900))
        if active:
            opening,stone=map(int,re.search(r'TRIGGER (?:timber|bridge)=(\d+) stone=(\d+)',txt).groups())
            for label,tick in [('opening',opening+87),('rockfall',stone+207)]:
                detail(t,report(label,t,at(tick-60),at(tick+61)),label)
    n=next(i for i,r in enumerate(prior[True]) if r[7]=='1')
    assert n>0 and prior[True][:n]==prior[False][:n]
    print('PASS first',n,'samples before first trigger identical across ABBA')
    if prefix=='stage':
        old=prior
    else:
        assert old[False]==prior[False]
        print('PASS all',len(prior[False]),'non-triggered samples match Wave 23, including controls and field')
        compare=min(n,next(i for i,r in enumerate(old[True]) if r[7]=='1'))
        assert old[True][:compare]==prior[True][:compare]
        print('PASS common approach to earlier of the two activations',compare)
