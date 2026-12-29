#!/bin/bash
set -eu
out=Evidence/Finish
for suite in Duel Estate Ridge Banks;do bash Tools/$suite/run.sh > "$out/$suite.txt";done
sed -e 's@Evidence/Imports@Evidence/Finish@g' -e 's/Freight,Imports/Freight,Finish/' Tools/Imports/benchmark.sh |bash > Logs/finishHandling.log
cmp Evidence/{Joins,Finish}/Handling.txt
cmp Evidence/{Joins,Finish}/Fleet.txt
for suite in Estate Ridge Banks;do
  ref=$suite
  if test "$suite" = Banks;then ref=Profiles;fi
  diff <(sed -e '/Time Elapsed/d;s/ *$//' Evidence/Banks/$ref.txt) <(sed -e '/Time Elapsed/d;s/ *$//' "$out/$suite.txt")
done
sed -i '' 's/ *$//' "$out/Ridge.txt"
