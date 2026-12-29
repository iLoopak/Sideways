#!/bin/bash
set -eu
out=Evidence/Shift
python3 Tools/Scene/compare.py Builds/QA/{finishLegacy,dCheckLegacy,s21VerifyLegacy} > "$out/Matched.txt"
python3 Tools/Traffic/check.py Builds/QA/{finishStreet,dCheckStreet,s21VerifyStreet} > "$out/Traffic.txt"
test "$(grep -c ^PASS Logs/s21VerifyStreet.log)" = 80
for part in Summit Rival;do
 diff <(grep ^RACER "Logs/dCheck$part.log") <(grep ^RACER "Logs/s21Verify$part.log")
done
files=(Logs/s21Verify{Summit,Proof,Stock,Workshop,Sky,Estate,Kiln,Rival,Freight,Loop,Reopen,Arches}.log)
grep -E '^(PASS|RACER|RUN|FAIL)' "${files[@]}" > "$out/Legacy.txt"
if grep -E 'FAIL|Exception' "${files[@]}" Logs/s21Verify{Legacy,Street}.log;then exit 1;fi
python3 - <<'PY' >> "$out/Legacy.txt"
import csv
from pathlib import Path
for part in ['Estate','Kiln','Rival','Freight','Loop','Arches']:
 def read(n):
  with Path('Builds/QA',n+part,'frames.csv').open() as src:
   return [[v for k,v in row.items() if k!='ms'] for row in csv.DictReader(src)]
 rows=read('dCheck')
 current=read('s21Verify')
 offset=len(current)-len(rows)
 assert rows and offset>=0 and rows==current[offset:],part
 print("PASS",part,len(rows),"prior samples match including all previous ticks, extra pre-film samples",offset)
print("PASS 80 native traffic checks and identical Summit and Ridge Duel racer results")
PY
