#!/bin/bash
set -eu
for route in Hill Ridge Port;do
  flags=timed
  rounds="A B C"
  case $route in
    Hill) flags= ;;
    Ridge) flags="timed ridge"; rounds=A ;;
    Port) flags="timed banks outer"; rounds=A ;;
  esac
  for r in $rounds;do
    for sky in 1 5; do
      for ver in base play;do
        n=pace$ver$route$sky$r
        uptime
        bash Tools/Joins/$ver.sh "$n" Fleet "hill loop equipped $flags" "$n" 1280 800 runa "$sky"
        grep -q '^PASS return' "Logs/$n.log"
      done
    done
  done
done
