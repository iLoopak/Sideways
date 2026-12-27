#!/bin/bash
set -eu
cp Tools/Imports/Route.txt Assets/Drive/Replay.cs
sed -n '/^public sealed class Coach/,$p' Tools/Freight/Coach.txt >> Assets/Drive/Replay.cs
sed 's@Builds/Imported/@Builds/ImportDrive/@' Tools/Imports/Measure.txt > Assets/Editor/Measure.cs
