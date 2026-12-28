#!/bin/bash
set -eu
out=Evidence/Workshop
sheet(){
  local target=$1 columns=$2 width=$3
  shift 3
  for f in "$@"; do echo "file '$PWD/Builds/QA/$f.png'";done > Builds/QA/work-list.txt
  ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/work-list.txt -vf "scale=$width:-2,tile=${columns}x$(($# / columns)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$target.jpg"
}
pairs=()
for id in 240 RS pico regent strix nami runa flint dvor vesper; do
 pairs+=( {fleetPhotos,workArt}/$id-145 workArt/$id-{90,35,drive} )
done
sheet Compare 5 430 "${pairs[@]}"
sheet Panels 3 400 workArt/{240,RS,pico,regent,strix,nami,runa,flint,dvor,vesper}-{steer,dent,repair}
sheet Unlock 2 720 workProof/{Locked,Earned,Owned,Fitted,Drive,Dent,Repair} workSaved/Stock
sheet Starter 2 640 workTour/{Paint,Vinyl}
ffmpeg -v error -y -i Builds/QA/workArt/Lineup.png -q:v 2 "$out/Lineup.jpg"
