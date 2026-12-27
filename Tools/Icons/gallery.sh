#!/bin/bash
set -eu
src=Builds/QA/$1
out=Evidence/Icons
mkdir -p "$out/Screens"
bash Tools/Icons/sheet.sh "$out/Comparison.jpg" 640 carReference "$1"
bash Tools/Icons/sheet.sh "$out/Contact.jpg" 328 "$1"
for pose in steer dent repair; do
  for car in 240 RS pico regent strix; do
    echo "file '$PWD/$src/$car-$pose.png'"
  done
done > Builds/QA/details-list.txt
ffmpeg -v error -y -f concat -safe 0 -i Builds/QA/details-list.txt -vf 'scale=510:-2,tile=5x3:padding=4:color=0x152330' -frames:v 1 -q:v 2 "$out/Panels.jpg"
for file in "$src"/*.png; do
  ffmpeg -y -v error -i "$file" -q:v 2 "$out/Screens/$(basename "$file" .png).jpg"
done
ffmpeg -v error -y -framerate 30 -i "$src/f%04d.jpg" -c:v libx264 -preset veryfast -b:v 7100k -pix_fmt yuv420p -movflags +faststart "$out/Drive.mp4"
