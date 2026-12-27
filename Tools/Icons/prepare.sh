#!/bin/bash
set -eu
cp Tools/Icons/Replay.txt Assets/Drive/Replay.cs
cp Tools/Icons/Measure.txt Assets/Editor/Measure.cs
if ! grep -q 'if(inspecting)' Assets/Drive/Hud.cs; then
  sed -i '' '/if (Event.current.type != EventType.Repaint/i\
        if(inspecting)return;
' Assets/Drive/Hud.cs
fi
