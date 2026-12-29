from pathlib import Path
p=Path('Assets/Drive/Effects.cs')
s=p.read_text()
assert 'if(hideRubber)' in s
p.write_text(s.replace('            if(hideRubber)rubber[cursor].GetComponent<MeshRenderer>().enabled=false;\n',''))
p=Path('Assets/Drive/Replay.cs')
s=p.read_text()
a=s.index('                if(late && n==')
s=s[:a]+s[s.index('                if(test&&n==',a):]
p.write_text(s.replace('    bool hideRubber;\n','').replace('        bool late=Flag("late");hideRubber=late;\n',''))
