from pathlib import Path
import csv,sys,gzip
def read(n,file):
 p=Path('Builds/QA',n,file+'.csv')
 return list(csv.DictReader(p.open()))
def states(r):
 return [[v for k,v in row.items() if k!='ms'] for row in r]
for n in sys.argv[1:]:
 ridge=n.endswith('Ridge')
 f,t,c=[read(n,k) for k in ('frames','trace','cost')]
 base=read('surfNewProbeB' if ridge else 'finishplayHill1A','frames')
 assert len(f)==len(c)==len(t) and states(f)==states(base[:len(f)]),n
 assert not list(Path('Builds/QA',n).glob('*.png'))
 k=7740 if ridge else 384
 def delta(j):return float(t[j-1]['ms'])-float(t[j-2]['ms'])
 win=range(k-90,k+91)
 a=sorted(delta(j) for j in win)
 print(n,len(t),'matched | local p99 max',round(a[-2],3),round(a[-1],3),'focus losses',sum(r['focus']=='False' for r in t))
 for j in sorted({k,k-5,max(win,key=delta)}):
  row=t[j-1]
  times=[float(t[j-2]['frameEnd'])]+[float(row[q]) for q in ['input','begin','end','frameEnd']]
  print(j,round(delta(j),3),'partition',*[round(b-a,3) for a,b in zip(times,times[1:])],'draws',row['draws'],'slip live cursor marks gear visible verts triangles [offroad]',*list(c[j-1].values())[1:])
 if 'surveycost' in n:
  print('Visibility changes')
  for l in Path('Builds/QA',n,'visibility.csv').read_text().splitlines():
   if k-12<=int(l.split(',')[0])<=k+12:print(l)
 with gzip.GzipFile('Evidence/Depth/'+n+'.csv.gz','wb',mtime=0) as stream:
  for path in ['trace','cost']:
   for j,l in enumerate(Path('Builds/QA',n,path+'.csv').read_bytes().splitlines()):
    if not j or j in win:stream.write(l+b'\n')
