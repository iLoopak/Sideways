#!/bin/bash
set -eu
out=Evidence/Estate
sheet(){
 local name=$1 cols=$2 width=$3
 shift 3
 for f in "$@"; do echo "file '$PWD/Builds/QA/$f.png'";done > Builds/QA/estate-list.txt
 ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/estate-list.txt -vf "scale=$width:-2,tile=${cols}x$(($# / cols)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$name.jpg"
}
sheet Context 2 720 {estateBefore,brickPlan}/Plan225 brickPlan/{Plan310,Plan390}
sheet Review 2 610 {estateDraft,brickRuna}/Street5 {estateDraft,brickRuna}/Street6
sheet Street 2 680 brickOut/{Approach,Street1,Street2,Street3,Street5,Street6,Street8,Street9}
sheet Board 2 720 brickRuna/{Routes,Entry,Choice,Result} brickResume/Ghost brickRegent/Result
for i in Street5 Street3 Routes Result;do
 ffmpeg -v error -y -i Builds/QA/brickRuna/$i.png -q:v 2 "$out/$i.jpg"
done
for run in brickOut brickFilm;do
 ffmpeg -v error -y -framerate 30 -start_number 1 -i "Builds/QA/$run/v%04d.jpg" -vf scale=960:600 -preset veryfast -threads 3 -b:v 3300k -maxrate 4M -bufsize 7M -movflags +faststart "$out/$run.mp4"
 ffmpeg -v error -i "$out/$run.mp4" -f null -
done
