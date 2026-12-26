"""Summarize a production-camera drive, excluding snapshot capture runs."""
import csv, sys, statistics
rows=list(csv.DictReader(open(sys.argv[1])))
assert all(float(r['dt'])>0 for r in rows)
def profile(records):
    timings=sorted(float(r['dt'])*1000 for r in records)
    print(f"{len(timings)} frames, {1000/statistics.mean(timings):.2f} fps, p50 p95 p99 ms",*[round(timings[int(q*len(timings))],2) for q in [.5,.95,.99]])
profile(rows)
for k in range(1+max(int(r['phase']) for r in rows)):
    span=[r for r in rows if int(r['phase'])==k]
    if not span:continue
    miles=sum(float(r['speed'])*min(.0667,float(r['dt'])) for r in span)
    sliding=sum(float(r['dt']) for r in span if 15<abs(float(r['slip']))<65 and float(r['speed'])>5)
    print(f"{k:02} {miles:5.1f} m, peak {3.6*max(float(r['speed']) for r in span):4.1f} km/h, slide {sliding:.1f} s, minimum gap {min(float(r['gap']) for r in span[1:]):.2f} m",end='   ')
    profile(span)
