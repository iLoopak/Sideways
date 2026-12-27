"""Cross-check exported hubs, tyre extents and body against the C# specs."""
from pathlib import Path
import struct, re
source=Path('Assets/Drive/Vehicle.cs').read_text()
def vertices(name):
    for color,*xyz in struct.iter_unpack('<I9f',Path('Assets/Resources',name+'.bytes').read_bytes()):
        for i in range(0,9,3):
            yield (color,*xyz[i:i+3])
for model in ['Pico','Regent','Strix']:
    row=re.search('Vehicle '+model+'=new.*?\\n(.*?)\\);',source)[1]
    mass,inertia,front,rear,track,r,width,reach,*_=map(lambda x:float(x.strip(' f')),row.split(','))
    wheel=list(vertices(model+'Rim'))
    body=list(vertices(model))
    radius=max((y*y+z*z)**.5 for c,x,y,z in wheel)
    lip=max(abs(x) for c,x,y,z in wheel)+track
    length=max(abs(z) for c,x,y,z in body)
    assert abs(r-radius)<.002 and abs(lip-width)<.08
    assert abs(length-reach-width)<.12
    for axle in [front,-rear]:
        for side in (-1,1):
            # The wheel well is a circular dark stamping with its centre at axle height.
            edge=[(y,z) for c,x,y,z in body if c==0x0d1826 and x*side>width-.075
                  and abs(((y-r)**2+(z-axle)**2)**.5-r-.046)<.003]
            assert len(edge)>25 and max(y for y,z in edge)>r*2
            assert abs((max(z for y,z in edge)+min(z for y,z in edge))/2-axle)<.004
    print(model,'four centred wheel wells, tyre radius %.3f m, outer lip %.3f m, disc half-width %.3f m, longest overhang beyond discs %.3f m'%(radius,lip,width,length-reach-width))
