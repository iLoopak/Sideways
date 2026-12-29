"""One disposable diagnostic build between the air and trail passes."""
from pathlib import Path
effects=Path("Assets/Drive/Effects.cs")
s=effects.read_text()
needle='            rubber[cursor] = marks.Bake("Rubber", tread, false);'
assert needle in s
effects.write_text(s.replace(needle,needle+'''
            if(hideRubber)rubber[cursor].GetComponent<MeshRenderer>().enabled=false;'''))
p=Path("Assets/Drive/Replay.cs")
s=p.read_text().replace('    int photoStep;', '    bool hideRubber;')
s=s.replace('        bool test=Flag','        bool late=Flag("late");hideRubber=late;\n        bool test=Flag')
s=s.replace('                if(test&&n==', '''                if(late && n==(high?7751:395)){
                    hideRubber=false;
                    foreach(var mark in rubber)if(mark)mark.GetComponent<MeshRenderer>().enabled=true;
                }
                if(test&&n==''')
p.write_text(s)
