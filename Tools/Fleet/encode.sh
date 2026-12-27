#!/bin/bash
set -eu
folder=$1
dotnet build Tools/Fleet/Mix -p:NuGetAudit=false --disable-build-servers -v:q
for body in Pico Regent Strix; do
    id=$(echo "$body"|tr '[:upper:]' '[:lower:]')
    dotnet Tools/Fleet/Mix/bin/Debug/net8.0/Mix.dll "$folder/drive.csv" "$folder/$body.raw" "$id"
    ffmpeg -y -v error -framerate 30 -start_number 0 -i "$folder/$body-%04d.jpg" -f f32le -ar 48000 -ac 1 -i "$folder/$body.raw" -c:v libx264 -preset veryfast -b:v 6800k -pix_fmt yuv420p -c:a aac -b:a 160k -af 'afade=t=in:d=0.1,afade=t=out:st=13.8:d=0.2' -movflags +faststart "Evidence/Fleet/$body.mp4"
done
