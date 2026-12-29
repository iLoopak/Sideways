"""Inject in a clean disposable tree only."""
from pathlib import Path
assert not Path("Assets/Drive/Replay.cs").exists()
exec(Path("Tools/Finish/qa.py").read_text().replace(",'FinishQA'",",'DepthQA'"))
p=Path("Assets/Drive/Replay.cs")
s=p.read_text().replace('    bool noPhoto,study;', '''    bool noPhoto,study,powerslide,soilRun;
    int photoStep;
''').replace('        if(steps==0)lastProbe=car.pos;', '''        if(steps==0)lastProbe=car.pos;
        if(powerslide){
            int f=steps/3;
            turn=soilRun?0:f<84?0:f<138?.95f:f<185?-.52f:f<241?.59f:-.58f;
            gas=f<249?1:0;hand=!soilRun&&f>=100&&f<123;brake=f>260?1:0;return;
        }''').replace('        Fleetracing=true;\n        yield return FleetTap(Key.None,B.South);','''        powerslide=File.Exists(Fleetpath+"/burn");
        soilRun=File.Exists(Fleetpath+"/soil");
        Fleetracing=true;
        yield return FleetTap(Key.None,B.South);''').replace('        if(File.Exists(Fleetpath+"/low")){','''        if(File.Exists(Fleetpath+"/panorama")){yield return DepthTour();yield break;}
        if(powerslide){
            car.Reset(soilRun?new V(Valley.Road(146)+6.3f,0,146):new V(-26,0,0),soilRun?16:90);
            snap=true;steps=0;distance=0;ClearContacts();
        }
        if(File.Exists(Fleetpath+"/low")){''')
s=s.replace('        long sum=0,peakDraw=0,peakMem=0;', '''        bool Flag(string flag)=>File.Exists(Fleetpath+"/"+flag);
        bool test=Flag("probe"),blank=Flag("blank"),dark=Flag("noshadow"),still=Flag("novfx"),ui=Flag("nohud");
        bool offset=Flag("offset"), uncapped=Flag("fast"), countScene=Flag("surveycost");
        if(uncapped){QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;}
        int last=powerslide?330:test?(high?7900:640):16000;
        var scene= countScene ? FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None):null;
        var verts=countScene?new int[scene.Length]:null;
        var flags=countScene?new bool[scene.Length]:null;
        var labels=countScene?new string[scene.Length]:null;
        if(countScene)for(int j=0;j<scene.Length;j++){
            var model=scene[j].GetComponent<MeshFilter>();
            if(model&&model.sharedMesh)verts[j]=model.sharedMesh.vertexCount;
            labels[j]=scene[j].name;
        }
        var changes=new List<(int,int,bool)>(4096);
        var metrics=new (float,int,int,int,int,int,int,long)[16001];
        var triangles=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
        long sum=0,peakDraw=0,peakMem=0;''').replace('n++<16000','n++<last').replace('                if(study&&','''                if(test&&n==(high?7360:160)){
                    if(blank)cam.cullingMask=0;
                    if(dark)RenderSettings.sun.shadows=LightShadows.None;
                    if(still)mist.GetComponent<ParticleSystemRenderer>().enabled=false;
                    if(ui)inspecting=true;
                }
                if(offset && n==(high?7360:160))cam.transform.rotation=Quaternion.Euler(53,0,0);
                int seen=0,total=0;
                if(countScene)for(int j=0;j<scene.Length;j++){
                    bool active=scene[j]&&scene[j].isVisible;
                    if(active!=flags[j]){changes.Add((n,j,active));flags[j]=active;}
                    if(active){seen++;total+=verts[j];}
                }
                metrics[n]=(car.slip,mist.particleCount,cursor,count,gear,seen,total,triangles.LastValue);
                if(powerslide&&!noPhoto&&n%3==0)FleetPhoto($"motion{n/3:D3}",true);
                if(study&&''').replace('        draws.Dispose();\n        Fleetracing=false;', '''        draws.Dispose();triangles.Dispose();
        using(var rec=new StreamWriter(Fleetpath+"/cost.csv")){
            rec.WriteLine("frame,slip,live,cursor,marks,gear,seen,vertices,triangles");
            for(int j=1;j<=n&&stamp[j]>0;j++){
                var (sl,live,cur,ct,g,num,vtx,tris)=metrics[j];
                rec.WriteLine($"{j},{sl:F5},{live},{cur},{ct},{g},{num},{vtx},{tris}");
            }
        }
        if(countScene)using(var rec=new StreamWriter(Fleetpath+"/visibility.csv")){
            foreach(var (f,j,on) in changes)rec.WriteLine($"{f},{j},{on},{labels[j]},{verts[j]}");
        }
        if(test||powerslide){Debug.Log($"SAMPLE {n-1} {hit} {dirt} {distance}");Application.Quit();yield break;}
        Fleetracing=false;''')
s+=Path("Tools/Depth/tour.cs.txt").read_text()
assert 'triangles.Dispose' in s and 'powerslide=File' in s
p.write_text(s)
