from pathlib import Path
exec(Path('Tools/Climate/qa.py').read_text().replace(",'ClimateQA'",",'RidgeQA'"))
s=p.read_text()
a=s.index('    IEnumerator RaceSession()')
b=s.index('    void RaceReplay(',a)
r=s[a:b].replace('string record=Duel.Key(car.spec,1);','''bool high=File.Exists(Racepath+"/ridge");
        int race=high?16:11;
        string record=Duel.Key(car.spec,1,high);''').replace('==11','==race').replace('Index(11)','Index(race)').replace('n++<2150','n++<4300').replace('car.pos.z<33','car.pos.z<(high?468:33)').replace('RaceCheck(r.At(1)==','if(high)RaceCheck(r.grid[1].finish>0&&r.grid[2].finish>0&&r.You.gate==10,"all three finish");else RaceCheck(r.At(1)==').replace('Duel.Key(car.spec,0)','Duel.Key(car.spec,0,high)').replace('i<1930','i<4400').replace('yield return RaceTap(Key.None,B.North);','yield return RaceWait(12);yield return RaceTap(Key.None,B.North);')
s=s[:a]+r+s[b:].replace('!Raceracing||trial.mode!=11','!Raceracing||!Ridge.Rival(trial.mode)')
s=s.replace('Coach Fleetdriver;', 'RidgeCoach ridgeDriver; Coach Fleetdriver;').replace('if(hillDriver!=null)hillDriver.Input','if(ridgeDriver!=null)ridgeDriver.Input(car,out turn,out gas,out brake,out hand,!free);else if(hillDriver!=null)hillDriver.Input')
s=s.replace('int route=hill?13:12;', '''bool high=File.Exists(Fleetpath+"/ridge");
        bool enter=File.Exists(Fleetpath+"/enter");
        int route=high?(File.Exists(Fleetpath+"/pass")?15:14):hill?13:12;''')
s=s.replace('if(hill)hillDriver=new','if(high)ridgeDriver=new RidgeCoach(free?4:route,reverse);else if(hill)hillDriver=new').replace('free?1:Index(route)','free?1:Index(route)').replace('n++<6900','n++<16000').replace('(hill?hillDriver.Done:Fleetdriver.Done)','(high?ridgeDriver.Done:hill?hillDriver.Done:Fleetdriver.Done)')
s=s.replace('if(free&&Fleetmovie)skyTicks+=48;', '''if(high){
                    if(!timed && n%120==0)FleetPhoto("View"+n/120);
                    if(enter&&trial.continuous&&car.pos.z>=290)yield return FleetTap(Key.G);
                    if(enter&&RidgeEntry()>=0){
                        yield return FleetShot("Nearby");
                        yield return FleetTap(Key.E);
                        FleetCheck(page==Page.Routes&&Choice.id==14,"local board");
                        Application.Quit();yield break;
                    }
                    continue;
                }
                if(free&&Fleetmovie)skyTicks+=48;''').replace('stage==(hill?10:8) && trial.continuous','(high||stage==(hill?10:8)) && trial.continuous')
s=s.replace('new[]{225,310,390}','new[]{410,522,621,724,904}').replace('z==225?28:46','z==410?46:75')
coach=Path('Tools/Ridge/Coach.txt').read_text()
p.write_text(s+'\n'+coach[coach.index('public sealed class RidgeCoach'):])
