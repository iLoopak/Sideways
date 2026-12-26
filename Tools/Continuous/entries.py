"""Measure handbrake response for the first 1.2 seconds after each pull."""
import sys
from analyze import frames
def entries(path):
    last=0
    pull=[]
    for r in frames(path):
        if r.hand and not last:
            pull=[r]
        elif pull:
            pull.append(r)
            if r.ticks-pull[0].ticks>=216:
                yield pull
                pull=[]
        last=r.hand

if __name__=='__main__':
    print("time zone z speed hand(s) peak(deg) band(s) gap(m) points")
    for rows in entries(sys.argv[1]):
        r=rows[0]
        print(f"{r.elapsed:.1f} {r.zone} {r.z:.1f} {r.speed:.1f} {sum(a.step*a.hand for a in rows):.2f} {max(abs(a.slip) for a in rows):.2f} {sum(a.step for a in rows if 15<=abs(a.slip)<=65 and a.speed>5):.2f} {min(a.gap for a in rows):.2f} {rows[-1].points-r.points:.1f}")
