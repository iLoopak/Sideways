"""20 fps video sampled at every third native render. No interpolation."""
from pathlib import Path
import subprocess as sp
import tempfile
def run(*args):
    sp.run(['ffmpeg','-v','error','-y',*map(str,args)],check=True)
root=Path('Builds/QA')
out=Path('Evidence/Passage')
def film(name,source,begin,end):
    folder=root/('s22'+source)
    duration=(end-begin)/60
    audio=source!='Drive'
    with tempfile.TemporaryDirectory() as temp:
        for i,k in enumerate(range(begin,end,3)):
            frame=folder/(f'move{k:05}.jpg' if audio else f'run{k:04}.jpg')
            assert frame.exists(),frame
            Path(temp,f'{i:04}.jpg').symlink_to(frame.resolve())
        sound=[]
        if audio:
            sound=['-f','f32le','-ar',48000,'-ac',2,'-ss',(begin-1)/60,'-i',folder/'mix.pcm','-c:a','aac','-b:a','128k']
        dst=out/(name+'.mp4')
        run('-framerate',20,'-i',Path(temp,'%04d.jpg'),*sound,'-t',duration,'-c:v','libx264','-preset','fast','-crf',19,'-pix_fmt','yuv420p','-movflags','+faststart',dst)
        run('-xerror','-i',dst,'-f','null','-')
        print(name,source,begin,end-3,duration,'seconds',dst.stat().st_size,'bytes', 'stereo' if audio else 'video only')
film('Outbound','Rail',2085,2565)
film('Return','Rail',5070,5550)
film('Local','Rail',10305,10785)
film('Turn','Bow',2790,4110)
film('Tug','Port',4530,5790)
film('Running','Drive',2040,2700)
film('Crossing','Drive',3000,3960)
film('RailDetail','Side',1950,2460)
film('Arch','Side',2610,3174)
