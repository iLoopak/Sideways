from pathlib import Path
src=Path('Tools/Imports/qa.py').read_text().replace('ImportsQA','ShopQA')
src=src.replace(" ('Street',"," ('Proof','Workshop/Loop','path kb pointer controller key button qaMouse click movie racing serial tex end Check Keys Photo Movie Wait Shot Tap Click Session driver free restarts steps hit distance gap dirt lastProbe'),\n ('Street',").replace("['Street',","['Proof','Street',").replace('if(fixture=="Fleet")FleetCount','if(fixture=="Proof")ProofCountRestart();\n        if(fixture=="Fleet")FleetCount').replace('if(fixture=="Fleet")FleetSample','if(fixture=="Proof")ProofSampleStep(dt,impact);\n        if(fixture=="Fleet")FleetSample')
exec(src)
p=drive/'Replay.cs'
s=p.read_text().replace('if(!v.textured)continue;','').replace('        Cars();\n        for(int i=0;i<20;', '        SeedWorkshop();Cars();\n        for(int i=0;i<20;')
s=s.replace('yield return FleetShot("Title");','''if(File.Exists(Fleetpath+"/equipped"))SeedWorkshop();
        if(File.Exists(Fleetpath+"/tour")){
            var v=Vehicle.Standard;
            PlayerPrefs.SetString(BuildKey(v,0),"unknown");
            PlayerPrefs.SetString(BuildKey(v,1),"step");
            FleetCheck(LoadBuild(v)[0]==0&&LoadBuild(v)[1]==0,"invalid and locked fallback");
            yield return FleetTap(Key.DownArrow);yield return FleetTap(Key.Enter);yield return FleetTap(Key.None,B.West);
            yield return FleetShot("Locked");
            yield return FleetClick(885,H*.5f-246+55+4*36+14);
            yield return FleetTap(Key.None,B.DpadRight);
            yield return FleetClick(891,H*.5f+186);
            FleetCheck(working&&LoadBuild(v)[4]==2,"pointer and pad paint");
            yield return FleetShot("Paint");
            yield return FleetTap(Key.DownArrow);yield return FleetTap(Key.Enter);
            FleetCheck(LoadBuild(v)[5]==1&&LoadBuild(Vehicle.Pico)[5]==0,"per-car vinyl");
            yield return FleetShot("Vinyl");
            yield return FleetTap(Key.DownArrow);yield return FleetTap(Key.Enter);
            FleetCheck(LoadBuild(v)[4]==0&&LoadBuild(v)[5]==0,"restore stock");
            Application.Quit();yield break;
        }
        yield return FleetShot("Title");''')
s+="""
public partial class Drive {
    void SeedWorkshop(){
        foreach(var v in Vehicle.All){
            foreach(int route in new[]{5,6,7,12}){
                int n=trial.Goal(route,1);
                var r=new Mastery.Record{score=n,splits=new[]{n,0,0,0,0},poses=new V[2]};
                PlayerPrefs.SetString(Mastery.Key(route,v),JsonUtility.ToJson(r));
            }
            PlayerPrefs.SetInt(CleanKey(v),1);
            int i=System.Array.IndexOf(Vehicle.All,v);
            for(int c=0;c<6;c++)PlayerPrefs.SetString(BuildKey(v,c),choices[c][c==4?1+i%3:c==5?1+i%2:1]);
            Debug.Log("KIT "+v.id+" "+string.Join(",",LoadBuild(v)));
        }
        Body();
    }
}
"""
p.write_text(s)
