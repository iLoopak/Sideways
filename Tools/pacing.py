"""Summarize warm foreground player frame intervals in seconds."""
import csv, statistics, sys
with open(sys.argv[1]) as file:
    rows = [r for r in csv.reader(file) if r[0] != "time"]
for start, stop in [(0, 25), (25, 43), (0, 43)]:
    group = [r for r in rows if start < float(r[0]) <= stop]
    if not group:
        continue
    samples = sorted(float(r[1]) * 1000 for r in group)
    print(f"{start}-{float(group[-1][0]):.1f}s  {len(samples)} frames  {1000/statistics.mean(samples):.2f} fps")
    print("p50 p95 p99 (ms)", *[round(samples[int(len(samples)*q)],2) for q in [.5,.95,.99]])
