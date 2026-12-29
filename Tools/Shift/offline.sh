#!/bin/bash
set -eu
out=Evidence/Shift
for suite in Duel Estate Ridge Banks;do bash Tools/$suite/run.sh > "$out/$suite.txt";done
sed -e 's@Evidence/Imports@Evidence/Shift@g' -e 's/Freight,Imports/Freight,Shift/' Tools/Imports/benchmark.sh |bash > Logs/shiftHandling.log
cmp Evidence/{Depth,Shift}/Handling.txt
cmp Evidence/{Depth,Shift}/Fleet.txt
for suite in Estate Ridge Banks;do
  ref=$suite
  if test "$suite" = Banks;then ref=Profiles;fi
  diff <(sed -e '/Time Elapsed/d;s/ *$//' Evidence/Banks/$ref.txt) <(sed -e '/Time Elapsed/d;s/ *$//' "$out/$suite.txt")
done
sed -i '' 's/ *$//' "$out/Ridge.txt"
