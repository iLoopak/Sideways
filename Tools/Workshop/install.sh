set -eu
cp Tools/Workshop/Measure.txt Assets/Editor/Measure.cs
cp Tools/Workshop/"$1".txt Assets/Drive/Replay.cs
sed -n '/^public sealed class Coach/,$p' Tools/Freight/Coach.txt >> Assets/Drive/Replay.cs
