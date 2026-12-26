"""Fail if an instrumented player run ended early or broke continuity."""
import sys
from pathlib import Path
from statistics import median
from datetime import datetime
from analyze import frames
from entries import entries

def check(folder):
    pulls=list(entries(Path(folder)/'drive.csv'))
    folder=Path(folder)
    duration=int((folder/'time').read_text())
    done=(folder/'done').read_text().split()
    moving,drift,slow,reverse,close=0,0,0,0,0
    hits=contacts=n=0
    max_jump=max_delay=max_ticks=0
    times=[]
    prev=None
    for r in frames(folder/'drive.csv'):
        if not prev:
            first=r
            assert r.ticks==0 and r.distance==0
        else:
            assert r.ticks>=prev.ticks and r.elapsed>prev.elapsed and r.distance>=prev.distance
            assert r.delta<=r.distance-prev.distance+.002
            max_delay=max(max_delay,r.elapsed-prev.elapsed)
        assert not r.skipped and not r.resets and r.mode==4
        max_jump=max(max_jump,r.delta)
        max_ticks=max(max_ticks,round(180*r.step))
        if r.elapsed>3:
            times.append((r.elapsed-prev.elapsed)*1000)
        if r.speed>1:
            moving+=r.step
        if r.speed>5 and 15<=abs(r.slip)<=65:
            drift+=r.step
        if r.z>159 and r.speed<1:
            slow+=r.step
        if r.z>159 and abs(r.slip)>90 and r.speed>1:
            reverse+=r.step
        if r.gap<.3:
            close+=r.step
        contacts+=r.hit>0
        hits+=r.hit>1
        n+=1
        prev=r
    assert r.elapsed>=duration and r.ticks>=180*duration
    assert int(done[3])==r.ticks and float(done[5])==r.distance
    span=(datetime.fromisoformat(r.utc[:-1])-datetime.fromisoformat(first.utc[:-1])).total_seconds()
    assert abs(span-(r.elapsed-first.elapsed))<.1
    print(folder.name,first.utc,r.utc)
    print(f'{span:.3f}s UTC span, {r.elapsed:.3f}s stopwatch, {int(r.ticks)} physics steps, {n} consecutive frames')
    print(f'{r.distance:.3f}m, {int(r.lap)} full loops, {moving:.2f}s over 1 m/s, {drift:.2f}s drifting')
    print(f'Summit under 1 m/s {slow:.2f}s, summit reversing above 1 m/s {reverse:.2f}s')
    print(f'0 restarts, 0 events, {contacts} contact frames, {hits} above 1 m/s, {close:.2f}s within 30 cm')
    print(f'Max position delta {max_jump:.3f}m, max wall gap {max_delay:.3f}s including launch, max steps/frame {max_ticks}')
    times.sort()
    print('Stopwatch frame ms after 3s p50/95/99/max',*[round(times[int(q*(len(times)-1))],2) for q in (.5,.95,.99,1)])
    for zone in ['pass','summit','river']:
        # A river pull starts in the yard. Classify by where the car ends up.
        runs=[pull for pull in pulls if pull[-1].zone==zone]
        if runs:
            print(zone,len(runs),'pulls, median peak deg',round(median(max(abs(a.slip) for a in v) for v in runs),2))
    print()

if __name__=='__main__':
    for folder in sys.argv[1:]:
        check(folder)
