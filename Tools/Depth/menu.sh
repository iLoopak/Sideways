#!/bin/bash
set -eu
# The older film switch increases menu dwell times. nocapture returns
# before ReadPixels on every attempt. Sky is locked dry.
for r in A B; do
 for v in base play;do
 n=dDwell$v$r
 bash Tools/Depth/$v.sh "$n" Fleet "hill loop nocapture equipped film probe timed" "$n" 1280 800 runa 1
 grep '^SAMPLE' Logs/"$n".log
 done
done
