#!/bin/bash
set -eu
out=Evidence/Ridge
sheet(){
 local name=$1 cols=$2 width=$3
 shift 3
 for f in "$@"; do echo "file '$PWD/Builds/QA/$f.png'";done > Builds/QA/ridge-list.txt
 ffmpeg -y -v error -f concat -safe 0 -i Builds/QA/ridge-list.txt -vf "scale=$width:-2,tile=${cols}x$(($# / cols)):padding=4:color=0x152330" -frames:v 1 -q:v 2 "$out/$name.jpg"
}
sheet Plan 2 640 ridgeAtlas/Plan{410,522,621,904}
sheet Review 2 600 {ridgeLine,quarryFinal}/View5 {ridgeLine,quarryFinal}/View12 {ridgeLine,quarryFinal}/View15 {kilnRun,quarryFinal}/View11
sheet Kiln 2 640 quarryFinal/{Routes,Entry,View9,View10,View15,View16,Result} kilnGhost/Ghost
sheet Divide 2 640 pineRun/{Routes,Entry,View4,View9,Result} pineGhost/Ghost
sheet Race 2 640 divideFinal/{Routes,Grid,Approach,Mid,Last,Finish,Result,DNF}
sheet Weather 2 615 {ridgeCircuit,ridgeStorm}/View28 {ridgeCircuit,ridgeStorm}/View38 {ridgeCircuit,ridgeStorm}/View53 {ridgeCircuit,ridgeStorm}/View62
sheet Reverse 2 615 ridgeNight/View{28,45,54,69,77} kilnLocal/Nearby
sheet Landmarks 2 640 ridgeCircuit/View{32,33,38,53,60,78}
for run in ridgeCircuit quarryFinal divideFinal; do
 rate=3200
 if test "$run" = ridgeCircuit;then rate=2350;fi
 ffmpeg -v error -y -framerate 30 -start_number 1 -i "Builds/QA/$run/v%04d.jpg" -vf scale=960:600 -preset veryfast -threads 3 -b:v "${rate}k" -maxrate 4M -bufsize 7M -movflags +faststart "$out/$run.mp4"
 ffmpeg -v error -i "$out/$run.mp4" -f null -
 ffprobe -v error -show_entries format=filename,duration,size "$out/$run.mp4"
done
