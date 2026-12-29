"""Extra poses and a rolling shoulder entry for before/after contact checks."""
from pathlib import Path
p=Path('Assets/Drive/Replay.cs')
s=p.read_text().replace('704,-35,-42,-16,-124,0','704,Quays.North(140),-42,Quays.North(504),-124,Freight.At(84,0).z').replace('504,364,-162','504,364,Freight.At(84,0).x')
s=s.replace('Valley.Road(146)+6.3f,0,146','-25.34f,0,110').replace('soilRun?16:90','soilRun?-7:90').replace('snap=true;steps=0;distance=0;ClearContacts();','if(soilRun)car.vel=car.forward*11;\n            snap=true;steps=0;distance=0;ClearContacts();')
p.write_text(s)
