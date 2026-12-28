#!/bin/bash
set -eu
out=Evidence/Climate
sheet(){
 local name=$1 cols=$2 width=$3
 shift 3
 for f in "$@"; do echo "file '$PWD/Builds/QA/$f.png'";done > Builds/QA/climate-list.txt
 ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/climate-list.txt -vf "scale=$width:-2,tile=${cols}x$(($# / cols)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$name.jpg"
}
sheet Skies 3 510 skyView/Bay{1..6}
sheet Mill 3 510 skyView/{Mill,River}{1,2,5}
sheet Assist 2 630 skyLife/{Settings,Grid,Coach,School,Classic,Return}
sheet Brake 2 640 skyView/Brake{0,1}
sheet Clock 3 460 skyLife/Clock{0,20,40,60,80,100,120,140,160,180,200,220}
sheet Roads 2 640 climate{Day,Rain}A/Street0 climate{Day,Rain}A/Street3 climate{Day,Rain}A/Street6 climate{Day,Rain}A/Street9
sheet Guidance 2 640 {brickRuna,skyRoute}/Street3 {brickRuna,skyRoute}/Street5
sheet Bend 2 640 climate{Day,Rain}A/Street3 skyBack{Day,Rain}/Street6
sheet Finish 2 640 skyRoute/{Entry,Street8,Result} skyGhost/Ghost
ffmpeg -v error -y -framerate 30 -start_number 1 -i Builds/QA/skyFilm/v%04d.jpg -vf scale=960:600 -preset veryfast -threads 3 -b:v 3300k -maxrate 4M -bufsize 7M -movflags +faststart "$out/Living.mp4"
ffmpeg -v error -i "$out/Living.mp4" -f null -
