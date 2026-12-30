#!/bin/bash
set -eu
out=Evidence/OpenRoads
for suite in Duel Estate Ridge Banks;do bash Tools/$suite/run.sh > "$out/$suite.txt";done
sed -e 's@Evidence/Imports@Evidence/OpenRoads@g' -e 's/Freight,Imports/Freight,OpenRoads/' Tools/Imports/benchmark.sh |bash > Logs/openHandling.log
cmp Evidence/{Passage,OpenRoads}/Handling.txt
cmp Evidence/{Passage,OpenRoads}/Fleet.txt
for suite in Estate Ridge Banks;do
  ref=$suite
  if test "$suite" = Banks;then ref=Profiles;fi
  diff <(sed -e '/Time Elapsed/d;s/ *$//' Evidence/Banks/$ref.txt) <(sed -e '/Time Elapsed/d;s/ *$//' "$out/$suite.txt")
done
sed -i '' 's/ *$//' "$out/Ridge.txt"
