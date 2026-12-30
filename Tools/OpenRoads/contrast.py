"""Measure RGB pairs from the actual home footer. Select the most common
interior foreground and backing values, ignoring antialiased edge pixels."""
from collections import Counter
import subprocess as sp
from pathlib import Path
def pixels(path):
    return sp.check_output(['ffmpeg','-loglevel','error','-i',str(path),'-frames:v','1','-pix_fmt','rgb24','-f','rawvideo','-'])
def light(pixel):
    ch=[c/255 for c in pixel]
    return sum(k*(c/12.92 if c<=.04045 else ((c+.055)/1.055)**2.4) for k,c in zip([.2126,.7152,.0722],ch))
def pair(data,w,h,x0,x1,y0,y1,end="   "):
    k=min(w/1280,h/720)
    colors=Counter()
    for y in range(h+round(y0*k),h+round(y1*k)):
        for x in range(round(x0*k),round(x1*k)):
            i=3*(y*w+x)
            colors[data[i:i+3]]+=1
    bg=colors.most_common(1)[0][0]
    def contrast(fg):
        a,b=sorted([light(bg),light(fg)])
        return (b+.05)/(a+.05)
    fg=max((c for c,n in colors.items() if n>=8),key=contrast)
    r=contrast(fg)
    print(f'#{bg.hex()} #{fg.hex()} {r:.2f} to 1',end=end)
    assert r>=4.5
for name,w,h in [('mapWide',1920,1080),('mapHub',1280,800),('mapSmall',960,600)]:
    path=Path('Builds/QA',name,'Home.png')
    data=pixels(path)
    assert len(data)==w*h*3
    print(w,h,'Secondary • primary • confirm cap')
    pair(data,w,h,111,158,-54,-23)
    pair(data,w,h,1056,1220,-54,-23)
    pair(data,w,h,987,1030,-51,-28,"\n")
