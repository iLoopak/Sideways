from pathlib import Path
import csv,gzip,statistics
for suffix in ['Warm','A','B','C']:
 for mode in ['Old','Day','Rain']:
  name='quay'+mode+suffix
  path=Path('Builds/QA',name)
  src=path/'trace.csv'
  if not src.exists():
   print(name,'no focus trace')
   continue
  frames=list(csv.DictReader((path/'frames.csv').open()))
  trace=list(csv.DictReader(src.open()))
  assert len(trace)==len(frames)
  with gzip.GzipFile("Evidence/Banks/"+name+"-trace.csv.gz","wb",mtime=0) as f:f.write(src.read_bytes())
  diff=[float(b['ms'])-float(a['ms']) for a,b in zip(trace,trace[1:])]
  i=diff.index(max(diff))+1
  print(name,'unfocused',sum(row['focus']=='False' for row in trace),'longest ms',round(max(diff),3),'frame',i+1,frames[i]['x'],frames[i]['z'],'focus before/after',trace[i-1]['focus'],trace[i]['focus'],'GC delta',int(trace[i]['gc'])-int(trace[i-1]['gc']))
  if max(diff)>200:
   for j in range(i-3,i+4):print(trace[j],round(diff[j-1],3))
   for part in [diff[:i-1],diff[i:]]:
    print('intervals',len(part),'FPS, median and p95 ms',*[round(t,3) for t in (1000/statistics.mean(part),statistics.median(part),sorted(part)[int(.95*len(part))])])
