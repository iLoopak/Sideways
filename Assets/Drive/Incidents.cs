using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Contact manifolds persist through solver chatter. A new incident requires
// more than half a metre of daylight for 36 consecutive physics steps.
public sealed class Incidents
{
    public struct Hit
    {
        public V local;
        public float speed,tangent,severity;
        public bool civilian;
        public int points;
        public string region;
    }
    public int count,cost;
    public float loss;
    public Hit last;
    struct Contact {public bool near,latched,ever; public int clear; public Hit peak;}
    readonly Contact[] contacts=new Contact[160];
    public bool Touched(int i)=>contacts[i].ever;
    public void Reset(){System.Array.Clear(contacts,0,contacts.Length);count=cost=0;loss=0;last=default;}
    public void Touch(int index,float gap,Motor m,V n,V arm,V relative,bool civilian)
    {
        if(gap>.5f)return;
        ref Contact c=ref contacts[index];
        c.near=true;
        if(gap>=0 || c.latched)return;
        float speed=Max(0,-V.Dot(relative,n));
        float tangent=Abs(V.Cross(relative,n).y);
        if(speed<=c.peak.speed || speed<.32f && tangent<3)return;
        V point=arm-n*m.spec.width;
        float x=V.Dot(point,m.right),z=V.Dot(point,m.forward);
        bool end=Abs(V.Dot(m.forward,n))>.65f;
        float severity=InverseLerp(2.4f,10,speed);
        float fault=civilian && V.Dot(m.vel,-n)<.2f?.35f:1;
        c.peak=new Hit{local=new V(x,.64f,z),speed=speed,tangent=tangent,severity=severity,civilian=civilian,
            points=RoundToInt((22+Min(3,speed)*10+severity*285)*fault),
            region=end?(z>0?"Front":"Rear"):(x>0?"Right":"Left")};
    }
    public void Commit(Motor m)
    {
        for(int i=0;i<contacts.Length;i++)
        {
            ref Contact c=ref contacts[i];
            if(!c.near){if(c.latched && ++c.clear>=36)c.latched=false;continue;}
            c.near=false;c.clear=0;
            if(c.latched || c.peak.points==0)continue;
            c.latched=c.ever=true;last=c.peak;c.peak=default;
            count++;cost+=last.points;
            float scale=last.region=="Front"?.26f:last.region=="Rear"?.18f:.12f;
            loss=Min(.32f,loss+last.severity*scale);
            m.powerLoss=loss;
        }
    }
}
