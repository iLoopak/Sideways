from pathlib import Path
import sys
if 'clean' not in sys.argv and Path('Assets/Drive/Replay.cs').exists():
    raise SystemExit('Existing QA injection. Archive it with the original harness before installing Passage.')
exec(Path('Tools/Shift/qa.py').read_text().replace(",'ShiftQA'",",'PassageQA'"))
s=p.read_text()
s=s.replace('if(File.Exists(Fleetpath+"/panorama"))','if(File.Exists(Fleetpath+"/watch")){yield return WaterWatch();yield break;}\n        if(File.Exists(Fleetpath+"/panorama"))')
s=s.replace('if(!timed && n%90==0)FleetPhoto("Quay"+n/90);','''if(!timed && n%90==0)FleetPhoto("Quay"+n/90);
                    if(passageFilm && (n>=2040&&n<=2699 || n>=3000&&n<3960 || n>=4215&&n<4755 || n>=4980&&n<5700) && n%3==0)FleetPhoto($"run{n:D4}",true);''')
s=s.replace('bool tape=File.Exists','bool passageFilm=Flag("crossing");bool tape=File.Exists')
p.write_text(s+Path('Tools/Passage/Watch.txt').read_text())
