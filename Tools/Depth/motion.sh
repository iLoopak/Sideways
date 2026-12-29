#!/bin/bash
set -eu
v=$1
for name in smoke rain dust;do
 sky=1; flag=
 if [[ $name == rain ]];then sky=5;fi
 if [[ $name == dust ]];then flag=soil;fi
 for rec in film nocapture;do
  n=$v$name$rec
  extra=
  if [[ $rec == nocapture ]];then extra=$rec;fi
  bash Tools/Depth/play.sh "$n" Fleet "burn $extra $flag hill loop equipped timed" "$n" 1280 800 runa "$sky"
  grep '^SAMPLE' Logs/"$n".log
 done
done
