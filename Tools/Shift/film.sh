#!/bin/bash
set -eu
prefix=$1
bash Tools/Shift/play.sh "${prefix}1" Shift film "$prefix"
bash Tools/Shift/play.sh "${prefix}2" Shift "visit pad" "$prefix" 1280 720
