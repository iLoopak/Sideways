using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Cross sections of the two terraces, including the shared stem below the island.
public static class Estate
{
    public const int Id=13, Fork=280, Crown=386, Radius=24;
    public const float Width=6.5f;
    public static readonly List<V> axis=new();
    public static readonly int[] apex=new int[5];
    public static readonly string[] labels={"Orchard","Garden bend","Assembly hall","Chestnuts","Lower terrace"};
    public static float Centre(int side,float z)
    {
        if(z<=244)return Valley.Road(z);
        if(z<266){
            float t=(z-244)/22;
            return Valley.Road(244)*(1-t)*(1-t)*(1+2*t)+22*1.166667f*Cos(214/18f)*t*(1-t)*(1-t);
        }
        float Bend(float a,float b,float t)=>Lerp(a,b,.5f-.5f*Cos(PI*t));
        if(z<=310)return side*Bend(0,26,(z-266)/44);
        float mid=side>0?14:38;
        return side*(z<=348?Bend(26,mid,(z-310)/38):Bend(mid,24,(z-348)/38));
    }
    public static float Edge(int side,float z,bool inner)
    {
        if(z<Fork)return Centre(side,z)+side*Lerp(6.35f,Abs(Centre(1,Fork)),InverseLerp(260,Fork,z));
        float half=Width;
        if(z<=310)half=Lerp(Abs(Centre(1,Fork)),Width,InverseLerp(Fork,287,z));
        return Centre(side,z)+side*(inner?-half:half);
    }
    public static V Arc(int i,float r)=>new(r*Cos(PI*i/80),0,Crown+r*Sin(PI*i/80));
    // Build the curb polylines once. Each of three contact discs samples
    // adjacent stations at 180 Hz, without repeating the cosine construction.
    static readonly V[][] rails=new V[4][];
    static readonly V[][] rim=new V[2][];
    static Estate(){
        for(int j=0;j<4;j++){
            var row=rails[j]=new V[Crown-219+1];
            for(int z=219;z<=Crown;z++)row[z-219]=new V(Edge(j<2?-1:1,z,j%2==1),0,z);
        }
        for(int j=0;j<2;j++){
            rim[j]=new V[81];
            for(int i=0;i<=80;i++)rim[j][i]=Arc(i,Radius+(j==0?-Width:Width));
        }
        for(int z=248;z<=Crown;z++){
            if(z==310)apex[0]=axis.Count;
            if(z==348)apex[1]=axis.Count;
            axis.Add(new V(Centre(1,z),0,z));
        }
        for(int i=1;i<80;i++){
            if(i==40)apex[2]=axis.Count;
            axis.Add(Arc(i,Radius));
        }
        for(int z=Crown;z>=248;z--){
            if(z==348)apex[3]=axis.Count;
            if(z==310)apex[4]=axis.Count;
            axis.Add(new V(Centre(-1,z),0,z));
        }
    }
    public static bool Paved(V p){
        if(p.z>=Crown)return Abs(Sqrt(p.x*p.x+(p.z-Crown)*(p.z-Crown))-Radius)<=Width;
        return p.x>=Edge(-1,p.z,false)&&p.x<=Edge(1,p.z,false)
            &&(p.z<Fork||Abs(p.x)>=Edge(p.x>0?1:-1,p.z,true)*Sign(p.x));
    }
    public static V Gap(V p,bool open=false){
        p.y=0;
        V best=V.right*50;
        void Test(V a,V b){
            V d=b-a;
            V gap=p-a-d*Clamp01(V.Dot(p-a,d)/d.sqrMagnitude);
            if(gap.sqrMagnitude<best.sqrMagnitude)best=gap;
        }
        int z=FloorToInt(p.z);
        for(int j=0;j<4;j++){
            var row=rails[j];
            for(int k=Max(j%2==1?Fork:219,z-4);k<Min(Crown,z+5);k++)
                Test(row[k-219],row[k-218]);
        }
        if(z>=Crown-4){
            float angle=Clamp(Atan2(Max(0,p.z-Crown),p.x)*80/PI,0,80);
            for(int i=Max(0,(int)angle-2);i<Min(80,(int)angle+3);i++)
            for(int j=0;j<2;j++)if(!open||j==0||!Ridge.Open(i))Test(rim[j][i],rim[j][i+1]);
        }
        return best;
    }
}
