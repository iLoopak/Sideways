from pathlib import Path
exec(Path('Tools/OpenRoads/qa.py').read_text().replace(",'OpenRoadsQA'",",'ChainQA'"))
s=p.read_text()
s=s.replace('case "Shift":case "Race":RaceTestStart();','case "Chain":case "Shift":case "Race":RaceTestStart();')
s=s.replace('case "Shift":ShiftControls','case "Chain":StagePilot(ref turn,ref gas,ref brake,ref hand);break;case "Shift":ShiftControls')
s=s.replace('StartCoroutine(fixture=="Shift"?ChapterTest():RaceSession());','StartCoroutine(fixture=="Chain"?StageTour():fixture=="Shift"?ChapterTest():RaceSession());')
s=s.replace("++Raceserial%3==0","++Raceserial%2==0").replace("Raceserial/3:D4","Raceserial/2:D4")
p.write_text(s+Path('Tools/Chain/Tour.txt').read_text())
