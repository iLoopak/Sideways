#!/bin/bash
set -eu
out=Evidence/Depth
python3 Tools/Scene/compare.py Builds/QA/{finishLegacy,dCheckLegacy} > "$out/Matched.txt"
python3 Tools/Traffic/check.py Builds/QA/{finishStreet,dCheckStreet} > "$out/Traffic.txt"
test "$(grep -c ^PASS Logs/dCheckStreet.log)" = 80
for part in Summit Rival;do
 diff <(grep ^RACER "Logs/finish$part.log") <(grep ^RACER "Logs/dCheck$part.log")
done
files=(Logs/dCheck{Summit,Proof,Stock,Workshop,Sky,Estate,Kiln,Rival,Freight,Loop,Reopen,Arches}.log)
grep -E '^(PASS|RACER|RUN|FAIL)' "${files[@]}" > "$out/Legacy.txt"
if grep -E 'FAIL|Exception' "${files[@]}" Logs/dCheck{Legacy,Street}.log;then exit 1;fi
python3 - <<'PY' >> "$out/Legacy.txt"
import csv
from pathlib import Path
for part in ['Estate','Kiln','Rival','Freight','Loop','Arches']:
 def read(n):
  with Path('Builds/QA',n+part,'frames.csv').open() as src:
   return [[v for k,v in row.items() if k!='ms'] for row in csv.DictReader(src)]
 rows=read('finish')
 current=read('dCheck')
 offset=len(current)-len(rows)
 assert rows and offset>=0 and rows==current[offset:],part
 print("PASS",part,len(rows),"prior samples match including all previous ticks, extra pre-film samples",offset)
print("PASS 80 native traffic checks and identical Summit and Ridge Duel racer results")
PY
