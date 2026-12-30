from pathlib import Path
import sys
if 'clean' not in sys.argv and Path('Assets/Drive/Replay.cs').exists():raise SystemExit('Existing injection')
exec(Path('Tools/Shift/qa.py').read_text().replace(",'ShiftQA'",",'OpenRoadsQA'"))
s=p.read_text().replace('RidgeEntry()','Nearby()')
s=s.replace('if(File.Exists(Fleetpath+"/climate"))', 'if(File.Exists(Fleetpath+"/atlas")){yield return AtlasTour();yield break;}\n        if(File.Exists(Fleetpath+"/climate"))')
# Reuse Wave 22 judges. Only the inputs and locations of controls change.
for name in ['RaceTap','FleetTap','Tap']:
 t=f'yield return {name}(Key.Enter);'
 s=s.replace(t*3,t.replace('Enter','Q')+t*2)
for name,idx in [('Race','Index(race)'),('Fleet','index')]:
 s=s.replace(f'{name}Click(208,106+({idx}+.5f)*(H-190)/entries.Length)',f'{name}Click(208,156+({idx}%6+.5f)*(H-234)/6)')
for trigger in ['RaceTap(Key.Enter);\n        for(int i=0;i<Index(race)', 'FleetTap(Key.Enter);\n        int index=free', 'ProofTap(Key.Enter);\n        for(int i=0;i<Index(12)', 'FleetTap(Key.Enter);yield return FleetTap(Key.Enter);\n        yield return FleetTap(Key.RightArrow);yield return FleetShot("Grid")']:
 assert trigger in s
 s=s.replace(trigger,trigger.replace('Key.Enter','Key.Q',1))
s=s.replace('i<2;i++)yield return Tap(Key.None,GamepadButton.DpadDown)','i<5;i++)yield return Tap(Key.None,GamepadButton.DpadDown)')
s=s.replace('KeyShift(Key.Escape);yield return KeyShift(Key.UpArrow);yield return KeyShift();\n            RaceCheck(page==Page.Home','KeyShift(Key.Escape);yield return KeyShift(Key.UpArrow);yield return KeyShift(Key.UpArrow);yield return KeyShift();\n            RaceCheck(page==Page.Home')
s=s.replace('ApproachGate(ref turn,ref gas);return;', 'ApproachGate(ref turn,ref gas);if((Trials.gates[2]-car.pos).magnitude<5){gas=0;brake=car.speed>.4f?1:0;}return;')
s=s.replace('i<550&&trial.mode==4','i<550&&(near!=Index(2)||car.speed>.6f)').replace('aimGate=false;\n        long storm','aimGate=false;yield return FleetTap(Key.E);yield return FleetTap(Key.Enter);\n        long storm')
s=s.replace("if(aimGate&&trial.mode==4)","if(demo!=null&&trial.mode==2){demo.Input(car,dt,out turn,out gas,out brake,out hand);return;} if(aimGate&&trial.mode==4)")
s=s.replace('Fleetracing=true;\n        yield return FleetTap(Key.None,B.South);', """bool guided=File.Exists(Fleetpath+"/guided");
        if(guided){
            yield return FleetTap(Key.None,B.South);
            yield return FleetTap(Key.M);
            for(int j=0;j<entries.Length&&entries[marker].id!=Quays.Loop;j++)yield return FleetTap(Key.RightArrow);
            Fleetracing=true;yield return FleetTap(Key.Enter);
            FleetCheck(waypoint==Index(Quays.Loop)&&!trial.continuous&&preset==5,"two banks pinned");
        }else{
            Fleetracing=true;
            yield return FleetTap(Key.None,B.South);
        }""")
s=s.replace('&& trial.continuous && distance>430','&& (guided?waypoint==Index(Quays.Loop):trial.continuous) && distance>430')
p.write_text(s+Path('Tools/OpenRoads/Tour.txt').read_text())
