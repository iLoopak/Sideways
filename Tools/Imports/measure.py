import numpy as np
for i in range(5):
 a=np.load('Builds/QA/ImportStudy/%d.npy'%i)
 x,y,z=a.T
 if i==2:a=a[y>-.35];x,y,z=a.T
 print(i,np.round(a.min(0),4),np.round(a.max(0),4))
 for s in (-1,1):
  p=a[(z<.012)&(y*s>.04)]
  print('wheel',np.round(np.percentile(p,[2,50,98],0),4).flatten())
 print('body',np.round(np.percentile(abs(x[(z>.14)&(z<.19)]),[50,90,98]),4))
