#!/bin/bash
set -eu
src=$1
out=Evidence/Duel
mkdir -p "$out/Screens"
for pose in Title Routes Entry Grid Slide Mid Last Finish Result DNF; do
  cp "$src/$pose.png" "$out/Screens/$pose.png"
  echo "file '$PWD/$src/$pose.png'"
done > Builds/QA/duel-frames.txt
ffmpeg -v error -y -f concat -safe 0 -i Builds/QA/duel-frames.txt -vf 'scale=640:-2,tile=2x5:padding=4:color=0x152330' -frames:v 1 -q:v 2 "$out/Contact.jpg"
bash Tools/Duel/encode.sh "$src"
