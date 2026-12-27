import csv, sys, statistics as st
from pathlib import Path
src=Path(sys.argv[1])
assert (src/'done').exists()
prev=None
gaps=[];contacts=[];forest=river=idle=longest=stop=0
minflow=100;minmoving=100;headway=100;closeTime=0
with (src/'drive.csv').open() as f:
    for i,r in enumerate(csv.DictReader(f)):
        assert r['mode']=='4' and r['resets']=='0' and r['flowTicks']==r['ticks']
        assert int(r['enabled'])>0 and (int(r['contacts'])==0 or r['pending']=='True' or r['marked']=='True')
        t=float(r['elapsed'])
        if not prev:
            first=r;prev=r
            assert int(r['ticks'])==0
            continue
        assert int(r['frame'])==int(prev['frame'])+1 and int(r['ticks'])>=int(prev['ticks'])
        assert int(r['contacts'])>=int(prev['contacts']) and float(r['loss'])>=float(prev['loss'])
        dt=t-float(prev['elapsed'])
        assert dt>0
        gaps.append(dt*1000)
        if r['contacts']!=prev['contacts']:
            contacts.append((len(gaps)-1,r))
        if float(r['speed'])<.5:
            stop+=dt;idle+=dt;longest=max(longest,stop)
        else:stop=0
        if float(r['z'])>30:forest+=dt
        if float(r['z'])< -29:river+=dt
        if float(r['closest'])<10:closeTime+=dt
        minflow=min(minflow,int(r['enabled']))
        minmoving=min(minmoving,int(r['moving']))
        headway=min(headway,float(r['minHeadway']))
        prev=r
assert t>=1800 and int(r['ticks'])>=324000 and contacts and forest>0 and river>0
def stats(label,seq):
    a=sorted(seq)
    print('%s n=%d mean %.2f p95 %.2f p99 %.2f max %.2f ms'%(label,len(a),st.mean(a),a[int(.95*len(a))],a[int(.99*len(a))],a[-1]))
print(first['utc'],'to',r['utc'])
print((src/'done').read_text())
print(i+1,'consecutive frames,',r['lap'],'laps, no restarts or traffic discontinuities')
print('Forest %.1fs, riverside %.1fs, within 10m of traffic %.1fs'%(forest,river,closeTime))
print('Below 0.5 m/s %.1fs total, longest %.1fs'%(idle,longest))
print('Minimum active',minflow,'moving',minmoving,'minimum civilian spacing on lane',headway,'m')
print('Incidents',len(contacts),'civilian',sum(v['civilian']=='True' for _,v in contacts),'final loss',r['loss'])
print('Effective %.2f fps'%(i/t))
stats('All intervals including warm-up and screenshots',gaps)
stats('After first 120 frames, including screenshots',gaps[120:])
stats('Contact', [gaps[j] for j,_ in contacts])
stats('Contact through +12, worst per incident',[max(gaps[j:j+13]) for j,_ in contacts])
for j,v in contacts:
    print(v['elapsed'],v['area'],'civilian',v['civilian'],'loss',v['loss'],'%.2f ms'%gaps[j])
