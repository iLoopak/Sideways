"""Frame index, with full 1280 × 800 originals alongside the contact sheet."""
import subprocess as sp
from pathlib import Path
out=Path('Evidence/Passage')
shots={
    'OnTheMove':'Drive/run2331.jpg','RedArch':'Drive/run3450.jpg',
    'Passenger':'Side/At2295.png','UnderTheArch':'Side/At3015.png',
    'Day':'Bow/At3240.png','Night':'Port/At5355.png',
    'ChangeEnds':'Rail/At5265.png','Rain':'Rain/At2385.png'
}
def ff(*args):sp.run(['ffmpeg','-loglevel','error','-y',*map(str,args)],check=True)
for name,path in shots.items():
    src=Path('Builds/QA/s22'+path)
    dst=out/(name+'.jpg')
    if src.suffix=='.jpg':dst.write_bytes(src.read_bytes())
    else:ff('-i',src,'-frames:v',1,'-q:v',2,dst)
inputs=sum((['-i',out/(name+'.jpg')] for name in shots),[])
ff(*inputs,'-filter_complex',''.join(f'[{i}:v]scale=640:400[a{i}];' for i in range(8))+
   ''.join(f'[a{i}]' for i in range(8))+'xstack=inputs=8:layout=0_0|646_0|0_406|646_406|0_812|646_812|0_1218|646_1218:fill=0x09161d',
   '-frames:v',1,'-q:v',2,out/'Contact.jpg')
