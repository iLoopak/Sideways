"""Temporary knockout switches. Run only on a disposable ablation build."""
from pathlib import Path
p=Path('Assets/Drive/Replay.cs')
p.write_text(p.read_text().replace('        stageTimer.Start();','''        Shader.SetGlobalFloat("_FinishAudit",File.Exists(Fleetpath+"/asphalt")?1:File.Exists(Fleetpath+"/soil")?2:File.Exists(Fleetpath+"/contact")?3:0);
        stageTimer.Start();'''))
p=Path('Assets/Resources/Valley.shader')
s=p.read_text().replace('float _RainClock;', 'float _RainClock,_FinishAudit;').replace(' float rise=max(0,p.y-244);',' if(_FinishAudit==3)aoGround=0;\n float rise=max(0,p.y-244);')
s=s.replace(' float finishId=round(i.col.a*255);',' float finishId=round(i.col.a*255);\n half3 original=base; float3 normalWas=n;')
s=s.replace(' // Painted-metal transfer', ''' if(_FinishAudit==1 && (finishId==10||finishId==11||finishId==18)){
   float2 carUV=float2(dot(d.xz,_Nose.xz),dot(d.xz,float2(_Nose.z,-_Nose.x)));
   base=original*lerp(.24,1,smoothstep(.02,.91,length(max(abs(carUV)-float2(1.65,.58),0))));
   n=normalWas;
 }
 if(_FinishAudit==2 && (finishId==60||finishId==66||finishId==74||finishId==20)){
   base=(finishId==74?half3(.21,.25,.055):original)*(1-.87*aoGround);
   n=normalWas;
 }
 // Painted-metal transfer''')
p.write_text(s)
