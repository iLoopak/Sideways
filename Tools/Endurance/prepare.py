"""Generate disposable traffic QA scripts from the established continuous driver."""
from pathlib import Path
src=Path('Tools/Continuous')
out=Path('Assets/Drive')
pilot=(src/'Pilot.txt').read_text()
pilot=pilot.replace('Input(Motor m,','Input(Motor m, RoadTraffic flow,')
pilot=pilot.replace(', -34,',', -32.3f,')
for speed,sign in [('12.8','+'),('12.7','-')]:
    pilot=pilot.replace('Valley.Road(z), z, '+speed+'f','Valley.Road(z)'+sign+'2.4f, z, 10.6f')
pilot=pilot.replace('if (reverse > 0)','''if (p.z>28 || p.z< -26)
        {
            foreach(var a in flow.cars)
            {
                if(!a.enabled) continue;
                V d=a.pos-p;
                float gap=V.Dot(m.forward,d);
                if(gap<0 || gap>18 || Abs(V.Cross(d,m.forward).y)>2.35f)continue;
                if(V.Dot(a.forward,m.forward)<.35f || lap==0 && p.z< -26)continue;
                float desired=a.speed+Clamp((gap-7)*.7f,-3,6);
                gas=Min(gas,Clamp01(desired-m.speed));
                brake=Max(brake,Clamp01((m.speed-desired)*.36f));
            }
        }
        if (reverse > 0)''')
pilot=pilot.replace("curve > 17 &&", "m.speed>10 && Abs(error)<16 && curve > 17 &&")
pilot=pilot.replace("if (index >= top + 2 && index <= top + 4)", "if (m.speed>7 && Abs(error)<55 && index >= top + 2 && index <= top + 4)")
pilot=pilot.replace("if (circle > 0)","if (circle > 0 && m.speed>6)")
pilot=pilot.replace("if (Abs(error) > 48)", "if(p.z>32 && p.z<155)speed=Min(speed,9.5f);\n        if (Abs(error) > 48)")
(out/'Pilot.cs').write_text(pilot)
drive=out/'Drive.cs'
step="                float hit = car.Step(step, turn, gas, brake, hand, valley);"
inject="                EnduranceInput(ref turn,ref gas,ref brake,ref hand);"
code=drive.read_text()
assert code.count(step)==1
if inject not in code:drive.write_text(code.replace(step,inject+'\n'+step))
(out/'Replay.cs').write_text(Path('Tools/Endurance/Replay.txt').read_text())
Path('Assets/Editor/Measure.cs').write_text((src/'Measure.txt').read_text().replace('Revised','Endurance'))
