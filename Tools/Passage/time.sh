#!/bin/bash
set -eu
for label in "${@:-PreA}"; do
  player=Passage
  case "$label" in Pre*) player=Shift;; esac
  name=passage$label
  bash Tools/"$player"/play.sh "$name" Fleet "hill banks loop timed nocapture equipped" "$name" 1280 800 runa 5
  grep -q '^PASS return' Logs/"$name".log
done
