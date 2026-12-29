#!/bin/bash
set -eu
v=$1
for sky in 1 2 5; do
 n=$v"Tour"$sky
 bash Tools/Depth/play.sh "$n" Fleet "hill loop panorama equipped" "$n" 1280 800 runa "$sky"
 test -f Builds/QA/$n/site13-1.png
done
