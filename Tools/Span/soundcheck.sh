#!/bin/bash
set -eu
for f in Evidence/Chain/ChainReaction.mp4 Evidence/Span/{Crossing,Hold,Late,BeforeAfter}.mp4;do
 echo "$f"
 ffprobe -v error -show_entries stream=codec_name,width,height,channels,duration,r_frame_rate -of compact "$f"
 ffmpeg -hide_banner -nostats -i "$f" -vn -af ebur128=peak=true:framelog=quiet -f null - 2>&1 |grep -E 'I:|Peak:'|tail -2
done
