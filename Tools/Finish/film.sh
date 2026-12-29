#!/bin/bash
set -eu
for route in "${@:2}";do
  flags=
  case $route in
    PortBack) flags="banks outer reverse";;
    Ridge) flags=ridge;;
  esac
  for sky in 1 5;do
    n=$1$route$sky
    bash Tools/Finish/play.sh "$n" Fleet "hill loop equipped study tape $flags" "$n" 1280 800 runa "$sky"
  done
done
