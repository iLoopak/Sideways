#!/bin/bash
set -eu
# Same injected fixtures, separate bundles and logs from the previous release.
sed -e 's@Tools/Chain/play@Tools/Span/play@g' -e 's/s23Verify/spanVerify/g' Tools/Chain/regress.sh | bash
sed -e 's@s23Verify@spanVerify@g' -e 's@s22Verify@s23Verify@g' -e 's@Evidence/Chain@Evidence/Span@g' Tools/Chain/check.sh | bash
sed 's@Tools/Chain/play@Tools/Span/play@g' Tools/Chain/chapter.sh | bash -s spanStory
sed 's/s23Story/spanStory/g' Tools/Chain/chapter.py | python3 > Evidence/Span/Chapter.txt
