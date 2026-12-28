import struct
models=['Vela','Pico','Regent','Strix','VelaRS','Nami','Runa','Flint','Dvor','Vesper']
for n in models:
 data=open('Assets/Resources/'+n+'.bytes','rb').read()
 new=data[:4]==b'SV12'
 pts=[struct.unpack_from('<fff',data,p+j) for p in range(8,len(data),64 if new else 52) for j in ([0,20,40] if new else [0,16,32])]
 def height(x,z):
  return round(max([y for u,y,v in pts if abs(abs(u)-x)<.13 and abs(v-z)<.1]+[0]),2)
 print(n,'rear .55',*[height(.55,r/10) for r in range(-23,-11)],'bonnet .28',*[height(.28,r/10) for r in range(9,22,2)])
