#!/bin/bash
set -eu
bash Tools/Depth/capture.sh dLight
for rec in film nocapture; do
 n=dLightdust$rec
 extra=
 if [[ $rec == nocapture ]];then extra=$rec;fi
 bash Tools/Depth/play.sh "$n" Fleet "burn $extra soil hill loop equipped timed" "$n" 1280 800 runa 1
 grep '^SAMPLE' Logs/"$n".log
done
for build in base play;do
 n=dLight$build
 bash Tools/Depth/$build.sh "$n" Fleet "hill loop nocapture equipped" "$n" 1280 800 runa 2
 grep -q '^PASS return' Logs/"$n".log
done
