#!/bin/bash
# Run only after both clean Ship targets have finished.
set -eu
out=Evidence/Span/Release.txt
archive=Builds/QA/SpanArchive
stage=$(mktemp -d Builds/QA/checkSpan.XXXXXX)
mkdir -p "$archive"
for f in Assets/Drive/{Replay,RoadChecks,Pilot}.cs Assets/Editor/Measure.cs;do test ! -f "$f";done
grep 'Build Finished, Result: Success' span{Win,Mac}.log > "$out"
test "$(wc -l < "$out")" -eq 2
file Builds/Windows/Sideways.exe Builds/Mac/Sideways.app/Contents/MacOS/Sideways >> "$out"
codesign --verify --deep --strict --verbose Builds/Mac/Sideways.app 2>> "$out"
codesign -dv Builds/Mac/Sideways.app 2>&1|grep -E 'Identifier|Format|Signature' >> "$out"
(cd Builds/Windows && zip -rq "../../$stage/Sideways-Windows-x64.zip" . -x '*DoNotShip*' '*.DS_Store*' '*BackUpThisFolder*')
ditto -c -k --keepParent Builds/Mac/Sideways.app "$stage/Sideways-macOS.zip"
ditto -x -k "$stage/Sideways-macOS.zip" "$stage"
codesign --verify --deep --strict --verbose "$stage/Sideways.app" 2>> "$out"
python3 - "$stage" <<'PY' >> "$out"
import sys,zipfile
for os in ('Windows-x64','macOS'):
 p='Sideways-'+os+'.zip'
 z=zipfile.ZipFile(sys.argv[1]+'/'+p)
 assert not z.testzip()
 assert not any('DoNotShip' in s or 'Sideways QA' in s for s in z.namelist())
 a,=[s for s in z.namelist() if s.endswith('/Managed/Assembly-CSharp.dll') and '__MACOSX' not in s]
 b=z.read(a)
 for k in ('Chain Reaction','BRIDGE DOWN','Upstream leaf','Downstream leaf','Bell Bend • limestone shelves','Stonecut link • grouted shoulders','Svit road survey','svit.openroads.keys.1','svit.openroads.pad.1','Set waypoint','World map','Quick play','Changing ends','Carmine • rail motor','Propeller wash','Ember • harbour tug','Teal • launch','svit.afterhours.first.1','private-grid.01','first-shift.01','AFTER HOURS','CHOOSE A CONTACT','Tyre strips','Rail embankment','Verge distances','_RoadMargin','Orchard halt','Stone wall below kilns','Lockside steps','Two Banks','Freight Arches','Kiln Road','Pine Divide','Ridge Duel','Living valley','Night rain','Brick Terrace','RELAY 240','svit.work.1.','Freight Loop','Nami S','Runa 16','Flint 8','Dvor 32','Vesper R'):assert k.encode('utf-16le') in b,k
 for k in ('InterruptSpan','StageAudio','StagePilot','StageTour','stage.csv','AtlasTour','AtlasSurvey','TourStop','AtlasMeter','WaterWatch','passageFilm','swept hull','moving.csv','AccessCheck','RunaCheck','ChapterTest','ShiftControls','MillPilot','SurveyShift','RaceSession','FlagShift','DepthTour','hideRubber','ShiftTour','FleetReplay','_FinishAudit','noPhoto','SIDEWAYS_TEST','SeedWorkshop','RoadChecks','FleetSession','ProofSession','ArtReplay','SurveySite','QuayCoach','RidgeCoach','trace.csv','EstateCoach','ClimateTour','Observatory','RESULT north=','stageTimer','FleetTestStart','BeginView'):assert k.encode() not in b and k.encode('utf-16le') not in b,k
 print(p,'verified ZIP, Chain Reaction, map, controls, waypoint, Quick play, ambient services, career, workshop and route strings present. QA hook scan clean.')
PY
for n in Windows-x64 macOS;do
 target=Builds/Sideways-$n.zip
 if test -f "$target";then cp -n "$target" "$archive/previous-$n.zip";fi
 mv "$stage/Sideways-$n.zip" "$target"
done
shasum -a 256 Builds/Sideways-*.zip >> "$out"
tail -4 "$out"
