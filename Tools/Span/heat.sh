#!/bin/bash
set -eu
heat(){
  local name=$1
  mkdir -p "Builds/QA/$name"
  echo "$2" > "Builds/QA/$name/threshold"
  bash Tools/Span/play.sh "$name" Chain "$3"
  if grep -Eq 'FAIL|Exception' "Logs/$name.log";then exit 1;fi
  grep -E '^TOTAL|^PASS interrupted' "Logs/$name.log"
}
case "$1" in
 pilot) heat "$2" 15 "film";;
 checks) heat spanReset 15 interrupt;;
 film) heat spanWin 15 film; heat spanIdle 15 "film idle"; heat spanLate 7 "film slow expert"; heat spanStay 15 "stay mouse"; heat spanCommit 14 expert; heat spanSelf 14 slow;;
 final) heat spanGold 15 film; heat spanHold 15 "film idle"; heat spanClose 7 "film slow expert";;
 time)
   assembly=Builds/SpanQA/Session.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll
   for source in Assets/Drive/*.cs;do
     if test "$source" -nt "$assembly";then echo "Rebuild QA before pacing ($source changed)";exit 1;fi
   done
   heat spanClock 20 "timed idle"; heat spanLoaded 20 timed; heat spanRepeat 20 timed; heat spanPlain 20 "timed idle";;
esac
