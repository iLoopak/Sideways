#!/bin/bash
set -eu
prefix=$1
for family in A B; do
 id=$prefix$family
 run() {
   bash Tools/OpenRoads/play.sh "$id$1" Shift "$flags $2" "$id" "${3:-1280}" "${4:-800}"
 }
 flags=""
 if [[ $family == B ]];then flags="old pad";run 0 seed;fi
 run 1 factory
 if [[ $family == A ]];then run 2 abort;fi
 run 3 branch
 run 4 duel
 run 5 replay 960 600
done
