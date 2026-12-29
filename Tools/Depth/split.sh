#!/bin/bash
set -eu
for r in A B; do
 for v in wake lightPlayer;do
 n=dFast$v$r
 bash Tools/Depth/$v.sh "$n" Fleet "hill loop nocapture equipped fast probe timed" "$n" 1280 800 runa 1
 grep '^SAMPLE' Logs/"$n".log
 done
done
