from pathlib import Path
p=Path('Assets/Drive/Replay.cs')
s=p.read_text().replace('    void FleetTestStart()', '''    readonly System.Diagnostics.Stopwatch stageTimer=new();
    double inputMs,renderMs,submittedMs;
    void BeginView(UnityEngine.Rendering.ScriptableRenderContext ctx,Camera view){
        if(view==cam)renderMs=stageTimer.Elapsed.TotalMilliseconds;
    }
    void EndView(UnityEngine.Rendering.ScriptableRenderContext ctx,Camera view){
        if(view==cam)submittedMs=stageTimer.Elapsed.TotalMilliseconds;
    }
    void FleetTestStart()''').replace('Fleetmovie=File.Exists','''stageTimer.Start();
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering+=BeginView;
        UnityEngine.Rendering.RenderPipelineManager.endCameraRendering+=EndView;
        Fleetmovie=File.Exists''').replace('case "Fleet":FleetReplay','case "Fleet":inputMs=stageTimer.Elapsed.TotalMilliseconds;FleetReplay').replace('double[] stamp=new double[16001];','''double[] stamp=new double[16001],inputs=new double[16001],startsView=new double[16001],endsView=new double[16001],endsFrame=new double[16001];''').replace('stamp[n]=clock.', '''inputs[n]=inputMs;startsView[n]=renderMs;endsView[n]=submittedMs;endsFrame[n]=stageTimer.Elapsed.TotalMilliseconds;
                stamp[n]=clock.''').replace('focus,gc,draws"','focus,gc,draws,input,begin,end,frameEnd"').replace('{drawTrace[i]}"','{drawTrace[i]},{inputs[i]:F4},{startsView[i]:F4},{endsView[i]:F4},{endsFrame[i]:F4}"')
p.write_text(s)
