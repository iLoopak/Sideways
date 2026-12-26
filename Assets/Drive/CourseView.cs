using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Drive
{
    readonly Transform[][] guides=new Transform[4][];
    Transform[] current;
    int visibleNode=-1;
    Transform ghost;
    Material ghostPaint;

    Transform[] GuideMeshes(Lines routeLine)
    {
        var markers=new Transform[routeLine.points.Count];
        for(int i=1;i<markers.Length;i++)
        {
            var mesh=new MeshBatch();
            V start=routeLine.points[i-1], end=routeLine.points[i];
            V f=(end-start).normalized, side=V.Cross(V.up,f);
            V On(V p)=>Valley.P(p.x,p.z,.065f);
            int apex=routeLine.clips.IndexOf(i);
            bool split=routeLine.exits.Contains(i);
            int ink=apex>=0 ? 0xffb335 : 0x5ef4d0;
            int steps=Max(1,RoundToInt(V.Distance(start,end)/4));
            for(int j=1;j<=steps;j++)
            {
                V q=V.Lerp(start,end,j/(float)steps);
                if(j==steps && (apex>=0 || split))continue;
                for(int s=-1;s<=1;s+=2)
                    mesh.Segment(ink,On(q-f*.45f+side*(s*.42f)),On(q),.105f);
            }
            if(apex>=0)
            {
                for(int s=-1;s<=1;s+=2)
                    for(int j=-1;j<=1;j++)
                    {
                        V q=end+f*(j*.58f);
                        mesh.Segment(ink,On(q+side*(s*1.52f)-f*.21f),On(q+side*(s*1.21f)+f*.21f),.21f);
                    }
            }
            if(split)
            {
                for(int j=-5;j<=5;j++)
                    mesh.Segment(j%2==0 ? 0xfff2d6 : ink,On(end+side*(j*.48f)),On(end+side*((j+1)*.48f)),.28f);
            }
            markers[i]=mesh.Bake("Line "+i,valley.solid,false);
            markers[i].gameObject.SetActive(false);
        }
        return markers;
    }
    void SetCourse()
    {
        if(current!=null)
            for(int i=1;i<current.Length;i++) current[i].gameObject.SetActive(false);
        current=null;
        visibleNode=-1;
        if(ghost)ghost.gameObject.SetActive(false);
        if(!trial.Ranked)return;
        int id=trial.mode-5;
        current=guides[id]??=GuideMeshes(trial.mastery.line);
        if(!ghost)
        {
            var batch=new MeshBatch();
            batch.Load("Vela",V.zero);
            ghostPaint=new Material(Resources.Load<Shader>("Trace"));
            ghost=batch.Bake("Local best",ghostPaint,false);
        }
    }
    void CourseFrame()
    {
        if(!trial.Ranked)return;
        Mastery run=trial.mastery;
        if(visibleNode!=run.node)
        {
            visibleNode=run.node;
            for(int i=1;i<current.Length;i++)
                current[i].gameObject.SetActive(i>=run.node && i<run.node+3);
        }
        V[] poses=run.best?.poses;
        float phase=run.ticks/12f;
        int k=(int)phase;
        bool show=run.showGhost && !trial.results && poses!=null && k+1<poses.Length;
        if(show)
        {
            V p=V.Lerp(poses[k],poses[k+1],phase-k);
            float fade=InverseLerp(1.6f,4.7f,V.Distance(car.pos,new V(p.x,0,p.z)));
            show=fade>0;
            ghostPaint.SetColor("_Tint",new Color(.14f,1,.75f,.39f*fade));
            ghost.SetPositionAndRotation(Valley.P(p.x,p.z,.04f),Quaternion.Euler(-Atan(Valley.Slope(p.z))*Rad2Deg,0,0)*Quaternion.Euler(0,p.y*Rad2Deg,0));
        }
        if(ghost.gameObject.activeSelf!=show)ghost.gameObject.SetActive(show);
    }
}
