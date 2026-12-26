import csv,sys,statistics
rows=list(csv.reader(open('Builds/QA/'+sys.argv[1]+'/run.csv')))[1:]
if not rows:exit()
d=sorted(float(r[1])*1000 for r in rows[30:])
if d:print(len(d),'frames',round(1000/statistics.mean(d),2),'fps',*[d[int(len(d)*q)] for q in [.5,.95,.99]])
print('time x z m/s rad yaw slip near score mode links')
t=0
for r in rows:
 if float(r[0])>=t:
  print(r[0],*r[2:]);t+=float(sys.argv[2]) if len(sys.argv)>2 else .5
