#!/bin/bash
set -eu
for route in "${@:2}";do
 for sky in 1 5; do
  name=$1$route$sky
  case $route in
    Hill) flags="" ;;
    Ridge) flags="ridge" ;;
    Port) flags="banks outer" ;;
  esac
  bash Tools/Joins/play.sh "$name" Fleet "hill loop equipped tape $flags" "$name" 1280 800 runa "$sky"
 done
done
