#!/bin/bash
set -eu
for i in A B C;do
 n=$1Probe$i
 bash Tools/Finish/play.sh "$n" Fleet "hill ridge loop timed equipped nocapture" "$n" 1280 800 runa 1
 grep -q '^PASS return' "Logs/$n.log"
done
