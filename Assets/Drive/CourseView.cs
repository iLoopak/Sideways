using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Drive
{
    Transform ghost;
    Material ghostPaint;
    void SetCourse()
    {
        if(ghost)ghost.gameObject.SetActive(false);
        if(!trial.Ranked || trial.shift.Private)return;
        if(!ghost)
        {
            var batch=Model(car.spec,true);
            if(!ghostPaint)ghostPaint=new Material(Resources.Load<Shader>("Trace"));
            ghost=batch.Bake("Local best",ghostPaint,false);
        }
    }
    void CourseFrame()
    {
        if(!trial.Ranked || trial.shift.Private)return;
        Mastery run=trial.mastery;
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
            ghost.SetPositionAndRotation(Valley.P(p.x,p.z,.04f+Quays.Crown(p.z)),Quaternion.Euler(-Atan(Valley.Slope(p.z))*Rad2Deg,0,0)*Quaternion.Euler(0,p.y*Rad2Deg,0));
        }
        if(ghost.gameObject.activeSelf!=show)ghost.gameObject.SetActive(show);
    }
}
