#!/bin/bash
set -eu
route=$1;shift
flags=
if [[ $route == Ridge ]];then flags=ridge;fi
for method in "$@"; do
 n=depth$method$route
 bash Tools/Depth/play.sh "$n" Fleet "hill $flags loop equipped timed probe $method nocapture" "$n" 1280 800 runa 1
 grep '^SAMPLE' Logs/"$n".log
done
