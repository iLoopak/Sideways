#!/bin/bash
set -eu
bash Tools/Shift/play.sh shiftPostLoop Fleet "hill banks equipped timed nocapture"
bash Tools/Shift/play.sh shiftPostSummit Race timed
python3 Tools/Shift/pacing.py > Evidence/Shift/Pacing.txt
