#!/bin/bash
set -eu
bash Tools/Shift/play.sh s21VerifyLegacy Legacy
bash Tools/Shift/play.sh s21VerifyStreet Street
bash Tools/Shift/play.sh s21VerifySummit Race timed
bash Tools/Shift/play.sh s21VerifyProof Proof
bash Tools/Shift/play.sh s21VerifyStock Proof resume s21VerifyProof
bash Tools/Shift/play.sh s21VerifyWorkshop Fleet tour
bash Tools/Shift/play.sh s21VerifySky Fleet climate
bash Tools/Shift/play.sh s21VerifyEstate Fleet "hill equipped"
bash Tools/Shift/play.sh s21VerifyKiln Fleet "hill ridge equipped"
bash Tools/Shift/play.sh s21VerifyRival Race "ridge timed"
bash Tools/Shift/play.sh s21VerifyFreight Fleet equipped
bash Tools/Shift/play.sh s21VerifyLoop Fleet "hill banks equipped"
bash Tools/Shift/play.sh s21VerifyReopen Fleet "hill banks resume" s21VerifyLoop
bash Tools/Shift/play.sh s21VerifyArches Fleet "hill banks outer equipped"
