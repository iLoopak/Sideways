from pathlib import Path
exec(Path("Tools/Joins/qa.py").read_text().replace(",'JoinsQA'",",'FinishQA'"))
p=Path("Assets/Drive/Replay.cs")
s=p.read_text().replace("    void FleetTestStart()",'''    bool noPhoto,study;
    void FleetTestStart()''').replace("        stageTimer.Start();",'''        noPhoto=File.Exists(Fleetpath+"/nocapture");
        study=File.Exists(Fleetpath+"/study");
        stageTimer.Start();''').replace("        Fleettex.ReadPixels",'''        if(noPhoto)return;
        Fleettex.ReadPixels''').replace("        long sum=0,peakDraw=0,peakMem=0;",'''        if(File.Exists(Fleetpath+"/low")){
            inspecting=true;
            root.gameObject.SetActive(false);
            for(int j=0;j<7;j++){
                yield return null;
                Vector3 A(float x,float z,float h)=>Valley.P(x,z,h);
                Vector3 at=j switch{
                    0=>A(4,17,5),1=>A(Valley.Road(218),218,4),2=>A(0,259,5),
                    3=>A(Ridge.X(-1,483),483,5),4=>A(214,-34,5),5=>A(Quays.East,-32,7),_=>A(Quays.East-20,-20,6)};
                Vector3 to=j switch{
                    0=>A(9,8,0),1=>A(Valley.Road(228),228,0),2=>A(6,265,0),
                    3=>A(Ridge.X(-1,493),493,0),4=>A(214,-44,0),5=>A(Quays.East,-43,0),_=>A(506,-11,0)};
                cam.transform.position=at;cam.transform.LookAt(to);
                yield return Fleetend;FleetPhoto("Close"+j);
            }
            Application.Quit();yield break;
        }
        long sum=0,peakDraw=0,peakMem=0;''').replace("                if(tape&&",'''                if(study&&(n==128||n==316||n==508||n==938||n==1582||n==2092||n==2341||n==2404||n==2641||n==3088||n==3580))FleetPhoto("Study"+n);
                if(tape&&''')
p.write_text(s)
