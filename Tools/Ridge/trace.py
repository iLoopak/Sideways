"""Optional investigation on a previously instrumented disposable checkout."""
from pathlib import Path
p=Path("Assets/Drive/Replay.cs")
s=p.read_text()
a=s.index('        using(var file=new StreamWriter(Fleetpath+"/frames.csv"))')
b=s.index('        Debug.Log($"COST {pick}',a)
part=s[a:b].replace('                file.WriteLine($"{steps}', '''                stamp[n]=clock.Elapsed.TotalMilliseconds;
                focusTrace[n]=Application.isFocused;
                collections[n]=System.GC.CollectionCount(0);
                drawTrace[n]=draws.LastValue;
                if(!quiet)file.WriteLine($"{steps}''')
p.write_text(s[:a]+'''        bool quiet=File.Exists(Fleetpath+"/quiet");
        double[] stamp=new double[16001];
        long[] drawTrace=new long[16001];
        bool[] focusTrace=new bool[16001];
        int[] collections=new int[16001];
'''+part+'''        using(var trace=new StreamWriter(Fleetpath+"/trace.csv")){
            trace.WriteLine("frame,ms,focus,gc,draws");
            for(int i=1;i<=n&&stamp[i]>0;i++)trace.WriteLine($"{i},{stamp[i]:F4},{focusTrace[i]},{collections[i]},{drawTrace[i]}");
        }
'''+s[b:])
