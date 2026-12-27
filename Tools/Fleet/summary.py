from pathlib import Path
import csv, json, statistics, sys
output=Path('Evidence/Fleet')
def read(path):
    with path.open() as f:return list(csv.DictReader(f))
data=read(output/'Inputs.csv')
records=read(output/'Measures.csv')
cars=['Vela','Pico','Regent','Strix','RS']
ids=['240','pico','regent','strix','RS']
angles=[[float(row['angle']) for row in data if row['id']==name] for name in ids]
assert len(records)==5 and all(len(row)==300 for row in angles)
html="""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Sideways / Fleet</title>
<style>
*{box-sizing:border-box}body{max-width:1080px;margin:auto;padding:3%;background:#0d1920;color:#e8f4f4;font:16px/1.5 system-ui,sans-serif}
header,nav,section{display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap}
small{font-weight:bold;letter-spacing:.18em;color:#66edcb}h1{font-size:clamp(26px,4vw,47px);letter-spacing:-.04em;margin:4px 0}
a{color:#74ecd0}p{color:#b4c8d2}nav{gap:4px;margin:18px 0}
button{color:white;border:0;background:#20323f;padding:12px;flex:1;font:bold 15px system-ui;cursor:pointer;border-radius:4px}
button[aria-pressed=true]{color:#10202a;background:#74ecd0}
img,video{width:100%;border-radius:8px;display:block}
section>*{flex:1;min-width:280px}figure{margin:0}figcaption{padding:10px 0;color:#b4c8d2}
table{width:100%;text-align:right;border-collapse:collapse;white-space:nowrap}td,th{padding:10px;border-bottom:1px solid #244150}
td:first-child,th:first-child{text-align:left;font-weight:bold}th{font-size:13px;color:#b4c8d2}
article{overflow:auto}canvas{width:100%;background:#162632;border-radius:6px}
</style>
<header><div><small>SIDEWAYS &nbsp; / &nbsp; SVIT WORKS &nbsp; + &nbsp; 06</small><h1>Machines with character</h1></div><a href="Report.md">Test notes</a></header>
<nav></nav><div id="view"></div>
<h2>One steering reversal, five responses</h2>
<p>Full throttle from rest. Steer fully right at 1.4 seconds, then fully left at 3 seconds. Move over the plot to compare signed slip angles.</p>
<canvas width="1050" height="320"></canvas><p id="values"></p>
<article><table><thead><tr><th>Model</th><th>0–60 km/h</th><th>60–0</th><th>Initiate</th><th>Hold</th><th>Catch</th><th>Switch</th></tr></thead><tbody></tbody></table></article>
<p>The table combines separate runs on a flat test pad. Initiation and reversal use a 15° threshold. Catch measures time to return below 5°. Hold is the angle after ten seconds under power.</p>
<script>
const rows=MEASURES, curves=ANGLES, names=MODELS, colors=['#ff715d','#ffcd57','#68a5ff','#bbee4d','#5adcd2'];
const v=document.querySelector('#view'), cv=document.querySelector('canvas'), c=cv.getContext('2d');
const buttons=['Fleet','Pico 13','Regent 30','Strix GT'].map((label,i)=>{
 let b=document.createElement('button');document.querySelector('nav').append(b);b.textContent=label;
 b.onclick=()=>{buttons.forEach((t,j)=>t.setAttribute('aria-pressed',j===i));let n=names[i];
 v.innerHTML=i===0?'<img src="Lineup.jpg" alt="Five cars on the inspection floor">':
 `<section><figure><img src="${n}.jpg" alt="${label} garage"><figcaption>${label} · Pit Lane</figcaption></figure><figure><video controls playsinline preload="none" poster="${n}740.jpg" src="${n}.mp4"></video><figcaption>Riverside Rhythm · 14 seconds · <a href="${n}.mp4">Open film</a></figcaption></figure></section>`};return b});
buttons[0].click();
rows.forEach((r,i)=>{let a=Object.values(r);document.querySelector('tbody').insertAdjacentHTML('beforeend',`<tr><td style="color:${colors[i]}">${a[0]}</td><td>${a[1]} s</td><td>${a[2]} m</td><td>${a[4]} s</td><td>${a[5]}°</td><td>${a[6]} s</td><td>${a[7]} s</td></tr>`)});
function plot(k){
 c.clearRect(0,0,1050,320);c.font='16px system-ui';c.fillStyle='#b4c8d2';
 for(let i=-2;i<=2;i++){let y=148-i*54;c.fillText(i*25+'°',8,y+5);c.fillRect(56,y,970,.45)}
 for(let i=0;i<=10;i++)c.fillText(i+'s',53+96*i,300);
 curves.forEach((a,i)=>{c.strokeStyle=colors[i];c.lineWidth=2.6;c.beginPath();a.forEach((x,t)=>c.lineTo(56+t*3.2,148-x*2.16));c.stroke()});
 c.fillRect(56+k*3.2,18,1,253);
 document.querySelector('#values').innerHTML=(k/30).toFixed(2)+' s &nbsp; '+curves.map((a,i)=>`<span style="color:${colors[i]}">${rows[i].model} &nbsp;${a[k].toFixed(1)}°</span>`).join(' &nbsp; ');
}
cv.onpointermove=e=>plot(Math.max(0,Math.min(299,Math.round((e.offsetX*1050/cv.clientWidth-56)/3.2))));plot(108)
</script></html>"""
(output/'Fleet.html').write_text(html.replace('MEASURES',json.dumps(records)).replace('ANGLES',json.dumps(angles)).replace('MODELS',json.dumps(cars)))
if len(sys.argv)>1:
    trace=read(Path(sys.argv[1])/'drive.csv')
    for name in ids[1:4]:
        rows=[r for r in trace if r['model']==name]
        assert len(rows)>1200 and all(int(r['ticks'])==i*3 and int(r['frame'])==i for i,r in enumerate(rows))
        gaps=sorted(float(r['ms'])-float(rows[i-1]['ms']) for i,r in enumerate(rows) if i>=120 and all(abs(i-j)>5 for j in (240,510,740,1020)))
        print(name,len(rows),'frames, peak hit',max(float(r['hit']) for r in rows),
              '%.1f fps %.2f p95 %.2f p99 %.2f max ms'%(1000/statistics.mean(gaps),gaps[int(len(gaps)*.95)],gaps[int(len(gaps)*.99)],max(gaps)))
