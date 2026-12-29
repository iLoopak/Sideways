from pathlib import Path
import sys
p=Path('Assets/Drive/Drive.cs')
normal='        StartCoroutine(PrimeTyres());'
qa='        if(!System.IO.File.Exists(System.Environment.GetEnvironmentVariable("SIDEWAYS_TEST")+"/cold"))StartCoroutine(PrimeTyres());'
old,new=(qa,normal) if 'restore' in sys.argv else (normal,qa)
s=p.read_text()
assert old in s
p.write_text(s.replace(old,new))
