"""Preserve only scripted QA result lines and native frames from the isolated player."""
from pathlib import Path
import subprocess as sp
import sys
a,film=sys.argv[1:3]
out=Path('Evidence/Shift')
def log(tag): return Path('Logs',tag+'.log').read_text()
cases=[a+'A'+i for i in '12345']+[a+'B'+i for i in '01345']+[film+'1',film+'2']
with (out/'Chapter.txt').open('w') as f:
 for name in cases:
  s=log(name)
  assert 'FAIL' not in s and 'Exception' not in s,name
  print('---',name,file=f)
  for line in s.splitlines():
   if line.startswith(('PASS ','FIELD ','SAVE ','LINE ','FILM ')):print(line.rstrip(),file=f)
expected=['PASS real second by time wins on style','PASS same first card / no duplicate','PASS first zero loses / no invite','PASS alternate replay keeps first contact','PASS actual side skirts and record','PASS timeout no credit','PASS new score cannot replace invitation','PASS garage pass outside campaign']
for check in expected:assert check in (out/'Chapter.txt').read_text(),check
frames={
 'Title':'F1/Title','Opening':'F1/Opening','Grid':'F1/Grid','Factory':'F1/Factory','Skirts':'A1/Skirts','Branch':'F1/Branch',
 'Freight':'F1/Radek836','Radek':'F1/Radek','Timeout':'B3/Timeout','River':'B3/River','Banks':'B3/Iva836','Iva':'B3/Iva',
 'Club':'F1/Club','Start':'F1/Won45','Bend':'F1/Won382','Zero':'A4/Lost','Finish':'F1/Won','Invite':'F1/Invitation',
 'Garage':'F1/Garage','Restored':'F2/Return','Garage720':'F2/HomeGarage','Different':'F2/Different',
 'Nami':'B4/Won382','Contact':'B5/Restored','Free':'B5/Free'
}
for key,path in frames.items():
 path=film+path[1:] if path.startswith('F') else a+path
 sp.run(['ffmpeg','-loglevel','error','-y','-i','Builds/QA/'+path+'.png','-frames:v','1','-q:v','2',str(out/(key+'.jpg'))],check=True)
# Keep original pixels in every frame. This is a reduced index sheet.
pictures=['Opening','Branch','River','Start','Finish','Garage']
sp.run(['ffmpeg','-loglevel','error','-y']+sum((['-i',str(out/(name+'.jpg'))] for name in pictures),[])+[
    '-filter_complex',''.join(f'[{i}:v]scale=768:480[a{i}];' for i in range(6))+
    ''.join(f'[a{i}]' for i in range(6))+'xstack=inputs=6:layout=0_0|776_0|0_488|776_488|0_976|776_976:fill=0x09161d',
    '-frames:v','1','-q:v','2',str(out/'Overview.jpg')],check=True)
