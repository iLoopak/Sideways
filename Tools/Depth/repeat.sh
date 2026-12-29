#!/bin/bash
set -eu
# Supplement capped drives with three short uncapped passes over the works.
for r in A B C;do
 for build in base play;do
  n=dLoop$build$r
  bash Tools/Depth/$build.sh "$n" Fleet "hill loop nocapture equipped fast probe timed" "$n" 1280 800 runa 1
  grep '^SAMPLE' Logs/"$n".log
 done
done
