#!/bin/bash
set -eu
out=Evidence/Passage
for suite in Duel Estate Ridge Banks;do bash Tools/$suite/run.sh > "$out/$suite.txt";done
sed -e 's@Evidence/Imports@Evidence/Passage@g' -e 's/Freight,Imports/Freight,Passage/' Tools/Imports/benchmark.sh |bash > Logs/passageHandling.log
cmp Evidence/{Shift,Passage}/Handling.txt
cmp Evidence/{Shift,Passage}/Fleet.txt
for suite in Estate Ridge Banks;do
  ref=$suite
  if test "$suite" = Banks;then ref=Profiles;fi
  diff <(sed -e '/Time Elapsed/d;s/ *$//' Evidence/Banks/$ref.txt) <(sed -e '/Time Elapsed/d;s/ *$//' "$out/$suite.txt")
done
sed -i '' 's/ *$//' "$out/Ridge.txt"
