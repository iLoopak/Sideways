#!/bin/bash
set -eu
ffmpeg -v error -y -framerate 30 -start_number 1 -i "$1/v%04d.jpg" -c:v libx264 -preset veryfast -b:v 6500k -pix_fmt yuv420p -movflags +faststart Evidence/Freight/Loop.mp4
ffprobe -v error -show_entries stream=codec_name,width,height,duration,nb_frames -of csv Evidence/Freight/Loop.mp4
ffmpeg -v error -i Evidence/Freight/Loop.mp4 -f null -
