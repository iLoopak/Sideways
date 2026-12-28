from pathlib import Path
exec(Path('Tools/Workshop/qa.py').read_text().replace(",'ShopQA'",",'EstateQA'"))
s=p.read_text()
a=s.index('    Coach Fleetdriver;')
b=s.index('    string Artpath;',a)
part=s[a:b].replace('    Coach Fleetdriver;', '    Coach Fleetdriver;EstateCoach hillDriver;')
part=part.replace('Fleetdriver.Input(', 'if(hillDriver!=null)hillDriver.Input(car,out turn,out gas,out brake,out hand,!free);else Fleetdriver.Input(')
part=part.replace('var m=trial.mastery;', '''var m=trial.mastery;
        bool reverse=File.Exists(Fleetpath+"/reverse");
        bool hill=File.Exists(Fleetpath+"/hill");
        int route=hill?13:12;
        if(File.Exists(Fleetpath+"/survey")){
            inspecting=true;
            root.gameObject.SetActive(false);
            cam.orthographic=true;
            foreach(int z in new[]{225,310,390}){
                yield return null;
                cam.orthographicSize=z==225?28:46;
                cam.transform.rotation=Quaternion.Euler(90,0,0);
                cam.transform.position=Valley.P(z==225?-14:0,z,46);
                yield return Fleetend;FleetPhoto("Plan"+z);
            }
            Application.Quit();yield break;
        }''')
part=part.replace('FleetCheck(chosen.textured','FleetCheck(chosen.id==pick').replace('Read(12,','Read(route,').replace('==12','==route').replace('Index(12)','Index(route)').replace('free?4:12','free?4:route').replace('valley.freightOpen &&','(hill||valley.freightOpen) &&')
part=part.replace('Fleetdriver=new Coach(free);','if(hill)hillDriver=new EstateCoach(free,free&&reverse);else Fleetdriver=new Coach(free);')
part=part.replace('120+(target-5)*237,H-110','120+(target%5)*237,H-(target<5?150:110)').replace('n++<4200','n++<6900').replace('Fleetdriver.Done','(hill?hillDriver.Done:Fleetdriver.Done)')
part=part.replace('if(!timed && (stage','''if(!timed && hill && (stage switch {0=>car.pos.z>=249,1=>car.pos.z>=275,2=>car.pos.z>=308,3=>car.pos.z>=345,4=>car.pos.z>=386,5=>(reverse?-1:1)*car.pos.x<0,6=>car.pos.z<361,7=>car.pos.z<319,8=>car.pos.z<276,9=>car.pos.z<220,_=>false}))
                    FleetPhoto("Street"+stage++);
                if(!timed && !hill && (stage''').replace('stage==8','stage==(hill?10:8)')
part=part.replace('FleetCheck(car.spec==chosen && rec.score>0','if(hill&&chosen==Vehicle.Runa)FleetCheck(LoadBuild(chosen)[0]==1,"workshop saved");\n            FleetCheck(car.spec==chosen && rec.score>0')
part=part.replace('yield return FleetShot("Ghost");','yield return FleetShot("Ghost");FleetCheck(ghost.gameObject.activeSelf,"visible ghost");').replace('"return to hub"','"return to forest road"').replace('if(!timed && hill && (stage','if(!timed && hill && free && stage==0 && car.pos.z>230 && car.pos.z<230.22f)FleetPhoto("Approach");\n                if(!timed && hill && (stage')
s=s[:a]+part+s[b:]
coach=Path('Tools/Estate/Coach.txt').read_text()
p.write_text(s+'\n'+coach[coach.index('public sealed class EstateCoach'):]+'''
public partial class Valley {
    void SurveySite(){
        var path=System.Environment.GetEnvironmentVariable("SIDEWAYS_TEST");
        if(!string.IsNullOrEmpty(path)&&File.Exists(path+"/before"))return;
        var clock=System.Diagnostics.Stopwatch.StartNew();
        Terraces();
        Debug.Log("ESTATE build "+clock.ElapsedMilliseconds+" ms");
    }
}
'''.replace('File.Exists(path','System.IO.File.Exists(path'))
valley=drive/'Valley.cs'
valley.write_text(valley.read_text().replace('        Terraces();','        SurveySite();'))
