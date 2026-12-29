"""Install only in an isolated QA checkout, with a restore guard."""
from pathlib import Path
import sys
drive=Path('Assets/Drive')
p=drive/'Replay.cs'
if 'clean' in sys.argv:
 assert p.exists() and '// Chapter tests' in p.read_text()
 from tempfile import mkdtemp
 archive=Path(mkdtemp(dir='Builds/QA/ShiftInjection'))
 for f in [p,drive/'RoadChecks.cs',drive/'Pilot.cs',Path('Assets/Editor/Measure.cs')]:
  if f.exists():f.rename(archive/f.name)
  if Path(str(f)+'.meta').exists():Path(str(f)+'.meta').rename(archive/(f.name+'.meta'))
 sys.exit()
if not p.exists():
 for name in ['Pilot','RoadChecks']:
  assert not (drive/(name+'.cs')).exists()
 assert not Path('Assets/Editor/Measure.cs').exists()
 Path('Builds/QA/ShiftInjection').mkdir(exist_ok=True)
 files=[drive/(name+'.cs') for name in ['Board','Hud','Valley']]
 # Run the existing instruments, but keep production scripts unchanged on disk.
 orig=[f.read_text() for f in files]
 try:
  exec(Path('Tools/Depth/qa.py').read_text().replace(",'DepthQA'",",'ShiftQA'"))
  exec(Path('Tools/Depth/focus.py').read_text())
  exec(Path('Tools/Depth/tag.py').read_text())
 finally:
  for f,s in zip(files,orig):f.write_text(s)
 s=p.read_text()
 assert 'void RaceTestStart' in s
 s=s.replace('case "Race":RaceTestStart();','case "Shift":case "Race":RaceTestStart();').replace('case "Race":RaceReplay','case "Shift":ShiftControls(ref turn,ref gas,ref brake,ref hand);break;case "Race":RaceReplay')
 s=s.replace('StartCoroutine(RaceSession());','StartCoroutine(fixture=="Shift"?ChapterTest():RaceSession());')
 s=s.replace('++Raceserial%2==0','++Raceserial%3==0').replace('Raceserial/2:D4','Raceserial/3:D4')
 a=Path('Tools/Fleet/Pilot.txt').read_text()
 s+='\n'+a[a.index('public class Pilot'):].replace('Pilot','MillPilot')+'\n// Chapter tests\n'
else:
 assert '// Chapter tests' in p.read_text()
 s=p.read_text().split('// Chapter tests\n')[0]+'// Chapter tests\n'
assert 'case "Shift":ShiftControls' in s and 'ChapterTest()' in s
p.write_text(s+Path('Tools/Shift/Chapter.txt').read_text())
