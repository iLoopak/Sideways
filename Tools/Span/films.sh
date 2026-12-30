#!/bin/bash
set -eu
out=Evidence/Span
movie(){
  local src=Builds/QA/$1 name=$2 start=$3 duration=$4
  ffmpeg -y -v error -framerate 30 -start_number 1 -ss "$start" -i "$src/v%04d.jpg" \
    -f f32le -ar 48000 -ac 2 -ss "$start" -i "$src/sound.f32" -t "$duration" \
    -c:v libx264 -threads 3 -crf 21 -preset fast -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart -shortest "$out/$name.mp4"
  test "$(stat -f %z "$out/$name.mp4")" -lt 50000000
}
case "$1" in
 full) movie spanGold Crossing 0 70 ;;
 idle) movie spanHold Hold 24 15 ;;
 late) movie spanClose Late 28 13 ;;
 compare)
  ffmpeg -y -v error -ss 25 -i Evidence/Chain/ChainReaction.mp4 -ss 25 -i "$out/Crossing.mp4" -t 13 \
   -filter_complex "[0:v]scale=960:600[a];[1:v]scale=960:600[b];[a][b]hstack=inputs=2[v]" -map '[v]' -map 1:a \
   -c:v libx264 -threads 3 -preset fast -crf 20 -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart "$out/BeforeAfter.mp4" ;;
esac
