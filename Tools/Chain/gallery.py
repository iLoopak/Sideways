"""Publish real rendered frames. No synthetic road, HUD or camera."""
from pathlib import Path
import subprocess as sp
import csv
root=Path('Evidence/Chain')
qa=Path('Builds/QA')
def file(frame):return qa/(frame+'.png')
def save(frame,label):
    sp.run(['ffmpeg','-loglevel','error','-y','-i',str(file(frame)),'-frames:v','1','-pix_fmt','yuvj444p','-q:v','2',str(root/(label+'.jpg'))],check=True)
def sheet(label,*frames):
    sp.run(['ffmpeg','-loglevel','error','-y','-protocol_whitelist','file,pipe','-f','concat','-safe','0','-i','pipe:0','-vf','scale=800:-2,tile=2x'+str(len(frames)//2)+':padding=4:color=0x102126','-frames:v','1','-q:v','2',str(root/(label+'.jpg'))],input=''.join("file 'file:"+str(file(f).resolve())+"'\n" for f in frames).encode(),check=True)
def poses(name):
    with (qa/name/'stage.csv').open() as f:
        return [[a[k] for k in ('tick','x','z','slip','speed')] for a in csv.DictReader(f)]
old=poses('chainLook')
assert old[:714]==poses('stageIdle')[:714]
print('Drift pair from matching 714 samples up to tick',old[713])
sheet('BeforeAfter','chainLook/Drift','stageIdle/Drift','chainLook/Live603','stageIdle/View610')
sheet('Fork','stageGold/Ready629','stageGold/Break','stageMain/View602','stageFinal/View602','stageMain/View584','stageFinal/View584')
sheet('Contact','stageGold/Map','stageGold/Grid','stageGold/Live629','stageGold/View602','stageDrop/Impact7078','stageSelf/Impact7054','stageGold/Result','stageDrop/Result')
for name in ['Grid','Ready629','Break','View602','View575','Ready483','Live483','Result','Return']:
    save('stageGold/'+name,name)
for a,b in [('stageMain/View602','Original'),('stageSmall/Ready629','Small'),('stageWide/Ready629','Wide'),('stageSelf/Impact7054','Self'),('stageDrop/Impact7078','Hit'),('stageDrop/Result','Loss')]:
    save(a,b)
