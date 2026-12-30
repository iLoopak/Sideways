from pathlib import Path
lines=[]
for suffix in ['A1','A2','A3','A4','A5','B0','B1','B3','B4','B5']:
    label='s22bStory'+suffix
    log=Path('Logs',label+'.log').read_text()
    assert 'FAIL' not in log and 'Exception' not in log
    lines.append('--- '+label)
    lines.extend(l.rstrip() for l in log.splitlines() if l.startswith(('PASS ','FIELD ','SAVE ','LINE ')))
prior=Path('Evidence/Shift/Chapter.txt').read_text().split('--- s21film')[0].splitlines()
def values(rows):return [l for l in rows if l.startswith(('LINE ','FIELD '))]
assert values(prior)==values(lines) and len(values(lines))>15
print(*lines,sep='\n')
print('PASS all line scores, gate counts, classifications and finish ticks match Wave 21 across both profiles')
