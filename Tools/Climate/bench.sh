#!/bin/bash
set -eu
# Same Wave 14 driver, same fitted vehicle and camera. Each player signs its own isolated test bundle.
for round in Warm A B C;do
  for condition in Old Day Rain; do
    name=climate$condition$round
    uptime
    case $condition in
      Old) bash Tools/Estate/play.sh "$name" Fleet "hill loop equipped" ;;
      Day) bash Tools/Climate/play.sh "$name" Fleet "hill loop equipped" "$name" 1280 800 runa 1 ;;
      Rain) bash Tools/Climate/play.sh "$name" Fleet "hill loop equipped" "$name" 1280 800 runa 5 ;;
    esac
  done
done
