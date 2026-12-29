from pathlib import Path
exec(Path("Tools/Banks/qa.py").read_text().replace(",'BanksQA'",",'JoinsQA'"))
p=Path("Assets/Drive/Replay.cs")
s=p.read_text()
a=s.index('            cam.orthographic=true;',s.index('if(File.Exists(Fleetpath+"/survey"))'))
b=s.index('            Application.Quit()',a)
s=s[:a]+'''            cam.orthographic=false;
            cam.fieldOfView=51;
            for(int j=0;j<7;j++){
                yield return null;
                Vector3 Eye(float x,float z,float h)=>Valley.P(x,z,h);
                Vector3 a=j switch{
                    0=>Eye(Valley.Road(223),223,3),1=>Eye(Estate.Centre(1,269),269,4),2=>Eye(-27,425,5),
                    3=>Eye(Ridge.X(1,459),459,4),4=>Eye(70,-34,3),5=>Eye(214,-30,4),_=>Eye(344,-125,3)};
                Vector3 b=j switch{
                    0=>Eye(Estate.Centre(1,246),246,0),1=>Eye(Estate.Centre(1,246),246,0),2=>Eye(Ridge.X(-1,449),449,0),
                    3=>Eye(27,426,0),4=>Eye(96,-34,0),5=>Eye(214,-53,0),_=>Eye(368,-124,0)};
                cam.transform.position=a;cam.transform.LookAt(b);
                yield return Fleetend;FleetPhoto("Low"+j);
            }
'''+s[b:]
s=s.replace('bool quiet=File.Exists','bool tape=File.Exists(Fleetpath+"/tape"); bool quiet=File.Exists').replace('sum+=draws.LastValue;', '''if(tape&&(n-1)%3==0)FleetPhoto($"f{(n-1)/3:D5}",true);
                sum+=draws.LastValue;''').replace('Fleettex.EncodeToJPG(90)','Fleettex.EncodeToJPG(83)')
p.write_text(s)
exec(Path('Tools/Joins/phase.py').read_text())
