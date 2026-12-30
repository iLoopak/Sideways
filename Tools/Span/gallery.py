"""Publish real frames from the saved native runs. No synthetic geometry or overlays."""
from pathlib import Path
src=Path('Tools/Chain/gallery.py').read_text().split("old=poses")[0]
exec(src.replace('Evidence/Chain','Evidence/Span'))
sheet('Compare','stageGold/View642','spanGold/View642','stageGold/Break','spanGold/Break',
      'stageGold/View619','spanGold/View619')
sheet('Decision','spanHold/Ready629','spanGold/Ready629','spanHold/View632','spanGold/View632',
      'spanHold/View602','spanGold/View602','spanHold/View584','spanGold/View584')
sheet('Motion','spanGold/Fold24','spanGold/Fold56','spanGold/Fold80','spanGold/Fold128')
sheet('Reset','spanReset/Held','spanReset/Latched','spanReset/Retry','spanReset/Back')
sheet('Revision','spanFirst/Ready629','spanGold/Ready629','spanFirst/Fold56','spanGold/Fold56')
for frame in ['Map','Grid','Ready629','Fold56','Break','View619','View602','View584','Live483','Result']:
    save('spanGold/'+frame,frame)
for a,b in [('spanClose/Result','Loss'),('spanStay/View602','Stay'),('spanClose/Impact7078','Hit'),('spanSelf/Impact7054','Self')]:
    save(a,b)
