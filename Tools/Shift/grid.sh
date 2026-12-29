#!/bin/bash
# Vary the human driver's launch delay only. Use the existing offline pass solver.
set -eu
bash Tools/Duel/run.sh > Evidence/Shift/Duel.txt
folder=Builds/QA/ShiftGrid
mkdir -p "$folder"
cp Tools/Duel/Road.cs "$folder/"
sed -e 's@../../Assets@../../../Assets@g;s@../../Builds@../../../Builds@g' Tools/Duel/Duel.csproj > "$folder/Grid.csproj"
sed '/    static void Rules()/,$d' Tools/Duel/Bench.cs > "$folder/Bench.cs"
cat >> "$folder/Bench.cs" <<'CS'
    static void Main(){
        for(int i=30;i<=210;i+=15){
            var d=Run(Vehicle.Standard,0,2,i);
            var p=d.You;var iva=d.grid[1];var radek=d.grid[2];
            if(p.finish>0 && d.Place(p)==1 && p.Score>0 && radek.finish>0 && radek.finish<p.finish && p.finish<iva.finish){
                Console.WriteLine($"Launch hold {i} ticks");Show(d);return;
            }
        }
        throw new Exception("No second-place style win");
    }
}
CS
dotnet run --project "$folder" -p:NuGetAudit=false > Evidence/Shift/Grid.txt
cat Evidence/Shift/Grid.txt
