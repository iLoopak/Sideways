#!/bin/bash
set -eu
for r in A B C;do
 for sky in 1 5;do
  for build in control play;do
    name=finish${build}Hill$sky$r
    bash Tools/Finish/$build.sh "$name" Fleet "hill loop nocapture equipped" "$name" 1280 800 runa "$sky"
    grep -q '^PASS return' "Logs/$name.log"
  done
 done
done
for route in Ridge Port;do
 flags="ridge"
 if test "$route" = Port;then flags="banks outer reverse";fi
 for sky in 1 5;do
  if test "$route$sky" = Ridge1;then continue;fi
  for build in control play;do
    name=finish$build$route$sky
    bash Tools/Finish/$build.sh "$name" Fleet "hill loop timed nocapture equipped $flags" "$name" 1280 800 runa "$sky"
    grep -q '^PASS return' "Logs/$name.log"
  done
 done
done
