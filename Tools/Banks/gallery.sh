#!/bin/bash
set -eu
out=Evidence/Banks
sheet(){
 local name=$1 cols=$2 width=$3
 shift 3
 for f in "$@"; do echo "file '$PWD/Builds/QA/$f.png'";done > Builds/QA/quay-list.txt
 ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/quay-list.txt -vf "scale=$width:-2,tile=${cols}x$(($# / cols)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$name.jpg"
}
sheet Plan 2 640 quayAtlas/Plan{102,214,287,364,420,540}
sheet Review 2 592 {bankEarly,quayLocal}/Quay10 {bankDraft,quayLoop}/Quay4 {bankDraft,quayLoop}/Quay13 {quayPlan,quayAtlas}/Plan540
sheet TwoBanks 2 640 quayLoop/{Routes,Entry,Quay4,Quay19,Quay31,Quay39,Result} quayBest/Ghost
sheet Arches 2 640 quayArches/{Routes,Entry,Quay5,Quay15,Quay16,Quay30,Result} quayReopen/Ghost
sheet Conditions 2 628 quaySun/Quay64 quayNight/Quay19 quaySun/Quay52 quayNight/Quay30 quaySun/Quay38 quayNight/Quay45 quaySun/Quay22 quayNight/Quay61
sheet Fleet 2 608 quayCompact/Quay{19,41} quayLong/{Quay15,Result} quayLocal/Nearby quayNight/Quay31
for run in quayNight quayLoop quayArches; do
 rate=2850
 if test "$run" = quayNight;then rate=2150;fi
 ffmpeg -v error -y -framerate 30 -start_number 1 -i "Builds/QA/$run/v%04d.jpg" -vf scale=960:600 -preset veryfast -threads 3 -b:v "${rate}k" -maxrate 4M -bufsize 7M -movflags +faststart "$out/$run.mp4"
 ffmpeg -v error -i "$out/$run.mp4" -f null -
 ffprobe -v error -show_entries format=filename,duration,size "$out/$run.mp4"
done
