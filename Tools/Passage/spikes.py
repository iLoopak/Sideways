from pathlib import Path
import csv
rows={}
peaks=set()
for suffix in 'ABC':
    for side in ['Pre','Post']:
        name='passage'+side+suffix
        t=list(csv.DictReader(Path('Builds/QA',name,'trace.csv').open()))
        rows[name]=t
        for a,b in zip(t,t[1:]):
            if float(b['ms'])-float(a['ms'])>=32:peaks.add(int(b['frame']))
print('Frame intervals >=32 ms in any capture-free run, plus matched samples.')
for n in sorted(peaks):
    print('\nFrame',n,'| total / pre-input / input to camera begin / camera span / local max ±30 (ms) / collected / focus')
    for name,t in rows.items():
        a,b=t[n-2:n]
        around=range(max(1,n-31),min(len(t),n+30))
        m=max(float(t[i]['ms'])-float(t[i-1]['ms']) for i in around)
        print(name,*['%.3f'%v for v in (float(b['ms'])-float(a['ms']),float(b['input'])-float(a['frameEnd']),float(b['begin'])-float(b['input']),float(b['end'])-float(b['begin']),m)],int(b['gc'])-int(a['gc']),b['focus'])
