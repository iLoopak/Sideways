#!/bin/bash
set -eu
out=Evidence/OpenRoads
grep -q 'PASS timed finish' Logs/openFilm.log
ffmpeg -v error -threads 2 -y -framerate 30 -start_number 1 -i Builds/QA/openFilm/v%04d.jpg -c:v libx264 -threads 2 -preset fast -crf 20 -pix_fmt yuv420p -movflags +faststart "$out/FromTheWorks.mp4"
ffprobe -v error -show_entries stream=codec_name,width,height,nb_frames,duration,r_frame_rate "$out/FromTheWorks.mp4" > "$out/Film.txt"
test "$(find Builds/QA/openFilm -name 'v*.jpg'|wc -l)" -eq "$(sed -n 's/^nb_frames=//p' "$out/Film.txt")"
