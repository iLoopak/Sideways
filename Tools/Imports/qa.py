"""Install five independent test harnesses into one disposable player.
Only disambiguate duplicate private fixture names and dispatch the four QA hooks.
"""
from pathlib import Path
import re, shutil
drive=Path('Assets/Drive')
imports=Path('Tools/Imports')
using=set()
body=[]
for group,source,names in [
 ('Street','Traffic/Replay',''),
 ('Race','Duel/Replay','path kb pointer controller key button qaMouse click movie racing serial tex end Check Keys Photo Movie Wait Shot Tap Click Session'),
 ('Legacy','Scene/Replay','path clock movie'),
 ('Fleet','Imports/Route','path kb pointer controller key button qaMouse click movie racing serial tex end Check Keys Photo Movie Wait Shot Tap Click Session driver'),
 ('Art','Imports/Photos','path end serial movie Shot')]:
 s=Path('Tools',source+'.txt').read_text()
 header,part=s.split('public partial class Drive',1)
 using.update(header.strip().splitlines())
 for n in names.split():
  part=re.sub(r'(?<![.\w])'+n+r'\b',group+n,part)
 part=part.replace('partial void ', 'void '+group)
 body.append('public partial class Drive'+part)
body.append("""public partial class Drive
{
    string fixture;
    partial void TestStart(){
        var folder=System.Environment.GetEnvironmentVariable("SIDEWAYS_TEST");
        if(string.IsNullOrEmpty(folder))return;
        fixture=File.ReadAllText(folder+"/fixture").Trim();
        switch(fixture){
""")
for g in ['Street','Race','Legacy','Fleet','Art']:
 body.append(f'case "{g}":{g}TestStart();break;')
body.append("""default:Application.Quit(4);break;
        }
    }
    partial void CountRestart(){
        if(fixture=="Legacy")LegacyCountRestart();
        if(fixture=="Fleet")FleetCountRestart();
    }
    partial void SampleStep(float dt,float impact){
        if(fixture=="Legacy")LegacySampleStep(dt,impact);
        if(fixture=="Fleet")FleetSampleStep(dt,impact);
    }
    partial void Replay(ref float turn,ref float gas,ref float brake,ref bool hand,ref float dt){
        switch(fixture){
""")
for g in ['Street','Race','Legacy','Fleet','Art']:
 body.append(f'case "{g}":{g}Replay(ref turn,ref gas,ref brake,ref hand,ref dt);break;')
body.append('}}}')
coach=Path('Tools/Freight/Coach.txt').read_text()
using.add('using System.Collections.Generic;')
body.append(coach[coach.index('public sealed class Coach'):])
(drive/'Replay.cs').write_text('\n'.join(sorted(using)+body))
for name,src in [('Pilot','Scene'),('RoadChecks','Traffic')]:
 shutil.copyfile(f'Tools/{src}/{name}.txt', drive/(name+'.cs'))
Path('Assets/Editor/Measure.cs').write_text((imports/'Measure.txt').read_text().replace('Builds/Imported/','Builds/ImportsQA/'))
hud=drive/'Hud.cs'
if 'if(inspecting)' not in hud.read_text():
 hud.write_text(hud.read_text().replace('        if (Event.current.type','        if(inspecting)return;\n        if (Event.current.type'))
