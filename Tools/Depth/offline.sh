#!/bin/bash
set -eu
out=Evidence/Depth
for suite in Duel Estate Ridge Banks;do bash Tools/$suite/run.sh > "$out/$suite.txt";done
sed -e 's@Evidence/Imports@Evidence/Depth@g' -e 's/Freight,Imports/Freight,Depth/' Tools/Imports/benchmark.sh |bash > Logs/depthHandling.log
cmp Evidence/{Finish,Depth}/Handling.txt
cmp Evidence/{Finish,Depth}/Fleet.txt
for suite in Estate Ridge Banks;do
  ref=$suite
  if test "$suite" = Banks;then ref=Profiles;fi
  diff <(sed -e '/Time Elapsed/d;s/ *$//' Evidence/Banks/$ref.txt) <(sed -e '/Time Elapsed/d;s/ *$//' "$out/$suite.txt")
done
sed -i '' 's/ *$//' "$out/Ridge.txt"
