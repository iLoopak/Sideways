#!/bin/bash
set -eu
frames=Builds/QA/$1
out=Evidence/Shift
ffmpeg -v error -y -framerate 20 -start_number 1 -i "$frames/v%04d.jpg" -c:v libx264 -preset fast -threads 3 -b:v 3180k -maxrate 5000k -bufsize 7500k -pix_fmt yuv420p -movflags +faststart "$out/Chapter.mp4"
python3 - "$1" <<'PY'
from pathlib import Path
import subprocess as sp,re,sys
out=Path('Evidence/Shift')
key=sys.argv[1]
log=Path('Logs',key+'.log').read_text()
assert 'PASS real second by time wins on style' in log
win=int(re.search('FILM Won (\\d+)',log)[1])/60
# Include the complete countdown, field, classification and invitation.
clip=out/'Finale.mp4'
sp.run(['ffmpeg','-loglevel','error','-y','-ss',str(win-26),'-i',str(out/'Chapter.mp4'),'-c:v','libx264','-preset','fast','-crf','19','-movflags','+faststart',str(clip)],check=True)
n=len(list(Path('Builds/QA',key).glob('v*.jpg')))
with (out/'Films.txt').open('w') as stream:
 for path in [out/'Chapter.mp4',clip]:
  count=int(sp.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=nb_read_frames','-of','csv=p=0',str(path)]))
  assert count==n if path!=clip else count>=500
  print(path.name,count,'decoded frames at 20 fps',count/20,'seconds',path.stat().st_size,'bytes',file=stream)
PY
