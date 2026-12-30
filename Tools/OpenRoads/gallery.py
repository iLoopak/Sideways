"""Publish original player output with a local contact sheet and a full-size viewer."""
from pathlib import Path
import subprocess as sp
root=Path('Evidence/OpenRoads')
qa=Path('Builds/QA')
names='Home Drive Map Overview Locked Duel Line LinesOverview Approach Proximity Grid Results Confirm Return Traffic Pause School Objective Career Quick Garage Workshop Records Settings Bindings Listening Bound'.split()
pictures={}
with (root/'Navigation.txt').open('w') as log:
    for label,folder in [('1280','mapHub'),('960','mapSmall'),('1920','mapWide'),('again','mapReturn'),('film','openFilm')]:
        lines=Path('Logs',folder+'.log').read_text()
        assert 'FAIL' not in lines and 'Exception' not in lines
        print('---',folder,file=log)
        print(*[s for s in lines.splitlines() if s.startswith('PASS ')],sep='\n',file=log)
        if label in ('again','film'):continue
        pictures[label]={name:qa/folder/(name+'.png') for name in names}
pictures['Before']={'Home':qa/'s22VerifySummit/Title.png','Routes':qa/'s22VerifySummit/Routes.png'}
for key,files in pictures.items():
    out=root/key
    out.mkdir(exist_ok=True)
    for name,file in files.items():
        sp.run(['ffmpeg','-loglevel','error','-y','-i',str(file),'-frames:v','1','-pix_fmt','yuvj444p','-q:v','2',str(out/(name+'.jpg'))],check=True)
tiles=['Home','Map','Proximity','Grid','Garage','Bindings','Pause','Results']
def sheet(pairs,filename):
    sp.run(['ffmpeg','-loglevel','error','-y','-protocol_whitelist','file,pipe','-f','concat','-safe','0','-i','pipe:0','-vf','scale=800:-2,tile=2x'+str(len(pairs)//2)+':padding=4:color=0x102126','-frames:v','1','-q:v','2',str(root/filename)],input=''.join("file 'file:"+str(f.resolve())+"'\n" for f in pairs).encode(),check=True)
sheet([pictures['1280'][name] for name in tiles],'Contact.jpg')
sheet([pictures[k][n] for k,n in [('Before','Home'),('1280','Home'),('Before','Routes'),('1280','Map')]],'BeforeAfter.jpg')
