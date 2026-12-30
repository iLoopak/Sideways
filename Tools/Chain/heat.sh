#!/bin/bash
set -eu
# Isolated test preferences, one windowed player per process.
heat() {
 local name=$1
 mkdir -p "Builds/QA/$name"
 echo "$2" > "Builds/QA/$name/threshold"
 bash Tools/Chain/play.sh "$name" Chain "$3" "$name" "${4:-1280}" "${5:-800}"
 grep '^TOTAL' "Logs/$name.log"
 if grep -Eq 'FAIL|Exception' "Logs/$name.log";then exit 1;fi
}
case "$1" in
 screens)
  heat stageIdle 20 idle
  heat stageLoss 14 'expert late'
  heat stageContact 7 'slow expert'
  heat stageStay 20 'stay mouse'
  heat stageSmall 12 'expert' 960 600
  heat stageWide 26 'late' 1920 1080
 ;;
 film)
  heat stageFinal 14 'film expert'
  heat stageVictory 15 'film'
  heat stageStrike 7 'film slow expert'
 ;;
 final)
  heat stageHero 15 'film'
  heat stageSelf 14 'slow'
 ;;
 release)
  heat stageGold 15 'film'
  heat stageDrop 7 'film slow expert'
  heat stageMain 20 'film stay mouse'
 ;;
 time)
  assembly=Builds/ChainQA/Session.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll
  for source in Assets/Drive/*.cs;do
   if test "$source" -nt "$assembly";then echo "Rebuild QA before pacing ($source changed)";exit 1;fi
  done
  heat stageClock 20 'timed idle'
  heat stageLoaded 20 'timed'
  heat stageRepeat 20 'timed'
  heat stagePlain 20 'timed idle'
  bash Tools/Chain/play.sh s23Map Fleet 'atlas timings nocapture'
  bash Tools/Chain/play.sh s23Pin Fleet 'hill banks loop timed nocapture equipped guided' s23Pin 1280 800 runa 5
 ;;
esac
