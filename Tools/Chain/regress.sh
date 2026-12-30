#!/bin/bash
set -eu
bash Tools/Chain/play.sh s23VerifyLegacy Legacy
bash Tools/Chain/play.sh s23VerifyStreet Street
bash Tools/Chain/play.sh s23VerifySummit Race timed
bash Tools/Chain/play.sh s23VerifyProof Proof
bash Tools/Chain/play.sh s23VerifyStock Proof resume s23VerifyProof
bash Tools/Chain/play.sh s23VerifyWorkshop Fleet tour
bash Tools/Chain/play.sh s23VerifySky Fleet climate
bash Tools/Chain/play.sh s23VerifyEstate Fleet "hill equipped"
bash Tools/Chain/play.sh s23VerifyKiln Fleet "hill ridge equipped"
bash Tools/Chain/play.sh s23VerifyRival Race "ridge timed"
bash Tools/Chain/play.sh s23VerifyFreight Fleet equipped
bash Tools/Chain/play.sh s23VerifyLoop Fleet "hill banks equipped"
bash Tools/Chain/play.sh s23VerifyReopen Fleet "hill banks resume" s23VerifyLoop
bash Tools/Chain/play.sh s23VerifyArches Fleet "hill banks outer equipped"
