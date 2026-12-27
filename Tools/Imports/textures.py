"""Lossy colour, linear RGBA (normal XY, roughness, metallic). No network inputs."""
import hashlib,struct,json,subprocess as sp
from pathlib import Path
out=Path('Assets/Resources')
def ff(data,width,fmt):
 return sp.check_output(['ffmpeg','-v','error','-i','pipe:','-vf',f'scale={width}:{width}:flags=lanczos','-pix_fmt',fmt,'-f','rawvideo','-'],input=data)
for key,a in zip(['Nami','Runa','Flint','Dvor','Vesper'],json.load(open('Tools/Imports/manifest.json'))['assets']):
 raw=(Path('Builds/QA/TripoPilot')/a['filename']).read_bytes()
 assert hashlib.sha256(raw).hexdigest()==a['sha256']
 end=20+struct.unpack_from('<I',raw,12)[0]
 g=json.loads(raw[20:end])
 def image(i):
  v=g['bufferViews'][g['images'][g['textures'][i]['source']]['bufferView']]
  start=end+8+v.get('byteOffset',0)
  return raw[start:start+v['byteLength']]
 sp.run(['ffmpeg','-v','error','-y','-i','pipe:','-vf','scale=2048:2048:flags=lanczos','-q:v','2','-pix_fmt','yuvj444p',str(out/(key+'Coat.jpg'))],input=image(0),check=True)
 n=ff(image(2),1024,'rgb24');mr=ff(image(1),1024,'rgb24')
 p=bytearray(1024**2*4)
 p[::4]=n[::3];p[1::4]=n[1::3];p[2::4]=mr[1::3];p[3::4]=mr[2::3]
 sp.run(['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','rgba','-s','1024x1024','-i','pipe:',str(out/(key+'Finish.png'))],input=p,check=True)
