"""Measure fixed dry asphalt regions in lossless Metal readbacks, excluding paint, kerfs and hard shadows."""
import statistics as st
import subprocess as sp
from pathlib import Path
w,h=192,128
print('8-bit luma, 192 x 128 px (bridge 192 x 64), upper-left origin. SD of 32 px block means / RMS within 4 px blocks')
for district,i,x,y in [('Factory',0,225,554),('Estate',2,225,554),('Quarry',3,225,554),('Bridge',5,810,200)]:
 h=64 if i==5 else 128
 print(district,'Close'+str(i),x,y)
 for version in ('surfBase','surface'):
  path=Path('Builds/QA',version+'Low1',f'Close{i}.png')
  buf=sp.check_output(['ffmpeg','-v','error','-i',path,'-vf',f'crop={w}:{h}:{x}:{y},format=gray','-f','rawvideo','-'])
  assert len(buf)==w*h
  def blocks(k):
   for j in range(0,h,k):
    for a in range(0,w,k):
     yield [buf[m*w+n] for m in range(j,j+k) for n in range(a,a+k)]
  print(version,round(st.pstdev(st.mean(b) for b in blocks(32)),3),round(st.mean(st.pvariance(b) for b in blocks(4))**.5,3))
