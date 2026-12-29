from pathlib import Path
import csv,gzip
out=Path('Evidence/Passage')
for shot in ['Rail','Bow','Port','Side','Rain','Drive']:
    name='s22'+shot
    folder=Path('Builds/QA',name)
    log=Path('Logs',name+'.log').read_text()
    assert 'FAIL' not in log and 'Exception' not in log
    print(name)
    for line in log.splitlines():
        if line.startswith(('WATCH ','MIX ','PASS ','BUDGET ','STOCK ','RUN ')):print(line.rstrip())
    if shot=='Drive':
        assert 'PASS return' in log
        break
    src=folder/'moving.csv'
    with gzip.GzipFile(out/(shot+'.csv.gz'),'wb',mtime=0) as g:g.write(src.read_bytes())
    rows=list(csv.DictReader(src.open()))
    if shot!='Rain':
        samples=(folder/'mix.pcm').stat().st_size//8
        print(samples,'stereo sample frames')
        assert abs(samples-int(rows[-1]['frame'])*800)<=1024
    if shot=='Rail':
        assert len(rows)==1900
        for key,plane,step in [('coachZ',-23.16,.941),('tugX',364,.403),('launchX',364,.403)]:
            previous=float(rows[0][key])
            times=[]
            for row in rows[1:]:
                v=float(row[key])
                assert abs(v-previous)<step+.001,(row,v,previous)
                if (previous>plane)!=(v>plane):times.append((int(row['frame'])/60,'+' if v>previous else '-'))
                previous=v
            print('PASS continuous 190 s at 10 Hz',key,plane,times)
            assert len(times)>=2 and times[0][1]!=times[1][1]
    print()
