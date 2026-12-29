#!/bin/bash
set -eu
for route in Hill Ridge Port;do
 extra=
 case "$route" in
  Ridge) extra="ridge timed";;
  Port) extra="banks outer reverse timed";;
 esac
 for sky in 1 5; do
  repeat=A
  if [[ $route == Hill || $route$sky == Ridge1 ]]; then repeat="A B C";fi
  for r in $repeat;do
   n=dFinal$route$sky$r
   bash Tools/Depth/play.sh "$n" Fleet "hill loop nocapture equipped $extra" "$n" 1280 800 runa "$sky"
   grep -q '^PASS return' Logs/"$n".log
  done
 done
done
