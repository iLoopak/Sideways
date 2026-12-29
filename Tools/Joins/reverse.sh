#!/bin/bash
set -eu
for route in Ridge Port;do
  flags=ridge
  if test "$route" = Port; then flags="banks outer";fi
  for sky in 1 5; do
    for v in old new;do
      tool=base
      if test "$v" = new;then tool=play;fi
      n=${v}${route}Back${sky}
      bash Tools/Joins/$tool.sh "$n" Fleet "hill loop equipped tape reverse $flags" "$n" 1280 800 runa "$sky"
      grep -q '^PASS return' "Logs/$n.log"
    done
  done
done
