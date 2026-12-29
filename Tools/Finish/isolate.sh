#!/bin/bash
set -eu
for sky in 1 5; do
 for mask in base asphalt soil contact;do
   n=knock$mask$sky
   bash Tools/Finish/play.sh "$n" Fleet "hill loop equipped study $mask" "$n" 1280 800 runa "$sky"
 done
done
