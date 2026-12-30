#!/bin/bash
set -eu
out=Evidence/Chain
film(){
 local src=Builds/QA/$1 label=$2 start=$3 duration=$4
 ffmpeg -y -v error -framerate 30 -start_number 1 -ss "$start" -i "$src/v%04d.jpg" \
   -f f32le -ar 48000 -ac 2 -ss "$start" -i "$src/sound.f32" -t "$duration" \
   -c:v libx264 -threads 3 -crf 21 -preset fast -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart -shortest "$out/$label.mp4"
 test "$(stat -f %z "$out/$label.mp4")" -lt 50000000
 ffprobe -v error -show_entries stream=codec_name,width,height,channels,duration,r_frame_rate "$out/$label.mp4"
}
case "$1" in
 full) film stageGold ChainReaction 0 70 ;;
 hit) film stageDrop BellBend 43 11.5 ;;
 main) film stageMain MainRoad 25 12 ;;
 fork) film stageFinal Split 26 12 ;;
esac
