from pathlib import Path
exec(Path('Tools/Ridge/qa.py').read_text().replace(",'RidgeQA'",",'BanksQA'"))
p=Path('Assets/Drive/Replay.cs')
s=p.read_text().replace('RidgeCoach ridgeDriver;', 'QuayCoach quayDriver; RidgeCoach ridgeDriver;').replace('if(ridgeDriver!=null)ridgeDriver.Input','if(quayDriver!=null)quayDriver.Input(car,out turn,out gas,out brake,out hand,!free);else if(ridgeDriver!=null)ridgeDriver.Input')
s=s.replace('int route=high?', '''bool banks=File.Exists(Fleetpath+"/banks"),outer=File.Exists(Fleetpath+"/outer");
        int route=banks?(outer?18:17):high?''').replace('if(high)ridgeDriver=new','if(banks)quayDriver=new QuayCoach(free?4:route,reverse,outer);else if(high)ridgeDriver=new').replace('(high?ridgeDriver.Done','(banks?quayDriver.Done:high?ridgeDriver.Done').replace('(high||stage==','(banks||high||stage==')
s=s.replace('float x=car.pos.x;\n                if(high){','''float x=car.pos.x;
                if(banks){
                    if(!timed && n%90==0)FleetPhoto("Quay"+n/90);
                    if(enter&&trial.continuous&&car.pos.x>=98)yield return FleetTap(Key.G);
                    if(enter&&RidgeEntry()>=0){
                        yield return FleetShot("Nearby");
                        yield return FleetTap(Key.E);
                        FleetCheck(page==Page.Routes&&Choice.id==18,"nearby board");
                        Application.Quit();yield break;
                    }
                    continue;
                }
                if(high){''')
s=s.replace('new[]{410,522,621,724,904}','new[]{102,214,287,364,420,540}').replace('z==410?46:75','65').replace('Valley.P(z==225?-14:0,z,46)','Valley.P(z,z==102?-32:z==364?-94:-48,36)')
s=s.replace('m.total==0,"retry");','''m.total==0,"retry");
            if(banks&&File.Exists(Fleetpath+"/dnf")){
                for(int wait=0;wait<7200&&page==Page.Drive;wait++)yield return null;
                FleetCheck(page==Page.Result&&m.failed&&Mastery.Read(route,car.spec)?.score==points,"timeout preserves best");
            }''')
coach=Path('Tools/Banks/Coach.txt').read_text()
p.write_text(s+'\n'+coach[coach.index('public sealed class QuayCoach'):])
exec(Path('Tools/Ridge/trace.py').read_text())
