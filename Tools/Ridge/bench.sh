#!/bin/bash
set -eu
for round in Warm A B C;do
  for condition in Old Day Rain; do
    name=ridge$condition$round
    uptime
    case $condition in
      Old) bash Tools/Climate/play.sh "$name" Fleet "hill loop equipped" "$name" 1280 800 runa 1 ;;
      Day) bash Tools/Ridge/play.sh "$name" Fleet "hill loop equipped" "$name" 1280 800 runa 1 ;;
      Rain) bash Tools/Ridge/play.sh "$name" Fleet "hill loop equipped" "$name" 1280 800 runa 5 ;;
    esac
  done
done
for round in A B C;do
  for condition in Day Rain; do
    name=high$condition$round
    sky=1
    if test "$condition" = Rain;then sky=5;fi
    uptime
    bash Tools/Ridge/play.sh "$name" Fleet "hill ridge loop equipped timed" "$name" 1280 800 runa "$sky"
  done
done
