#!/bin/bash
set -eu
bash Tools/Depth/probe.sh Hill cold warm
bash Tools/Depth/probe.sh Ridge warm
bash Tools/Depth/quick.sh
bash Tools/Depth/motion.sh d20
bash Tools/Depth/capture.sh d20
