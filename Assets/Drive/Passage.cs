using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Pure render-time timetable. No access to Motor, route progress or Random.
sealed class Passage
{
    public const float TugStart=78, LaunchStart=24;
    const float Water=-.68f, Radius=3.25f, West=228, East=525;
    const float Straight=78, Turn=8, Ramp=6, Half=Straight+Turn;
    const float Slow=PI*Radius/Turn, Cruise=(East-West-Ramp*Slow)/(Straight-Ramp);
    readonly Transform rail,lamps;
    bool returning;
    readonly Vessel tug, launch;
    double elapsed;
    public Passage(Valley valley){
        var b=new RiverStock();
        rail=b.MotorCoach(valley.cut,out lamps);
        tug=new Vessel(b.Launch(valley.solid,true),valley.solid);
        launch=new Vessel(b.Launch(valley.solid,false),valley.solid);
        Hide();
    }

    // One finite viaduct line. A double-ended unit changes ends at rest,
    // with asymmetric layovers. Never wraps a moving mesh across the map.
    public static float Rail(float clock,out float velocity,out bool back){
        float t=Repeat(clock-17.35f,137);
        back=t>=61;
        if(back)t-=61;
        const float coast=25, ease=7, speed=235/coast;
        float a=Min(t,ease),b=Clamp(t-coast,0,ease);
        velocity=(back?-1:1)*speed*(a-b)/ease;
        float s=speed*((a*a-b*b)/(2*ease)+Clamp(t-ease,0,coast-ease)+b);
        return back?34-s:-201+s;
    }

    // Neither road span has headroom for a cabin. Stay in the navigable
    // basin between them, turn in open water, pass under the stone arches.
    public static V Channel(float clock,out V heading,out float speed){
        float t=Repeat(clock,2*Half);
        int d=t<Half?1:-1;
        if(d<0)t-=Half;
        if(t>Straight){
            float a=(t-Straight)*PI/Turn;
            speed=Slow;
            heading=new V(d*Cos(a),0,d*Sin(a));
            return new V((d>0?East:West)+d*Radius*Sin(a),Water,-49-d*Radius*Cos(a));
        }
        float u=Min(t,Straight-t);
        float k=Min(u/Ramp,1);
        speed=Lerp(Slow,Cruise,k);
        float s=(Slow+speed)*.5f*Min(u,Ramp)+Cruise*Max(u-Ramp,0);
        if(t>Straight*.5f)s=East-West-s;
        heading=V.right*d;
        return new V(d>0?West+s:East-s,Water,-49-d*Radius);
    }

    static bool Near(Transform obj,bool show){
        // The entire detailed model switches only beyond the crane frustum.
        if(obj.gameObject.activeSelf!=show)obj.gameObject.SetActive(show);
        return show;
    }
    public void Hide(){
        Near(rail,false);tug.Hide();launch.Hide();
    }
    public void Tick(float dt,V eye,out float rails,out float wash,out float pitch){
        elapsed=(elapsed+dt)%(137*172);
        float t=(float)elapsed;
        float z=Rail(t,out float speed,out bool south);
        V p=new V(364,8.89f,z);
        float distance=(eye-p).sqrMagnitude;
        rail.position=p;
        Near(rail,distance<100*100);
        if(south!=returning){
            returning=south;
            lamps.localRotation=Quaternion.Euler(0,south?180:0,0);
        }
        rails=Clamp01(1-Sqrt(distance)/62)*Clamp01(Abs(speed)*.17f);
        pitch=Clamp((eye.z-z)*speed/260,-1,1);
        wash=tug.Tick(t+TugStart,eye)+launch.Tick(t+LaunchStart,eye);
    }

    sealed class Vessel
    {
        readonly Transform hull,foam;
        readonly Mesh wake;
        const int Rows=25, Strips=5;
        readonly V[] vertices=new V[Rows*Strips*2];

        public Vessel(Transform hull,Material mat){
            this.hull=hull;
            foam=new GameObject("Propeller wash").transform;
            wake=new Mesh{name="Stern ribbons"};
            wake.MarkDynamic();
            wake.vertices=vertices;
            foam.gameObject.AddComponent<MeshFilter>().sharedMesh=wake;
            var renderer=foam.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            // Share the two trailing corners with the next segment.
            int[] indices=new int[(Rows-1)*Strips*6];
            int n=0;
            for(int j=0;j<Strips;j++)
                for(int i=1;i<Rows;i++){
                    int k=2*(j*Rows+i-1);
                    indices[n++]=k;indices[n++]=k+2;indices[n++]=k+3;
                    indices[n++]=k;indices[n++]=k+3;indices[n++]=k+1;
                }
            wake.triangles=indices;
            var colors=new Color32[vertices.Length];
            var normals=new V[vertices.Length];
            for(int k=0;k<vertices.Length;k++){
                int strip=k/(Rows*2);
                colors[k]=MeshBatch.Ink(strip==0?0x77bcb3:strip<=2?0xc0ebe0:0x79c4bc);
                normals[k]=V.up;
            }
            wake.colors32=colors;wake.normals=normals;
            wake.bounds=new Bounds(V.zero,new V(30,1,30));
        }
        public void Hide(){Near(hull,false);Near(foam,false);}
        public float Tick(float t,V eye){
            V p=Channel(t,out V dir,out float speed);
            float distance=(p-eye).sqrMagnitude;

            float size=hull.localScale.x;
            hull.SetPositionAndRotation(p+V.up*(.025f*Sin(t*2.7f)),
                Quaternion.LookRotation(dir)*Quaternion.Euler(.74f*Sin(3*t),0,1.34f*Sin(2*t)));
            if(distance>100*100){Hide();return 0;}
            Near(hull,true);Near(foam,true);
            foam.position=p;
            // Each pair samples an older stern position. The wake bends
            // behind the boat instead of rotating rigidly around the bow.
            for(int i=0;i<Rows;i++){
                float u=i/(Rows-1f),age=u*2.44f;
                V q=Channel(t-age,out V tangent,out float v)-p;
                V right=V.Cross(V.up,tangent);
                float ripple=Sin(i*1.72f-t*7);
                for(int j=0;j<Strips;j++){
                    int k=2*(j*Rows+i);
                    float side=j==0?0:j%2==1?-1:1;
                    float width=(1-u)*(j==0?.37f:j<3?.127f:.074f)*(1+.44f*ripple)*(.28f+.72f*v/Cruise);
                    float spread=(j==0?.062f*ripple:side*((j<=2?.9f:.61f)+u*v*.42f+.04f*ripple));
                    V center=q+size*(right*spread-tangent*(j==0?2.36f:j<=2?.32f:1.75f));
                    center.y=.025f+.002f*j;
                    vertices[k]=center-right*width;vertices[k+1]=center+right*width;
                }
            }
            wake.SetVertices(vertices,0,vertices.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
            return Clamp01(1-Sqrt(distance)/41)*speed/Cruise;
        }
    }
}

public partial class Drive
{
    Passage passing;
    bool passagesLive;
    volatile float railMix,waterMix,railPitch;
    void Passages(float dt){
        if(trial.mode!=4){
            if(passagesLive){passing.Hide();passagesLive=false;}
            railMix=waterMix=0;
            return;
        }
        passagesLive=true;
        passing.Tick(dt,car.pos,out float track,out float water,out float doppler);
        float air=1-.28f*sky.rain-.1f*sky.night;
        railPitch=doppler;
        railMix=track*air;
        waterMix=water*air;
    }
}
