"""SIDEWAYS pressings. Blender XYZ = cross-car, forward, up, in metres.
The surface functions are shared by the structural panels and their trim.
Each grid is an editable patch of quads. Only the runtime export triangulates it.
"""
import bpy as b, math, struct, os
from math import sin,cos,pi,sqrt,exp
from mathutils import Vector
b.ops.wm.read_factory_settings(use_empty=True)
b.context.preferences.filepaths.save_version=0
b.context.scene.display.shading.color_type='OBJECT'
b.context.scene.unit_settings.system='METRIC'
# Vertex finish codes used by Valley.shader. +10 is reserved for competition trim.
rubber,metal,glass,lens,trim,enamel=210,211,212,213,214,215
black=0x101723;coal=0x212933;alloy=0xc4cbd0;milk=0xfff1d8;ice=0xe6fcff;amber=0xff8911;stop=0xff2127
Z=(0,0,1);N=(0,1,0);S=(0,-1,0)
def seq(n,a=0,b=1):return [a+(b-a)*i/n for i in range(n+1)]
def mix(a,b,t):return a+(b-a)*t
def curve(x):return max(0,min(1,x))
def smooth(x):
 t=curve(x);return t*t*(3-2*t)
def gauss(x):return exp(-x*x)
def ease(t):return sin(t*pi/2)
def part(name,c,tag,verts,faces,guide=None,soft=True,race=False):
 m=b.data.meshes.new(name)
 if guide:
  for i,f in enumerate(faces):
   a,d,e=[Vector(verts[k]) for k in f[:3]]
   if (d-a).cross(e-a).dot(Vector(guide))<0:faces[i]=tuple(reversed(f))
 m.from_pydata(verts,[],faces);m.update()
 o=b.data.objects.new(name,m);b.context.collection.objects.link(o)
 o.color=tuple(((c>>s&255)/255)**2.2 for s in (16,8,0))+(1,)
 o['finish']=tag;o['race']=race;o['colour']=c
 if soft:m.polygons.foreach_set('use_smooth',[True]*len(faces))
 return o
def grid(name,c,tag,A,B,F,guide=None,soft=True,race=False,loop=False):
 n=len(B);v=[F(a,k) for a in A for k in B];faces=[]
 for i in range(len(A)-1):
  for j in range(n if loop else n-1):
   a=i*n+j;d=i*n+(j+1)%n;faces.append((a,a+n,d+n,d))
 return part(name,c,tag,v,faces,guide,soft,race)
def path(name,c,tag,points,r,n=5,race=False):
 pts=list(map(Vector,points));rings=[];axis=None
 for i,p in enumerate(pts):
  f=(pts[min(len(pts)-1,i+1)]-pts[max(i-1,0)]).normalized()
  if axis==None:axis=Vector(Z) if abs(f.z)<.88 else Vector(N)
  axis=(axis-f*axis.dot(f)).normalized()
  side=axis.cross(f)
  rings.append([p+r*(axis*cos(a)+side*sin(a)) for a in seq(n,0,2*pi)[:-1]])
 grid(name,c,tag,range(len(pts)),range(n),lambda i,j:rings[i][j],race=race,loop=True)
def write(name):
 target=os.path.abspath('Tools/'+name+'.blend')
 b.ops.wm.save_as_mainfile(filepath=target,compress=True)
 count=0
 with open('Assets/Resources/'+name+'.bytes','wb') as out:
  out.write(b'SWV9')
  for o in b.context.scene.objects:
   m=o.data;m.calc_loop_triangles()
   code=(o['finish']<<24)|o['colour']
   # finish codes 220-225 mark removable race graphics.
   if o['race']:code+=10<<24
   for t in m.loop_triangles:
    if t.area<1e-10:continue
    out.write(struct.pack('<I',code));count+=1
    for j in t.vertices:
     x,y,z=m.vertices[j].co
     u,v,w=m.vertices[j].normal if m.polygons[t.polygon_index].use_smooth else t.normal
     out.write(struct.pack('<fffbbbB',x,z,y,round(127*u),round(127*w),round(127*v),0))
 print('PRESSING',name,count)
 b.ops.object.select_all(action='SELECT');b.ops.object.delete()
# Half length, base width, tyre radius, front and rear stations, shoulder,
# roof height, rear screen foot, rear header, front header, scuttle, greenhouse half-width.
models={
 'Vela':(2.225,.932,.35,1.34,-1.34,.885,1.363,-1.77,-.80,.24,1.075,.675,0xf43321,17),
 'VelaRS':(2.225,.95,.35,1.34,-1.34,.862,1.323,-1.78,-.80,.23,1.08,.67,0x04cbb7,71),
 'Pico':(1.775,.818,.302,1.08,-1.19,.948,1.515,-1.696,-1.29,.257,.95,.662,0xffb514,13),
 'Regent':(2.455,.956,.352,1.40,-1.56,.993,1.491,-1.801,-1.092,.47,1.29,.734,0x2257ba,30),
 'Strix':(2.267,.973,.366,1.34,-1.38,.843,1.244,-1.95,-.70,.052,1.386,.607,0xc0ec28,86)}
def pressing(name,args):
 L,W,R,A,B,H,T,back,crail,frail,nose,U,paint,number=args
 mini=name=='Pico';gt=name=='Strix';sal=name=='Regent';rs=name=='VelaRS';classic=name=='Vela'
 short=mini or sal
 lip=.135 if gt or rs else .174
 radius=R+(.057 if mini else .064)
 def dist(y):return min(abs(y-A),abs(y-B))
 def haunch(y):return gauss((y-B)/.66)+gauss((y-A)/.64)
 def breadth(y):
  return W+(.073 if gt else .049 if rs else .032)*haunch(y)-(.122+(.045 if gt else 0))*(1-sqrt(max(0,1-curve((abs(y)-L+.38)/.38)**2)))-(.055 if gt else .013)*gauss(y/.68)
 def crown(y):
  front=curve((y-nose)/(L-nose))
  tail=curve((back-y)/(L+back))
  return H-(.30 if gt else .193 if not short else .116)*front**1.72-.052*tail**2+.023*gauss((y+.82)/1.27)
 def shoulder(y):
  peak=R+radius+.087
  return max(crown(y)-.042+(.102 if gt else .023)*haunch(y),peak-.46*dist(y)**2)
 def opening(y):
  d=dist(y)
  if d<=radius:return R+sqrt(max(0,radius**2-d*d))
  return mix(R,lip,curve((d-radius)/.031))
 def wing(y):return (.049 if rs or gt else .024)*gauss((dist(y)/.51)**4)
 def side(y,z):
  a=curve((z-opening(y))/max(.05,shoulder(y)-opening(y)))
  return breadth(y)+wing(y)*(1-a)**2-.032*(1-a)**2+.013*sin(pi*a)-.057*(1-smooth((z-lip)/.15))
 def endpull(y,x):return y-(1 if y>0 else -1)*smooth((abs(y)-L+.35)/.35)*(.103 if gt else .067)*abs(x/breadth(y))**3
 def top(y,u):
  x=u*(breadth(y)-.094)
  z=mix(crown(y)+.024*(1-u*u),shoulder(y)+.026,abs(u)**3)
  return x,endpull(y,x),z
 Y=set(seq(24,-L,L)+[back,nose])
 for e in [-1,1]:Y.update([e*(L-d) for d in [.005,.021,.063,.118,.24]])
 for hub in [A,B]:
  for d in (radius+.035,radius+.031,radius+.016,radius+.06,radius+.15):
   Y.update([hub-d,hub+d])
  Y.update([hub+radius*cos(a) for a in seq(20,0,pi)])
 Y=sorted(set(round(y,6) for y in Y if -L<=y<=L))
 def wall(y,t,s):
  z=mix(opening(y),shoulder(y),t)
  x=side(y,z)
  return s*x,endpull(y,x),z
 def roll(y,t,s):
  x=breadth(y)-.094*(1-cos(t*pi/2))
  return s*x,endpull(y,x),shoulder(y)+.026*sin(t*pi/2)
 for sign in [-1,1]:
  X=(sign,0,0)
  grid('Swaged flank',paint,enamel,Y,[0,.09,.26,.56,.78,.92,1],lambda y,t:wall(y,t,sign),X)
  grid('Rolled shoulder',paint,enamel,Y,seq(4),lambda y,t:roll(y,t,sign),X)
  for hub in [A,B]:
   def arch(a,t):
    d,h,k=t
    return sign*(breadth(hub+(radius+d)*cos(a))+k),hub+(radius+d)*cos(a),R+(radius+d)*sin(a)+h
   edge=.062 if rs else .043
   grid('Wheel return',coal if mini else paint,enamel,seq(24,0,pi),[(.038,0,0),(.026,0,edge*.76),(.008,0,edge),(-.003,0,edge-.005),(-.003,0,-.038)],arch,X)
   grid('Recessed wheel well',black,trim,seq(24,0,pi),[0,1],lambda a,t:(sign*(mix(W-.47,breadth(hub)-.03,t)),hub+radius*cos(a),R+radius*sin(a)),None)
   grid('Inner liner',black,rubber,seq(20,0,pi),[0,1],lambda a,t:(sign*(W-.47),hub+(radius+.025)*cos(a)*t,.148+t*(R-.148+(radius+.025)*sin(a))),X)
  for lo,hi in [(-L+.031,B-radius-.031),(B+radius+.031,A-radius-.031),(A+radius+.031,L-.031)]:
   grid('Sill return',coal if gt or rs or mini else paint,trim if gt or rs else enamel,seq(10,lo,hi),[(0,-.025),(.04,.008),(.086,.006),(.088,-.13)],lambda y,k:(sign*(breadth(y)+k[1]),endpull(y,breadth(y)),lip+.026-k[0]),X)
 grid('Undertray',black,rubber,[-L+.1,L-.1],[-1,1],lambda y,u:(u*(W-.47),y,lip),Z)
 grid('Pressed upper deck',paint,enamel,Y,seq(14,-1,1),top,Z)
 # The two ends use the same crowned profile as the bonnet and decklid.
 for e in [-1,1]:
  y=e*L
  edge=[wall(y,t,-1) for t in (0,.09,.26,.56,.78,.92,1)]+[roll(y,t,-1) for t in seq(4)[1:]]
  outline=edge+[top(y,u) for u in seq(14,-1,1)[1:-1]]+[(-x,y0,z) for x,y0,z in reversed(edge)]
  # Convex fan to an inset waist, plus a curved lower valance.
  line=outline+[(0,y,lip)]
  center=(0,y+.016*e,(crown(y)+lip)*.47)
  part('Valance',paint,enamel,line+[center],[(i,(i+1)%len(line),len(line)) for i in range(len(line))],(0,e,0))
 # Sculpted window opening. Each intermediate ring wraps across the side,
 # over the roof and down to the belt. The screen edges sweep into the pillars.
 def cabin(y):
  t=curve((y-back)/(crail-back)) if y<crail else curve((nose-y)/(nose-frail))
  blend=t*(1.17-.17*t)
  if gt or mini:blend=sin(t*pi/2)
  belt=crown(y)-.012+.025*curve(-y)
  profile=T-.052*((y-(crail+frail)/2)/((frail-crail)/2))**2 if crail<y<frail else T-.052
  height=mix(belt+.045,profile,blend)
  span=mix(breadth(y)-.10,U,blend)
  return belt,height,span
 def screen(y,u,d=0):
  lo,hi,w=cabin(y)
  return u*w,y,hi+.033*(1-u*u)+d
 def window(y,t,s,d=0):
  lo,hi,w=cabin(y)
  x=mix(breadth(y)-.063,w,t)+.025*sin(t*pi)+d
  return s*x,y,mix(lo,hi,t)
 for lo,hi,c,tag in [(back,crail,glass,glass),(crail,frail,milk if mini else coal if gt or rs else paint,enamel),(frail,nose,glass,glass)]:
  grid('Crowned roof' if tag==enamel else 'Laminated screen',0x1b3d54 if tag==glass else c,tag,seq(10,lo,hi),seq(12,-1,1),screen,Z)
  for s in [-1,1]:
   grid('A and C pillars' if tag==glass else 'Roof rail',paint if not mini or tag==glass else milk,enamel,seq(10,lo,hi),seq(3,.88,1.005),lambda y,u:screen(y,u*s,.004),Z)
   grid('Quarter glazing',0x142d42,glass,seq(12,lo,hi),seq(4),lambda y,t:window(y,t,s),(s,0,0))
   grid('Rolled cant rail',paint,enamel,seq(12,lo,hi),[.86,.94,1],lambda y,t:window(y,t,s,.007),(s,0,0))
   grid('Belt rubber',black,trim,seq(12,lo,hi),[0,.085],lambda y,t:window(y,t,s,.008),(s,0,0))
  if tag==glass:
   for side0 in (lo,hi):
    path('Glass seal',black,trim,[screen(side0,u,.005) for u in seq(12,-.9,.9)],.012)
 for s in [-1,1]:
  X=(s,0,0)
  pillar=-.24 if sal else -.53 if mini else -.58
  for lo,hi,c in [(back,back+(crail-back)*(.58 if not mini else .39),paint),(pillar-.043,pillar+.043,black),(nose-.13,nose,paint)]:
   if not gt or c==paint:grid('Window frame',c,enamel if c==paint else trim,seq(7,lo,hi),seq(4),lambda y,t:window(y,t,s,.012),X)
  for lo,hi in [(crail+.01,frail-.03),(frail+.03,nose-.10)]:
   path('Upper brightwork',alloy if sal else coal,metal if sal else trim,[window(y,.869,s,.015) for y in seq(9,lo,hi)],.009,4)
  def panel(y,z,bias=.005):return s*(side(y,z)+bias),y,z
  def seam(a,b):
   path('Shutline',0x322128,trim,[panel(y,z) for y,z in zip(seq(8,a,b),seq(8,shoulder(a)-.006,lip+.095))],.006,4)
  seam(min(A-radius-.04,nose-.16),A-radius-.14)
  seam(B+radius+.045,B+radius+.12)
  if sal:seam(pillar,pillar)
  for y in ([pillar+.144,B+radius+.23] if sal else [B+radius+.22]):
   z=shoulder(y)-(.055 if sal else .087)
   path('Flush handle',black,trim,[panel(y+t,z,.012) for t in [-.092,0,.092]],.021,6)
   path('Latch',alloy if sal else paint,metal,[panel(y+t,z+.013,.028) for t in [-.07,.07]],.01,5)
  # Twin swept blades sit just above the base of the windscreen.
  def wiper(t):
   return screen(nose-.045-.061*t,s*.423+.365-.696*t,.019)
  path('Wiper',black,trim,[wiper(t) for t in seq(8)],.011,4)
  path('Arm',coal,trim,[screen(nose-.013,s*.423+.19,.02),wiper(.55)],.014,4)
  y=nose-.29;z=crown(y)+.078
  path('Mirror stalk',black,trim,[(s*(W-.13),y,z-.052),(s*W,y,z)],.029)
  def mirror(t,a):
   return s*(W+.048+.125*sin(t)*cos(a)),y+.084*cos(t),z+.061*sin(t)*sin(a)
  grid('Aero mirror',paint if not rs else coal,enamel,seq(6,0,pi*.65),seq(12,0,2*pi)[:-1],lambda t,a:mirror(t,-s*a),loop=True)
  grid('Mirror glass',alloy,metal,seq(2,pi*.65,pi),seq(12,0,2*pi)[:-1],lambda t,a:mirror(t,-s*a),loop=True)
  if s==1:
   path('Filler',coal,trim,[panel(B-.38+.055*cos(a),shoulder(B)-.114+.052*sin(a),.008) for a in seq(20,0,pi*2)],.007,5)
  # Rocker graphic with a rising edge.
  for dz,h,c in [(0,.082,black if not sal else milk),(.106,.022,milk if not sal else 0x83eeee)]:
   grid('Rocker sweep',c,enamel,seq(22,B+radius+.05,A-radius-.05),[0,1],lambda y,t:panel(y,.29+dz+h*t+.131*curve(-y/.94)**3,.009),X,race=True)
  grid('Shoulder infill',paint,enamel,seq(38,back,nose),[0,1],lambda y,t:(s*(breadth(y)-.063),y,cabin(y)[0]-.067*t),X)
  path('Waist moulding',alloy if sal else black,metal if sal else trim,[window(y,.019,s,.009) for y in seq(26,back,nose)],.015 if sal else .011,6)
  if sal:
   path('Touring strip',alloy,metal,[panel(y,.51,.01) for y in seq(18,B+radius+.05,A-radius-.05)],.018,6)
  if gt or rs:
   grid('Ram duct',black,trim,seq(5),seq(5),lambda t,u:panel(B+radius+.07+.45*t,.36+.286*u+.157*t*(1-u),.02),X)
   path('Scoop return',paint,enamel,[panel(B+radius+.07,.36,.038),panel(B+radius+.04,.65,.045),panel(B+radius+.53,.65,.021)],.022)
 # A recessed, rolled surround. Coordinates on the face are formed along an
 # octagonal perimeter, with independent taper and upsweep for each light.
 def fascia(e,x,z,w,h,c,tag=trim,r=.2,tip=0,depth=.033,lean=0):
  outline=[]
  for a,b0,start in [(1,1,0),(-1,1,pi/2),(-1,-1,pi),(1,-1,3*pi/2)]:
   for q in seq(3,start,start+pi/2):
    k=min(w,h)*r*.5
    outline.append(((w*.5-k)*a+k*cos(q),(h*.5-k)*b0+k*sin(q)))
  def at(v,d):
   scale,delta=d;u,t=v
   X=x+scale*u+lean*t
   return X,e*(L+delta-.074*(abs(X)/W)**3),z+scale*(t+tip*u)
  rings=[(1.05,-.10),(1.05,depth-.02),(1,depth),(.88,depth+.003),(.83,depth-.011)]
  grid('Bezel',coal if tag!=metal else alloy,trim if tag!=metal else metal,rings,outline,lambda a,v:at(v,a),(0,e,0),loop=True)
  grid('Optic' if tag==lens else 'Recess',c,tag,[(.84,depth-.011),(.6,depth-.006),(0,depth-.006)],outline,lambda a,v:at(v,a),(0,e,0),loop=True)
 def slat(e,x,z,w,h,c,deep=.06,tip=0,tag=metal):
  grid('Fin',c,tag,seq(5,-w/2,w/2),[-h/2,h/2],lambda u,t:(x+u,e*(L+deep-.074*(abs(x+u)/W)**3),z+t+tip*u),(0,e,0))
 def roundel(e,x,z,r,c):
  def bulb(k,a):
   rad,deep=k;u=x+r*rad*cos(a)
   return u,e*(L+deep-.074*(abs(u)/W)**3),z+r*rad*sin(a)
  for col,tag,layers in [(coal,trim,[(1.14,-.095),(1.14,.043),(1.08,.061)]),(alloy,metal,[(1.08,.061),(.95,.068),(.85,.054)]),(c,lens,[(.85,.054),(.69,.067),(.52,.078),(0,.087)])]:
   grid('Projector ring',col,tag,layers,seq(24,0,2*pi)[:-1],bulb,(0,e,0),loop=True)
 def deck(y,u,d):
  x,v,z=top(y,u)
  return x,v,z+d
 # Intake, descending bonnet and rear fascia by model.
 if mini:
  fascia(1,0,.617,.726,.26,black,r=.43)
  for j in range(4):slat(1,0,.54+j*.05,.574,.012,alloy,.047)
 elif sal:
  fascia(1,0,.607,.737,.393,black,r=.17)
  for j in range(-5,6):slat(1,j*.055,.61,.013,.3,alloy,.05)
 elif gt:
  fascia(1,0,.315,1.05,.245,black,r=.68)
  fascia(-1,0,.609,1.69,.2,black,r=.56)
  slat(-1,0,.604,1.37,.024,stop,.063,tag=lens)
 else:
  fascia(1,0,.57,.772,.176,black,r=.16)
  for j in range(3):slat(1,0,.531+j*.04,.612,.009,0x596170,.046)
  fascia(-1,0,.648,1.673,.241,black)
  slat(-1,0,.65,.29,.034,alloy)
 for s in [-1,1]:
  if mini:
   roundel(1,s*.559,.647,.149,milk)
   for h in [-.049,.049]:slat(1,s*.559,.647+h,.193,.009,0xd4bea0,.089)
   slat(1,s*.633,.35,.081,.037,amber,.054,tag=lens)
   roundel(1,s*.497,.338,.064,amber)
   fascia(-1,s*.608,.66,.202,.377,stop,lens,.85)
   slat(-1,s*.608,.678,.15,.051,milk,.063,tag=lens)
  elif gt:
   fascia(1,s*.679,.322,.265,.196,black,r=.63,lean=-s*.27)
   for h in [0,.063]:
    slat(-1,s*.618,.60+h,.416,.031,stop,.066,s*.082,lens)
   for c,u,w,off in [(black,.735,.233,.014),(ice,.651,.033,.026),(ice,.747,.032,.029),(amber,.858,.021,.029)]:
    grid('Blade lamp',c,trim if c==black else lens,seq(9),seq(4,-w,w),lambda t,r:deck(1.74+.436*t,s*(u+r*(1-.26*t)-.058*t),off),Z)
  elif sal:
   fascia(1,.625*s,.676,.472,.215,ice,lens,r=.29)
   slat(1,.642*s,.674,.022,.184,black,.058)
   slat(1,.801*s,.623,.051,.094,amber,.06,tag=lens)
   fascia(-1,.582*s,.742,.532,.211,stop,lens)
   for j in range(3):slat(-1,.594*s,.69+j*.05,.392,.014,milk if j==1 else 0xff6942,.055,tag=lens)
  else:
   if rs:
    for x in [.514,.731]:roundel(1,s*x,.57,.093,ice)
    for x in [.474,.699]:roundel(-1,s*x,.65,.092,stop)
   else:
    fascia(1,.617*s,.576,.46,.165,milk,lens,.18,s*.046)
    slat(1,s*.615,.58,.018,.134,coal,.062)
    slat(1,s*.792,.554,.044,.094,amber,.064,tag=lens)
    fascia(-1,s*.564,.65,.53,.163,stop,lens,.22,depth=.076)
    slat(-1,s*.762,.649,.047,.107,amber,.079,tag=lens)
    slat(-1,s*.546,.665,.294,.015,0xff784d,.079,tag=lens)
  if not gt and not mini:
   fascia(1,s*.656,.328,.277,.102,amber if not rs else black,lens if not rs else trim,.4)
  if not mini and not sal:
   for i in range(5):
    grid('Bonnet extractor',coal,trim,seq(4,.155,.405),[0,.038],lambda u,d:deck(1.407+i*.071+d,s*u,.013+d*.22),Z)
  if not mini and not rs and not gt:
   for j in [-1,1]:
    slat(1,s*.61,(.673 if sal else .58)+j*.045,.364,.009,0x899ca1,.062)
  if sal or gt or rs or s<0:
   x=.67*s
   for c,tag,layer in [(alloy,metal,[(.075,-.061),(.075,.115),(.066,.123)]),(black,trim,[(.066,.123),(.062,.04),(0,.035)])]:
    grid('Exhaust tip',c,tag,layer,seq(16,0,2*pi)[:-1],lambda d,a:(x+d[0]*cos(a),-L-d[1],.214+.82*d[0]*sin(a)),S,loop=True)
 for e in [-1,1]:
  for heights,c,tag in [([(.136,.008),(.149,.079),(.197,.076),(.217,-.024)],black,trim),
                         ([(.395,-.021),(.424,.054),(.45,.047),(.464,-.032)],alloy if sal else coal,metal if sal else trim)]:
   if gt and heights[0][0]>.3:continue
   if gt and e==1:continue
   grid('Rolled bumper',c,tag,heights,seq(42,-1,1),lambda t,u:(u*(W-.032),e*(L+t[1]-.246*u**8),t[0]),(0,e,0))
 if not gt:fascia(1,0,.305,.77,.136,black,r=.2,depth=.048)
 else:
  for j in range(3):slat(1,0,.26+j*.05,.89,.01,0x41444a,.049)
  grid('Chin splitter',black,trim,seq(28,-1,1),[(0,-.12),(.02,.091),(.064,.102),(.069,-.145)],lambda u,t:(u*.932,L+t[1]-.27*u**6,.114+t[0]),N)
 fascia(-1,0,.409,.523,.143,milk,lens,depth=.069)
 for i in range(6):slat(-1,-.162+i*.065,.41,.026,.072,coal,.075)
 # Trim follows the same crown as the underlying panel.
 def band(y,u,d):
  x,v,z=deck(y,u,d)
  return x,v,z
 for x,w,c in ([(.54,.168,milk),(.76,.044,amber)] if classic else [(-.59,.195,black),(.59,.195,black)] if mini else [(-.4,.15,milk),(.4,.15,milk),(-.54,.04,0x87edff),(.54,.04,0x87edff)] if sal else [(0,.17,black)] if gt else [(-.58,.22,0x092534),(-.30,.034,milk)]):
  for a,b0 in [(nose+.023,L-.02),(-L+.02,back-.032)]:
   grid('Livery',c,enamel,seq(18,a,b0),seq(3,x-w*.5,x+w*.5),lambda y,u:band(y,u,.009),Z,race=True)
  if not mini and not gt:grid('Roof flash',c,enamel,seq(9,crail,frail),[x-w*.5,x+w*.5],lambda y,u:screen(y,u,.006),Z,race=True)
 cy=(frail+crail)/2
 if mini:
  for i in range(5):
   for j in range(6):
    if (i+j)%2==0:
     grid('Chequers',black,enamel,seq(3,mix(crail,frail,j/6),mix(crail,frail,(j+1)/6)),seq(3,-.89+i*.356,-.534+i*.356),lambda y,u:screen(y,u,.005),Z,race=True)
 if not mini:
  badge=.38 if not gt else .328
  def roof(x,y,d):return screen(cy+y,x/U,d)
  grid('Roundel',milk if not rs else black,enamel,seq(6,0,badge),seq(36,0,2*pi)[:-1],lambda r,a:roof(r*cos(a),r*sin(a),.013),Z,race=True,loop=True)
  glyph(str(number),roof,.163,.019,black if not rs else milk)
 for s in [-1,1]:
  def door(x,y,d):
   z=(.681 if sal else .568)+y
   return s*(side(.105+x*s,z)+d),.105+x*s,z
  grid('Door board',milk if not gt else black,enamel,seq(8,-.25,.25),seq(8,-.184,.184),lambda x,y:door(x,y,.012),(s,0,0),race=True)
  glyph(str(number),door,.113,.021,black if not gt else milk,(s,0,0))
 if gt:
  for i in range(7):
   y=back+.117+i*.146
   grid('Engine bridge',black,trim,[0,.081],seq(12,-.87,.87),lambda d,u:screen(y+d,u,.037-d*.32),Z)
 if gt or rs or classic:
  z=1.246 if gt else 1.195 if rs else 1.005; w=1.05 if gt else .997 if rs else .925
  for s in [-1,1]:
   grid('Wing upright',coal,trim,[0,1],[0,1],lambda t,u:(s*.627,-L+.115+u*.124+.12*(1-t),mix(H-.03,z,t)),(s,0,0))
   if not classic:
    grid('Wing fence',paint,enamel,[0,1],[0,1],lambda t,u:(s*w,-L-.063+t*.365,z-.08+.157*u+.04*t),(s,0,0))
  grid('Airfoil',black if not classic else paint,enamel,seq(6,-w,w),[(0,0),(.059,.026),(.227,.013),(.277,-.024),(.068,-.017)],lambda x,t:(x,-L+t[0]+.066*x*x,z+t[1]),loop=True)
 if sal or mini:
  y=crail if mini else -L+.07
  grid('Trailing lip',milk if mini else paint,enamel,seq(14,-1,1),[(0,0),(-.114,.012),(-.139,-.019),(.024,-.032)],lambda u,t:(u*(U if mini else .843),y+t[0]+.042*u*u,(T-.022 if mini else H)+t[1]-.034*u*u),loop=True)
 write(name)
def glyph(text,mapping,k,d,c,guide=Z):
 for i,n in enumerate(text):
  for j in {'0':'abcdef','1':'bc','3':'abcdg','6':'acdefg','7':'abc','8':'abcdefg'}[n]:
   x,y,w,h={'a':(0,1,.97,.25),'b':(.4,.5,.25,1),'c':(.4,-.5,.25,1),'d':(0,-1,.97,.25),'e':(-.4,-.5,.25,1),'f':(-.4,.5,.25,1),'g':(0,0,.97,.25)}[j]
   grid('Numeral '+n,c,enamel,seq(3,x-w/2,x+w/2),seq(4,y-h/2,y+h/2),lambda a,b:mapping(k*((i-.5)*1.31+a+.135*b),k*b,d),guide,race=True)

def wheel(name,R):
 asset,count,fraction,colour,sweep,split={
  'Vela':('Alloy',7,.673,milk,.12,0),
  'VelaRS':('VelaRSRim',5,.753,0xefaf65,.03,.19),
  'Pico':('PicoRim',6,.638,milk,0,0),
  'Regent':('RegentRim',14,.69,alloy,.19,0),
  'Strix':('StrixRim',5,.78,0xff7842,.29,.238)}[name]
 w=R*.32;r=R*fraction
 def polar(p,a):return p[0],p[1]*cos(a),p[1]*sin(a)
 def lathe(label,c,tag,profile,n=32):
  grid(label,c,tag,profile,seq(n,0,2*pi)[:-1],polar,loop=True)
 lathe('Radial',0x181b22,rubber,[(w*x,R*z) for x,z in [(1,fraction-.02),(1,.87),(.92,.958),(.77,.992),(.58,1),(-.58,1),(-.77,.992),(-.92,.958),(-1,.87),(-1,fraction-.02)]])
 for s in [-1,1]:
  def rings(label,c,tag,p,n=32):
   lathe(label,c,tag,[(w*x*s,r*z) for x,z in (p if s>0 else p[::-1])],n)
  rings('Dished lip',alloy,metal,[(.9,1.04),(1.045,1),(1.045,.942),(.64,.898)],32)
  rings('Rotor',0x282632,metal,[(.65,.91),(.65,0)],24)
  rings('Hub',colour,metal,[(.64,.27),(1,.24),(1,.13)],16)
  for k in range(5):
   path('Stud',alloy,metal,[polar((s*w*x,r*.185),k*2*pi/5) for x in [.99,1.055]],.008,5)
  rings('Lock nut',coal,trim,[(1.02,.14),(1.02,0)],12)
  for i in range(count):
   for j in ([-1,1] if split else [0]):
    def blade(t,u):
     da,d=u
     span=(.42-.124*t if name=='Pico' else .17-.098*t if split else (.272-.135*t)*7/count)
     return polar((s*w*(.97-.135*sin(t*pi)+d),r*(.205+.765*t)),2*pi*i/count+t*sweep+split*j*t*t+da*span)
    grid('Forged spoke',colour,metal,[0,.48,1],[(-1,-.28),(-1,0),(1,0),(1,-.28)],blade,soft=False)
 write(asset)

for name,args in models.items():
 pressing(name,args)
 wheel(name,args[2])
