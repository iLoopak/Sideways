from pathlib import Path
exec(Path("Tools/Estate/qa.py").read_text().replace(",'EstateQA'",",'ClimateQA'"))
s=p.read_text()
a=s.index('    void FleetReplay(')
b=s.index('    string Artpath;',a)
part=s[a:b].replace('if(!Fleetracing)return;', 'if(aimGate&&trial.mode==4){ApproachGate(ref turn,ref gas);return;}\n        if(!Fleetracing)return;')
part=part.replace('if(File.Exists(Fleetpath+"/equipped"))SeedWorkshop();','''if(File.Exists(Fleetpath+"/climate")){yield return ClimateTour();yield break;}
        if(File.Exists(Fleetpath+"/views")){yield return Observatory();yield break;}
        if(File.Exists(Fleetpath+"/equipped"))SeedWorkshop();
        if(File.Exists(Fleetpath+"/sky"))ChangeSky(int.Parse(File.ReadAllText(Fleetpath+"/sky"))-preset);''')
part=part.replace('if(!timed && hill && free && stage==0','''if(free&&Fleetmovie)skyTicks+=48;
                if(!timed && hill && free && stage==0''')
part=part.replace('FleetCheck(page==Page.Drive && m.sector==0','Debug.Log($"RETRY page={page} focus={focus} frame={Time.frameCount} focused={Application.isFocused}");\n            FleetCheck(page==Page.Drive && m.sector==0')
part=part.replace('FleetCheck(restarts==starts','if(free)FleetCheck(!PlayerPrefs.HasKey("svit.event."+pick+".4")&&trial.mode==4,"no event write");\n        FleetCheck(restarts==starts')
s=s[:a]+part+s[b:]
s=s.replace('if(File.Exists(Fleetpath+"/tour")){','if(File.Exists(Fleetpath+"/tour")){yield return FleetWait(20);')
s=s.replace('yield return FleetTap(Key.None,B.North);','yield return FleetWait(12);yield return FleetTap(Key.None,B.North);')
p.write_text(s+'\n'+Path('Tools/Climate/Weather.txt').read_text())
board=drive/'Board.cs'
board.write_text(board.read_text().replace('        if(page==Page.Drive||page==Page.Result)','        if(page==Page.Result&&g!=null&&g.wasUpdatedThisFrame)Debug.Log($"RESULT north={g.buttonNorth.wasPressedThisFrame} raw={g.buttonNorth.isPressed} frame={Time.frameCount}");\n        if(page==Page.Drive||page==Page.Result)'))
