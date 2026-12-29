#!/bin/bash
set -eu
bash Tools/Passage/time.sh PostA PreB PostB PreC PostC
python3 Tools/Passage/time.py > Evidence/Passage/Pacing.txt
bash Tools/Passage/regress.sh
bash Tools/Passage/check.sh
bash Tools/Passage/chapter.sh s22Story
python3 Tools/Passage/chapter.py > Evidence/Passage/Chapter.txt
