#!/bin/bash
set -eu
prefix=$1
run(){
  name=$prefix$1
  bash Tools/Passage/play.sh "$name" Fleet "hill banks loop timed equipped watch $2" "$name" 1280 800 runa "$3"
}
run Rail "long roll" 2
run Bow "bow roll" 1
run Port "bow lock roll" 5
run Side "roll inspection" 1
run Rain "budget" 5
name=$prefix"Drive"
bash Tools/Passage/play.sh "$name" Fleet "hill banks loop timed equipped crossing fast" "$name" 1280 800 runa 1
