"""Measure actual surface under each rear wheel in the motion and final players."""
from pathlib import Path
p=Path("Assets/Drive/Replay.cs")
s=p.read_text().replace('        var metrics=new','        var rearSurface=new int[16001];\n        var metrics=new').replace('                metrics[n]=', '''                if(powerslide)rearSurface[n]=(Valley.Paved(wheels[2].position)?0:1)+(Valley.Paved(wheels[3].position)?0:2);
                metrics[n]=''').replace('seen,vertices,triangles");','seen,vertices,triangles,offroad");').replace('{vtx},{tris}");','{vtx},{tris},{rearSurface[j]}");')
p.write_text(s)
