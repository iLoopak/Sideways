#!/bin/bash
set -eu
bash Tools/Finish/play.sh finishLegacy Legacy
bash Tools/Finish/play.sh finishStreet Street
bash Tools/Finish/play.sh finishSummit Race timed
bash Tools/Finish/play.sh finishProof Proof
bash Tools/Finish/play.sh finishStock Proof resume finishProof
bash Tools/Finish/play.sh finishWorkshop Fleet tour
bash Tools/Finish/play.sh finishSky Fleet climate
bash Tools/Finish/play.sh finishEstate Fleet "hill equipped"
bash Tools/Finish/play.sh finishKiln Fleet "hill ridge equipped"
bash Tools/Finish/play.sh finishRival Race "ridge timed"
bash Tools/Finish/play.sh finishFreight Fleet equipped
bash Tools/Finish/play.sh finishLoop Fleet "hill banks equipped"
bash Tools/Finish/play.sh finishReopen Fleet "hill banks resume" finishLoop
bash Tools/Finish/play.sh finishArches Fleet "hill banks outer equipped"
