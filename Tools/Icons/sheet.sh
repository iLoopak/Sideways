#!/bin/bash
set -eu
dest=$1; size=$2; shift 2
for car in 240 RS pico regent strix; do
 for folder in "$@"; do
  for angle in 145 90 35 drive garage; do
    echo "file '$PWD/Builds/QA/$folder/$car-$angle.png'"
  done
 done
done > "$PWD/Builds/QA/contact-list.txt"
ffmpeg -v error -y -f concat -safe 0 -i "$PWD/Builds/QA/contact-list.txt" -vf "scale=$size:-2,tile=5x$((5*$#)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$dest"
