from pathlib import Path
import csv,statistics as st
for name in ['highTrace','highQuiet','highReverse']:
 rows=list(csv.DictReader(open('Builds/QA/'+name+'/trace.csv')))
 dt=[float(b['ms'])-float(a['ms']) for a,b in zip(rows,rows[1:])]
 print(name,len(dt),'intervals, focus lost',sum(r['focus']=='False' for r in rows),'frames, collections', [b['frame'] for a,b in zip(rows,rows[1:]) if b['gc']!=a['gc']])
 a=sorted(dt)
 print('FPS, mean, median, p95, p99, worst',*[round(t,3) for t in (1000/st.mean(a),st.mean(a),st.median(a),a[int(len(a)*.95)],a[int(len(a)*.99)],a[-1])])
 print('longest (frame, duration, draws)',sorted([(i+2,round(t,3),rows[i+1]['draws']) for i,t in enumerate(dt)],key=lambda k:-k[1])[:6])
 print('frames 7734–7742',*[round(t,3) for t in dt[7732:7741]])
