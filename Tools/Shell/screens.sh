#!/bin/bash
set -eu
out=Evidence/Shell
mkdir -p "$out/Screens" "$out/Scale"
for path in Builds/QA/shellFull/*.png; do
  name=$(basename "$path" .png)
  sips -s format jpeg -s formatOptions 96 "$path" --out "$out/Screens/$name.jpg" >/dev/null
done
for tag in shellSmall shellWide; do
  for name in Title Forest Garage Results Settings; do
    sips -s format jpeg -s formatOptions 96 "Builds/QA/$tag/$name.png" --out "$out/Scale/$tag-$name.jpg" >/dev/null
  done
done
frames=()
for name in Title Forest Garage Grid Records Settings Hud Traffic Results; do
  frames+=(-i "$out/Screens/$name.jpg")
done
ffmpeg -v error -y "${frames[@]}" -filter_complex 'xstack=inputs=9:layout=0_0|1288_0|2576_0|0_808|1288_808|2576_808|0_1616|1288_1616|2576_1616:fill=0x101c23,scale=2160:-2' -frames:v 1 -q:v 2 "$out/Contact.jpg"
