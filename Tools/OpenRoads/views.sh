#!/bin/bash
set -eu
bash Tools/OpenRoads/play.sh mapSmall Fleet 'atlas night' mapSmall 960 600
bash Tools/OpenRoads/play.sh mapWide Fleet 'atlas night' mapWide 1920 1080
bash Tools/OpenRoads/play.sh mapHub Fleet 'atlas' mapHub 1280 800
bash Tools/OpenRoads/play.sh mapReturn Fleet 'atlas relaunch' mapHub
