#!/bin/bash
set -eu
cp Tools/Freight/Measure.txt Assets/Editor/Measure.cs
cp Tools/Freight/"$1".txt Assets/Drive/Replay.cs
if [ "$1" = Survey ]; then
sed -i '' '/if (Event.current.type != EventType.Repaint/i\
        if(survey)return;
' Assets/Drive/Hud.cs
fi
if [ "$1" = Replay ];then sed -n "/^public sealed class Coach/,$ p" Tools/Freight/Coach.txt >> Assets/Drive/Replay.cs;fi
