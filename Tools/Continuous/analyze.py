"""Read the Unity player telemetry, including a live run with a partial last line."""
import csv, math, sys, statistics
from collections import defaultdict
from types import SimpleNamespace

def frames(path):
    with open(path) as src:
        reader = csv.reader(src)
        keys = next(reader)
        prev = None
        for row in reader:
            if len(row) != len(keys) or not row[-1]:
                continue
            r = SimpleNamespace(utc=row[0], **dict(zip(keys[1:],map(float,row[1:]))))
            r.step = (r.ticks - prev.ticks)/180 if prev else 0
            r.change = r.points - prev.points if prev else 0
            r.delta = math.hypot(r.x-prev.x,r.z-prev.z) if prev else 0
            r.skipped = r.frame-prev.frame-1 if prev else 0
            r.zone = ('summit' if r.z>159 else 'pass' if r.z>28 else 'river' if r.z<-26 else
                      'east' if r.x>39 else 'west' if r.x<-39 else 'works')
            yield r
            prev = r

def summary(rows):
    duration = sum(r.step for r in rows)
    def span(test):
        return sum(r.step for r in rows if test(r))
    drift = span(lambda r: 15<=abs(r.slip)<=65 and r.speed>5)
    pts = sum(r.change for r in rows)
    return (f"{duration:7.1f} {drift:6.2f} {span(lambda r:r.speed<1):6.2f} "
            f"{span(lambda r:r.hand):5.2f} {sum(r.hit>1 for r in rows):4} "
            f"{span(lambda r:r.gap<.3):5.2f} {pts:8.1f} {pts/max(drift,.01):6.1f}")

def report(path):
    zones,laps = defaultdict(list),defaultdict(list)
    times=[]
    moves=skips=resets=other=0
    last_time=0
    for r in frames(path):
        zones[r.zone].append(r)
        laps[int(r.lap)].append(r)
        times.append((r.elapsed-last_time)*1000)
        last_time=r.elapsed
        moves=max(moves,r.delta)
        skips+=abs(r.skipped)
        resets=max(resets,r.resets)
        other+=r.mode!=4
    times.sort()
    print(f"{r.elapsed:.3f}s wall, {r.ticks:.0f} ticks, {r.distance:.1f}m, {len(times)} samples, {resets} resets, {other} event frames, {skips} frame gaps, max step/frame {moves:.3f}m")
    print("stopwatch frame ms p50/95/99/max",*[round(times[int(q*(len(times)-1))],2) for q in (.5,.95,.99,1)])
    print("group    seconds  drift   slow  hand hits close   points  pts/d")
    for group in (zones,laps):
        for k,rows in group.items():
            print(f"{str(k):8}",summary(rows))
if __name__ == '__main__':
    report(sys.argv[1])
