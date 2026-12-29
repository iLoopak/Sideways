#!/bin/bash
set -eu
for sky in 1 2 5; do
 if [[ $sky == 2 ]]; then
   bash Tools/Depth/base.sh d19Hill2 Fleet "hill loop equipped tape study" d19Hill2 1280 800 runa 2
 fi
 n=d20Hill$sky
 bash Tools/Depth/play.sh "$n" Fleet "hill loop equipped tape study" "$n" 1280 800 runa "$sky"
 grep -q '^PASS return' Logs/"$n".log
done
