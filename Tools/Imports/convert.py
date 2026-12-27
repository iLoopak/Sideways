"""Run in Blender from repo root. All dimensions in metres. Front = +Y."""
import bpy as b, bmesh, numpy as np, os, struct, json, hashlib, sys
from pathlib import Path
from math import *
# Reuse the game's editable wheel and patch construction functions.
src=Path('Tools/Icons/models.py').read_text()
exec(src[:src.index('models={')].replace("'Tools/'+name","'Builds/QA/ImportStudy/'+name"))
rims={'Nami':('NamiRim',6,.756,0xc38953,.08,.105),'Runa':('RunaRim',5,.655,0xffedcc,0,0),
 'Flint':('FlintRim',5,.618,0x737886,0,0),'Dvor':('DvorRim',11,.685,0xd3cfc5,.09,0),'Vesper':('VesperRim',5,.795,0x485261,.22,.16)}
exec(src[src.index('def wheel'):src.index('for name,args in models')].replace('}[name]','}.get(name,rims[name])'))
# x/y/z scale, source longitudinal origin, front and rear stations, tyre radius, outer arch offset.
data=[('Nami',4.46,4.58,4.53,0,1.29,1.20,.349,.969),
 ('Runa',4.19,3.83,3.68,0,1.25,1.11,.345,.821),
 ('Flint',6.21,6.14,5.86,.110,.229*6.14,.217*6.14,.366,.985),
 ('Dvor',4.32,4.63,4.32,0,1.46,1.265,.355,.949),
 ('Vesper',4.27,4.72,4.78,.18/4.72,1.21,1.38,.36,1.012)]
for i,a in enumerate(json.load(open('Tools/Imports/manifest.json'))['assets']):
 name,sx,sy,sz,zero,front,rear,R,W=data[i]
 if "--" in sys.argv and name not in sys.argv:continue
 b.ops.wm.read_factory_settings(use_empty=True)
 sourceFile=Path('Builds/QA/TripoPilot')/a['filename']
 assert hashlib.sha256(sourceFile.read_bytes()).hexdigest()==a['sha256']
 b.ops.import_scene.gltf(filepath=str(sourceFile.resolve()))
 o=next(o for o in b.context.scene.objects if o.type=='MESH')
 m=o.data
 vs=np.empty(len(m.vertices)*3,'f');m.vertices.foreach_get('co',vs)
 xyz=vs.reshape(-1,3)@np.array(o.matrix_world)[:3,:3].T+np.array(o.matrix_world)[:3,3]
 xyz=(xyz-[0,zero,0])*[-sx,-sy,sz]
 xyz[:,2]+= [.003,-.012,-.015,.005,.004][i]
 x,y,z=xyz.T
 if i==4:
  # Narrow the long nose outside the front arches without moving the hubs.
  y-=np.maximum(0,y-1.67)*.19
 # Recess the generated grille badge beneath the new unbranded slatted intake.
 if i==3:y[(y>2.12)&(abs(x)<.31)&(z>.46)&(z<.86)]=2.115
 m.vertices.foreach_set('co',xyz.astype('f').ravel())
 o.parent=None;o.matrix_world.identity();m.update()
 faces=np.empty(len(m.polygons)*3,'i');m.polygons.foreach_get('vertices',faces)
 x,y,z=xyz[faces.reshape(-1,3)].mean(1).T
 remove=z<.057
 if i==2:remove=(y>2.46)|(z<.064)
 for axle in (front,-rear):
  remove|=(abs(x)>W-.49)&(np.hypot(y-axle,np.maximum(0,z-R))<R+.066)
 m.polygons.foreach_set('select',remove.astype('?'))
 bm=bmesh.new();bm.from_mesh(m)
 bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.select],context='FACES')
 bmesh.ops.remove_doubles(bm,verts=bm.verts[:],dist=.0002)
 bm.to_mesh(m);bm.free();m.update()
 b.context.view_layer.objects.active=o
 mod=o.modifiers.new('Body reduction','DECIMATE');mod.ratio=min(1,14900/len(m.polygons));mod.use_collapse_triangulate=True
 b.ops.object.modifier_apply(modifier=mod.name)
 m=o.data;m.calc_loop_triangles()
 verts=np.array([v.co[:] for v in m.vertices])
 # Continuous dark tub, narrow painted edge and a shadow back behind each independent wheel.
 for axle in (front,-rear):
  for side in (-1,1):
   def arch(a,p):
    x,r=p
    return side*x,axle+(R+r)*cos(a),R+(R+r)*sin(a)
   ang=seq(26,-.53,pi+.53)
   grid('Wheel house',0x10121b,trim,ang,[(W-.49,.07),(W-.015,.07),(W+.004,.076),(W+.009,.096),(W-.07,.116)],arch)
   grid('Inner wall',0x161b22,trim,ang,[(W-.49,-R),(W-.49,.078)],arch)
   path('Arch bead',0x30333a,trim,[arch(t,(W+.008,.08)) for t in ang],.009,5)
 # Glazed greenhouse fitted at the sill, shoulder and header stations.
 # (height, half width, front centre, front setback, rear centre, rear setback)
 glassStations=[
  [(.887,.801,.885,.177,-1.62,.25),(1.205,.565,.104,.074,-.948,.097)],
  [(1.025,.735,1.128,.13,-1.206,.114),(1.463,.622,.645,.058,-.665,.057)],
  [(1.012,.826,.791,.231,-1.773,.245),(1.307,.66,.097,.083,-1.074,.095)],
  [(1.085,.776,1.116,.165,-1.605,.123),(1.48,.622,.506,.082,-1.051,.095)],
  [(.823,.602,1.235,.41,-.911,.21),(1.15,.398,.298,.128,-.382,.072)]
 ][i]
 def point(t,u,end):
  h,w,f,cf,r,cr=[mix(a,d,t) for a,d in zip(*glassStations)]
  return (u*(w+.016*sin(t*pi)),f-cf*u*u if end==1 else r+cr*u*u,h+.03*(1-u*u))
 for end in (-1,1):
  if i==4 and end==-1:continue
  def pane(t,u):
   x,y,z=point(t,u,end)
   return x,y+.022*end*sin(t*pi),z+.025*sin(t*pi)
  grid('Laminated screen',0x163146,glass,seq(4),seq(10,-1,1),pane,(0,end,1))
  for t in (0,1):path('Seal',coal,trim,[pane(t,u) for u in seq(10,-1,1)],.014,5)
 for side in (-1,1):
  def window(t,u):
   a=Vector(point(t,side,-1));d=Vector(point(t,side,1))
   return a.lerp(d,u)+Vector((.038*side*sin(u*pi),0,0))
  grid('Quarter glass',0x162b39,glass,seq(4),seq(6),window,(side,0,.2))
  for t in (0,1):path('Sill',black,trim,[window(t,u) for u in seq(6)],.016,5)
  for u in [0,.49 if i in (1,3) else .26,1]:
   path('Pillar',coal,trim,[window(t,u) for t in seq(4)],.031,6)
 # Recessed lamp assemblies. Axial depth and rake follow each end separately.
 for side in [-1,1]:
  for end in [-1,1]:
   u,h,w,t,depth,slope=([( .611,.695,.359,.067,2.073,-.38),(.568,.758,.33,.109,1.852,-.05),(.626,.721,.374,.108,2.244,-.06),(.638,.793,.345,.111,2.174,-.11),(.697,.562,.33,.06,2.087,-.26)] if end==1 else
     [(.63,.752,.452,.087,2.132,-.098),(.525,.804,.423,.127,1.822,-.04),(.63,.797,.418,.116,2.294,-.04),(.64,.807,.417,.133,2.234,-.12),(.66,.625,.495,.046,1.902,-.34)])[i]
   number=2 if end==1 and i==2 else 3 if end==-1 and i==2 else 1
   for k in range(number):
    offset=(k-(number-1)*.5)*w/number
    center=side*(u+offset)
    width=w if number==1 else w/(number*1.22)
    roundlamp=end>0 and i in (1,2,3)
    if roundlamp:width=t*(1.38 if i==2 else 1.68)
    rim=[]
    for j in range(12):
     angle=2*pi*j/12
     def shape(q):return copysign(abs(q)**(1 if roundlamp else .43),q)
     rim.append((shape(cos(angle))*width*.5,shape(sin(angle))*(width*.5 if roundlamp else .5*t)))
    def lamp(p,uv):
     r,d=p;dx,dz=uv
     return center+dx*r,end*(depth+slope*(side*dx*r+offset)+d-.15*dz*r),h+dz*r
    grid('Lamp seal',black,trim,[(1.18,-.065 if i==4 and end==-1 else -.147),(1.18,.019),(1,.027)],rim,lamp,loop=True)
    grid('Optic',0xadd7db if end==1 else 0xce1e24,lens,[(1,.026),(.86,.034),(0,.04)],rim,lamp,loop=True)
    if roundlamp:path('Beam',milk,lens,[lamp((1,.042),(v*width,.008)) for v in [-.36,.36]],.01,5)
 if i==3:
  grid('Grille plate',black,trim,[-.48,.48],[.622,.913],lambda x,z:(x,2.228,z),N)
  for j in range(6):
   path('Split grille',0x57616a,trim,[(-.454,2.231,.659+j*.042),(0,2.245,.659+j*.042),(.454,2.231,.659+j*.042)],.01,6)
 # Paired machined exhaust tips.
 for side in (-1,1):
  depth=[2.128,1.782,2.247,2.139,1.941][i]
  u=[.61,.39,.63,.54,.27][i]*side
  def tube(profile,a):
   d,r=profile
   return u+cos(a)*r,-depth-d,[.283,.37,.398,.401,.318][i]+sin(a)*r
  # Rolled lower valance and recessed heat shield tie each outlet into the body.
  if i!=4:
   def surround(p,a):
    d,r=p
    return u+cos(a)*r,-depth-d,[.283,.37,.398,.401][i]+sin(a)*r
   grid('Heat shield',coal,trim,[(-.33,.115),(.037,.095),(.04,.054)],seq(12,0,2*pi)[:-1],surround,loop=True)
  grid('Tailpipe',alloy,metal,[(-.335,.054),(.108,.054),(.109,.044)],seq(12,0,2*pi)[:-1],tube,loop=True)
  grid('Pipe throat',black,trim,[(.108,.045),(.073,0)],seq(12,0,2*pi)[:-1],tube,loop=True)
 # A pressed lower sill bridges the two lips. Keep it outside the swept tire volume.
  if i<4:
   h=[.173,.266,.253,.317][i]
   grid('Sill',0x272d36,trim,[-rear+R+.11,front-R-.11],[(W-.221,h+.09),(W-.024,h+.06),(W-.015,h),(W-.2,h)],lambda y,q:(side*q[0],y,q[1]))
 # UV triangles carry 16-bit coordinates. Negative UV sentinel at runtime for authored trim.
 with open('Assets/Resources/'+name+'.bytes','wb') as out:
  out.write(b'SV12');count=0
  for obj in b.context.scene.objects:
   if obj.type!='MESH':continue
   mesh=obj.data;mesh.calc_loop_triangles()
   body=obj==o
   code=0xd7ffffff if body else (obj['finish']<<24)|obj['colour']
   for tri in mesh.loop_triangles:
    if tri.area<1e-10:continue
    out.write(struct.pack('<I',code));count+=1
    for j,k in zip(tri.vertices,tri.loops):
     x,y,z=mesh.vertices[j].co
     nx,ny,nz=mesh.vertices[j].normal
     u,v=mesh.uv_layers.active.data[k].uv if body else (0,0)
     out.write(struct.pack('<fffbbbBHH',x,z,y,round(127*nx),round(127*nz),round(127*ny),int(body),round(65535*curve(u)),round(65535*curve(v))))
 print('BODY',name,count,verts.min(0),verts.max(0),flush=True)
 b.ops.object.select_all(action='SELECT');b.ops.object.delete()
 wheel(name,R)
