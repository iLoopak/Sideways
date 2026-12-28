"""Generate ten alternative bolt-on rims with the original fleet wheel builder."""
import os
os.makedirs('Builds/QA/RimSources',exist_ok=True)
src=open('Tools/Icons/models.py').read()
exec(src[:src.index('models={')].replace("'Tools/'+name","'Builds/QA/RimSources/'+name"))
exec(src[src.index('def wheel'):src.index('for name,args in models')].replace('}[name]','}.get(name,design)'))
# Hub, outer radius, spoke count, rim ratio, finish, vane angle, split.
for key,R,n,ratio,c,angle,split in [
 ('240',.35,5,.748,0xe9a64a,.22,.21),('RS',.35,9,.78,0xf7f5de,-.2,0),
 ('pico',.302,8,.694,0xd54724,.21,0),('regent',.352,6,.778,0xe9bf7a,.08,.23),
 ('strix',.366,9,.802,0xd7e9f2,-.33,0),('nami',.349,5,.74,0xffeee0,-.17,0),
 ('runa',.345,12,.69,0xffae35,.03,0),('flint',.366,7,.716,0xf9bc63,.04,.16),
 ('dvor',.355,6,.743,0xeca458,.13,0),('vesper',.36,8,.79,0xff6327,.35,.15)]:
 design=('Works'+key,n,ratio,c,angle,split)
 wheel('Works'+key,R)
