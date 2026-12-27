#!/bin/bash
set -eu
src=Builds/QA/$1
out=Evidence/Imports
mkdir -p "$out/Screens"
sheet(){
  local target=$1 columns=$2 width=$3
  shift 3
  for f in "$@"; do echo "file '$PWD/$src/$f.png'";done > Builds/QA/import-list.txt
  ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/import-list.txt -vf "scale=$width:-2,tile=${columns}x$(($# / columns)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$target.jpg"
}
sheet Compare 4 500 {240,nami,pico,runa,regent,dvor,RS,flint,strix,vesper}-{145,drive}
sheet Profiles 4 480 {nami,runa,flint,dvor,vesper}-{145,90,35,drive}
sheet Panels 3 510 {nami,runa,flint,dvor,vesper}-{steer,dent,repair}
for f in Lineup {nami,runa,flint,dvor,vesper}-{garage,145,35,drive};do
 ffmpeg -v error -y -i "$src/$f.png" -q:v 2 "$out/Screens/$f.jpg"
done
ffmpeg -v error -y -framerate 30 -i "$src/f%04d.jpg" -c:v libx264 -preset veryfast -b:v 6200k -pix_fmt yuv420p -movflags +faststart "$out/Panels.mp4"
ffmpeg -v error -i "$out/Panels.mp4" -f null -
