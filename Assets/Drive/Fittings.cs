using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Measured deck station, base elevation, stand height, half span, chord,
// sweep, deck mounts, rocker height, intake start, end, half width and flare.
readonly struct Mount
{
    public readonly string wing,sill,hood,wheels;
    public readonly float deck,baseY,lift,span,chord,sweep,mount,rocker,start,end,vent,flare;
    public Mount(string w,string s,string h,string r,float z,float y,float a,float b,float c,float d,float m,float k,float f,float l,float u,float e){
        wing=w;sill=s;hood=h;wheels=r;deck=z;baseY=y;lift=a;span=b;chord=c;sweep=d;mount=m;rocker=k;start=f;end=l;vent=u;flare=e;
    }
    public static Mount For(Vehicle v)=>v.id switch{
        "pico"=>new("ROOF KICK","CLUB STEP","TWIN NACA","POP 08",-1.27f,1.43f,.14f,.79f,.281f,-.08f,.48f,.19f,1.14f,1.53f,.21f,.052f),
        "regent"=>new("TOURING LIP","LONG RAIL","EXECUTIVE","SPLIT 06",-2.249f,.91f,.235f,.988f,.23f,.096f,.61f,.213f,1.58f,2.13f,.365f,.065f),
        "strix"=>new("ENDURANCE","GT UNDERCUT","GT EXTRACTOR","VECTOR 09",-2.097f,1.21f,.225f,1.092f,.297f,.087f,.677f,.19f,1.39f,1.821f,.281f,.112f),
        "RS"=>new("RELAY RS","STEP RS","DUPLEX","BLADE 09",-2.04f,1.17f,.232f,1.089f,.338f,-.049f,.544f,.191f,1.32f,1.793f,.305f,.095f),
        "nami"=>new("SWAN S","COVE","TURBO DUCT","IVORY 05",-2.032f,.979f,.372f,1.058f,.341f,.103f,.585f,.187f,1.128f,1.682f,.343f,.087f),
        "runa"=>new("RALLY ARC","GRAVEL FIN","RALLY POD","TURBINE 12",-1.538f,1.11f,.316f,.876f,.276f,-.059f,.47f,.251f,1.331f,1.619f,.253f,.071f),
        "flint"=>new("DRAG PLANE","SIDE PIPE","RAM AIR","FAN 07",-2.118f,.944f,.29f,1.029f,.398f,-.104f,.683f,.235f,1.194f,1.999f,.248f,.096f),
        "dvor"=>new("CIRCUIT 32","COACHLINE","SIX SLOT","GOLD 06",-2.004f,.933f,.268f,.962f,.243f,.059f,.572f,.292f,1.399f,1.934f,.36f,.063f),
        "vesper"=>new("HALO R","SCISSOR","AERO BRIDGE","FLUX 08",-1.984f,.959f,.369f,1.074f,.333f,.137f,.557f,.147f,1.305f,1.719f,.213f,.134f),
        _=>new("RELAY 240","VALANCE","CROSS FLOW","SUNBURST 05",-2.063f,.98f,.336f,1.02f,.31f,.04f,.611f,.192f,1.324f,1.914f,.28f,.081f)
    };
}

public partial class MeshBatch
{
    // Store independent triangle corners in the same order as the imported
    // panels so the contact worker can subdivide a fitted surface too.
    void Panel(int color,V a,V b,V c,V d,byte finish=214)
    {
        var ink=Ink(color,finish);
        void Tri(V p,V q,V r){
            var n=V.Cross(q-p,r-p).normalized;
            if(n==V.zero)return;
            int k=points.Count;
            indices.Add(k+2);indices.Add(k+1);indices.Add(k);
            void Put(V v){Add(v,ink);imported.Add(n);atlas?.Add(Vector2.left);}
            Put(r);Put(q);Put(p);
        }
        Tri(a,b,c);Tri(c,d,a);
    }
    public void Fittings(Vehicle v,int[] build)
    {
        var fit=Mount.For(v);
        if(build[2]!=0)Scoop(v,fit);
        if(build[1]!=0)Sills(v,fit);
        if(build[0]!=0)FoilKit(v,fit);
    }
    const int carbon=0x192331,signal=0xffac20;
    void FoilKit(Vehicle v,Mount f)
    {
        float top=f.baseY+f.lift;
        V Foil(float u,float t,float h)=>new(u*f.span,top+.036f*u*u+.035f*Sin(PI*t)-t*.025f+h,
            f.deck+f.chord*(t-.69f)+f.sweep*u*u);
        for(int s=-1;s<=1;s+=2){
            float spread=v==Vehicle.Flint||v==Vehicle.Pico?.13f:.052f;
            V Post(float u,float t){
                float x=f.mount+spread*t;
                return new V(s*x,Lerp(f.baseY,top+.008f,t),f.deck+f.chord*(u-.5f)*.38f+.046f*Sin(t*PI)+t*(f.sweep*x*x/(f.span*f.span)-.062f));
            }
            for(int j=0;j<6;j++){
                float a=j/6f,b=(j+1)/6f;
                Panel(carbon,Post(0,a),Post(1,a),Post(1,b),Post(0,b));
                Panel(signal,Post(.14f,a)+V.right*s*.003f,Post(.29f,a)+V.right*s*.003f,Post(.29f,b)+V.right*s*.003f,Post(.14f,b)+V.right*s*.003f);
            }
            V End(float t,float h)=>Foil(s,t,h*(f.chord*.57f)-.082f)+V.forward*(h*.042f-.018f);
            Panel(signal,End(0,0),End(1,0),End(.92f,1),End(0,1));
            Panel(carbon,End(.24f,0)+V.right*s*.002f,End(.5f,0)+V.right*s*.002f,End(.63f,1)+V.right*s*.002f,End(.37f,1)+V.right*s*.002f);
        }
        for(int i=-10;i<10;i++)for(int j=0;j<7;j++){
            float a=i*.1f,b=a+.1f,p=j/7f,q=(j+1)/7f;
            Panel(j==0?signal:carbon,Foil(a,p,0),Foil(a,q,0),Foil(b,q,0),Foil(b,p,0));
            Panel(carbon,Foil(a,p,-.023f),Foil(b,p,-.023f),Foil(b,q,-.023f),Foil(a,q,-.023f));
            if(j==0||j==6){
                float t=j==0?0:1;
                Panel(carbon,Foil(a,t,0),Foil(b,t,0),Foil(b,t,-.023f),Foil(a,t,-.023f));
            }
        }
    }
    void Sills(Vehicle v,Mount f)
    {
        float front=v.legacy?1.34f:v.front,back=v.legacy?1.34f:v.rear;
        for(int s=-1;s<=1;s+=2){
            V At(float t,float d,float h){
                float kick=Pow(1-t,v==Vehicle.Vesper?3:6);
                float x=v.width-.014f+f.flare*(d+.31f*kick-.48f*Sin(t*PI));
                float z=Lerp(-back+v.radius+.121f,front-v.radius-.123f,t);
                return new V(s*x,f.rocker+h+kick*f.flare*1.41f,z);
            }
            for(int j=0;j<18;j++){
                float a=j/18f,b=(j+1)/18f;
                void Strip(float d,float h,float e,float l,int c)=>Panel(c,At(a,d,h),At(b,d,h),At(b,e,l),At(a,e,l));
                Strip(-3.1f,.041f,.12f,.048f,carbon);
                Strip(.12f,.048f,.45f,-.029f,j==2||j==4?signal:carbon);
                Strip(.45f,-.029f,1,-.044f,0x414955);
                Strip(1,-.044f,1,-.069f,signal);
                Strip(1,-.069f,-3.1f,-.062f,carbon);
            }
            Panel(carbon,At(0,1,-.055f),At(.175f,1,-.048f),At(.086f,.76f,.067f),At(0,.64f,.113f));
        }
    }
    // Intersect a vertical ray with the original body triangles. This follows
    // both the Blender crown and the nonuniform surface of the mapped shells.
    float Top(float x,float z,int count)
    {
        float h=0;
        for(int i=0;i<count;i+=3){
            var a=points[i];var b=points[i+1];var c=points[i+2];
            if(x<a.x&&x<b.x&&x<c.x||x>a.x&&x>b.x&&x>c.x||z<a.z&&z<b.z&&z<c.z||z>a.z&&z>b.z&&z>c.z)continue;
            var u=b-a;var v=c-a;
            float d=u.x*v.z-u.z*v.x;
            if(Abs(d)<.0000001f)continue;
            float r=((x-a.x)*v.z-(z-a.z)*v.x)/d,t=((z-a.z)*u.x-(x-a.x)*u.z)/d;
            if(r>=0&&t>=0&&r+t<=1)h=Max(h,a.y+r*u.y+t*v.y);
        }
        return h;
    }
    void Scoop(Vehicle v,Mount f)
    {
        int count=points.Count;
        bool single=v==Vehicle.Flint||v==Vehicle.Runa||v==Vehicle.Standard;
        for(int s=single?0:-1;s<=1;s+=2){
            float x=s*f.vent,w=single?.241f:.119f;
            float y=Top(x,f.start,count),endY=Top(x,f.end,count);
            if(y<.45f)y=Top(x+.035f,f.start,count);
            if(endY<.45f)endY=Top(x+.035f,f.end,count);
            V At(float t,float u,float up){
                float camber=Sin(PI*t)*.042f;
                float height=v==Vehicle.Flint?t*.115f:.051f*(1-t);
                return new V(x+u*w*(.83f+.17f*t),Lerp(y,endY,t)+camber+height+.021f+up,Lerp(f.start,f.end,t));
            }
            for(int j=0;j<8;j++){
                float a=j/8f,b=(j+1)/8f;
                Panel(0x0d1523,At(a,-1,0),At(b,-1,0),At(b,1,0),At(a,1,0));
                for(int k=-1;k<=1;k+=2)
                    Panel(carbon,At(a,k,0),At(b,k,0),At(b,k*1.17f,-.146f),At(a,k*1.17f,-.146f));
                if(j%2==0)Panel(j==0?signal:0x51616d,At(a,-.88f,.022f),At(b,-.88f,.005f),At(b,.88f,.005f),At(a,.88f,.022f));
            }
            foreach(int t in new[]{0,1})Panel(carbon,At(t,1,0),At(t,-1,0),At(t,-1.17f,-.15f),At(t,1.17f,-.15f));
        }
    }
}
