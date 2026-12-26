"""Generate an offline session viewer from completed Unity player traces."""
import json
from pathlib import Path
from analyze import frames
from itertools import groupby

root=Path(__file__).resolve().parents[2]
evidence=root/'Evidence'/'Continuous'
evidence.mkdir(exist_ok=True)
data=[]
for name in ['continuous','verify','forest']:
    src=root/'Builds'/'QA'/name
    samples=[]
    laps=[]
    target=0
    score=0
    for lap,rows in groupby(frames(src/'drive.csv'),lambda r:int(r.lap)):
        for r in rows:
            if r.ticks>=target:
                samples.append([round(r.elapsed,2),round(r.ticks/180,2),round(r.x,2),round(r.z,2),round(r.speed*3.6),round(r.slip),int(r.distance),int(r.hand),int(r.points),int(15<=abs(r.slip)<=65 and r.speed>5)])
                target+=36
        laps.append(round(r.points-score))
        score=r.points
    laps.pop()
    data.append(dict(path=samples,laps=laps,metres=round(r.distance),ticks=int(r.ticks),frames=int(r.frame),elapsed=round(r.elapsed)))
template=Path(__file__).with_name('viewer.html').read_text()
(evidence/'Drive.html').write_text(template.replace('/*DATA*/',json.dumps(data,separators=(',',':'))))
