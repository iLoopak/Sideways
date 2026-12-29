#!/bin/bash
set -eu
for v in baseB playB playC baseC;do
 n=dQuay$v
 bash Tools/Depth/${v%?}.sh "$n" Fleet "hill banks outer reverse timed nocapture loop equipped" "$n" 1280 800 runa 5
 grep -q '^PASS return' Logs/"$n".log
done
