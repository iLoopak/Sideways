#!/bin/bash
set -eu
folder=$1
dotnet build Tools/Traffic/Mix --disable-build-servers -p:NuGetAudit=false -v:q
dotnet Tools/Traffic/Mix/bin/Debug/net8.0/Mix.dll "$folder/drive.csv" "$folder/mix.raw"
ffmpeg -v error -y -framerate 30 -start_number 1 -i "$folder/v%04d.jpg" -f f32le -ar 48000 -ac 1 -i "$folder/mix.raw" -c:v libx264 -preset veryfast -b:v 6900k -pix_fmt yuv420p -c:a aac -b:a 160k -af 'afade=t=in:d=0.1,apad' -shortest -movflags +faststart Evidence/Traffic/Traffic.mp4
