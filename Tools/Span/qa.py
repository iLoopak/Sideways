from pathlib import Path
exec(Path('Tools/Chain/qa.py').read_text().replace(",'ChainQA'",",'SpanQA'"))
s=p.read_text()
s=s.replace('if(count==42)RacePhoto', '''if(!timed&&a.last==a.gallery&&a.Age>=0&&a.Age<132&&a.Age%8==0)RacePhoto("Fold"+a.Age);
                if(count==42)RacePhoto''')
s=s.replace('timber=','bridge=')
if Path('Tools/Span/interrupt.txt').exists():
    s=s.replace('        int count=0;int bill=','        if(FlagShift("interrupt")){yield return InterruptSpan();yield break;}\n        int count=0;int bill=')
    s+=Path('Tools/Span/interrupt.txt').read_text()
p.write_text(s)
