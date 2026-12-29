#!/bin/bash
set -eu
bash Tools/Passage/play.sh s22VerifyLegacy Legacy
bash Tools/Passage/play.sh s22VerifyStreet Street
bash Tools/Passage/play.sh s22VerifySummit Race timed
bash Tools/Passage/play.sh s22VerifyProof Proof
bash Tools/Passage/play.sh s22VerifyStock Proof resume s22VerifyProof
bash Tools/Passage/play.sh s22VerifyWorkshop Fleet tour
bash Tools/Passage/play.sh s22VerifySky Fleet climate
bash Tools/Passage/play.sh s22VerifyEstate Fleet "hill equipped"
bash Tools/Passage/play.sh s22VerifyKiln Fleet "hill ridge equipped"
bash Tools/Passage/play.sh s22VerifyRival Race "ridge timed"
bash Tools/Passage/play.sh s22VerifyFreight Fleet equipped
bash Tools/Passage/play.sh s22VerifyLoop Fleet "hill banks equipped"
bash Tools/Passage/play.sh s22VerifyReopen Fleet "hill banks resume" s22VerifyLoop
bash Tools/Passage/play.sh s22VerifyArches Fleet "hill banks outer equipped"
