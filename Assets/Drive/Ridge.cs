using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Stations shared by the road surface, collision rails, route notes and pilots.
public static class Ridge
{
    public const int Works=14,Pass=15,Race=16,Base=426,Top=882,Radius=50;
    public const int Grid=843,Finish=461;
    public const int Arcade=19;
    public static bool Rival(int id)=>id==11||id==Race||id==Arcade;
    public static readonly int[] marks={835,829,790,746,706,681,632,602,528,Finish};
    public static readonly int[] west={490,553,691,759,821},east={829,763,706,602,481};
    public static readonly string[] pit={"Clay bank","Crusher","Hopper","Spur","Stone gate"};
    public static readonly string[] hill={"Radio bend","Lookout","Upper firs","Rock cut","Hall approach"};
    static float Phase(float z)=>(z-456)/18+.32f*Sin((z-456)/36);
    public static float Wave(float z)=>21*Sin(Phase(z));
    public static float Gradient(float z)=>1.166667f*Cos(Phase(z))*(1+.16f*Cos((z-456)/36));
    static float Ease(float a,float b,float z)=>SmoothStep(0,1,InverseLerp(a,b,z));
    public static float X(int s,float z){
        if(s>0){
            if(z<456){
                float t=Clamp01((z-426)/30);
                return Lerp(27,50,t*t*(3-2*t))+30*Gradient(456)*t*t*(t-1);
            }
            if(z>852){
                float t=Clamp01((z-852)/30);
                return 50+Wave(852)*(1-t)*(1-t)*(1+2*t)+30*Gradient(852)*t*(1-t)*(1-t);
            }
            return 50+Wave(z);
        }
        float Bend(float a,float b)=>.5f-.5f*Cos(PI*InverseLerp(a,b,z));
        return -(27+44*Bend(Base,490)-40*Bend(490,553)+21*Bend(553,594)
            +23*Bend(645,691)-45*Bend(691,759)+37*Bend(759,821)-17*Bend(821,Top));
    }
    // Project the longest three-disc car at a 10 degree approach plus 60 cm per side.
    public static readonly float throat=Throat();
    static float Throat(){
        float half=0;
        foreach(var v in Vehicle.All)half=Max(half,v.width+v.reach*Sin(10*Deg2Rad));
        return half+.60f;
    }
    public static float Half(int s,float z){
        if(s>0)return 6+1.6f*Ease(470,510,z)*Ease(600,550,z)-1.6f*Ease(605,626,z)*Ease(670,644,z)
            +1.25f*Ease(753,783,z)*Ease(825,795,z);
        return 6+7*Ease(477,513,z)*Ease(577,552,z)-(6-throat)*Ease(575,610,z)*Ease(663,634,z)
            -2.35f*Ease(707,741,z)*Ease(793,767,z)+2*Ease(787,816,z)*Ease(872,833,z);
    }
    public static V Edge(int s,int k,int side){
        float slope=(X(s,k+1)-X(s,k-1))*.5f;
        return new V(X(s,k)+side*Half(s,k)*Sqrt(1+slope*slope),0,k);
    }
    public static V Mouth(int s,int side)=>Estate.Arc(s>0?(side>0?12:27):(side>0?53:68),30.5f);
    public static bool Open(int i)=>i>=12&&i<27||i>=53&&i<68;
    public static V Crest(int i,float side)=>new((Radius+side*6)*Cos(PI*i/160),0,Top+(Radius+side*6)*Sin(PI*i/160));
    static readonly V[][] rails=new V[4][],ring=new V[2][];
    static Ridge(){
        for(int j=0;j<4;j++){
            var row=rails[j]=new V[Top-Base+2];
            int s=j<2?-1:1,side=j%2==0?-1:1;
            row[0]=Mouth(s,side);
            for(int z=Base;z<=Top;z++)row[z-Base+1]=Edge(s,z,side);
        }
        for(int j=0;j<2;j++){
            ring[j]=new V[161];
            for(int i=0;i<=160;i++)ring[j][i]=Crest(i,2*j-1);
        }
    }
    public static bool Paved(V p){
        if(p.z>=Top)return Abs(Sqrt(p.x*p.x+(p.z-Top)*(p.z-Top))-Radius)<=6;
        int j=p.x>0?2:0,k=Clamp(FloorToInt(p.z)-Base+1,0,Top-Base+1);
        float At(V[] row){
            V a=row[k],b=row[k+1];
            return Lerp(a.x,b.x,InverseLerp(a.z,b.z,p.z));
        }
        return p.z>=398&&p.x>=At(rails[j])&&p.x<=At(rails[j+1])&&
            (p.z>417||p.x*p.x+(p.z-386)*(p.z-386)>30*30);
    }
    public static V Gap(V p){
        p.y=0;
        V best=V.right*50;
        void Test(V a,V b){
            V d=b-a,g=p-a-d*Clamp01(V.Dot(p-a,d)/d.sqrMagnitude);
            if(g.sqrMagnitude<best.sqrMagnitude)best=g;
        }
        int j=p.x>0?2:0,k=FloorToInt(p.z)-Base+1;
        for(int n=j;n<=j+1;n++)
        for(int i=Max(0,k-8);i<=Min(Top-Base,Max(0,k+8));i++)Test(rails[n][i],rails[n][i+1]);
        if(p.z>Top-10){
            int a=(int)(Atan2(Max(0,p.z-Top),p.x)*160/PI);
            for(int n=0;n<2;n++)for(int i=Max(0,a-6);i<Min(160,a+7);i++)Test(ring[n][i],ring[n][i+1]);
        }
        return best;
    }
}

// Festival spur. Both sets of rails and the road triangles use these exact
// samples. The original ridge remains intact outside the closed course.
public static class Spur
{
    public const int Start=638, Nose=620, Joint=612, Foot=604, Tail=584, End=566;
    public const float Width=9.4f;
    public static bool Active {get;private set;}
    public static bool Open {get;private set;}
    public static void Set(bool running,bool clear=false){Active=running;Open=running&&clear;}
    public static V Lip(int z)=>Ridge.Edge(1,z,-1);
    public static V Outer(int z){
        float t=Sin(PI*Clamp01((z-End)/(float)(Start-End)));
        return Lip(z)-V.right*(Width*2*t*t);
    }
    public static V Inner(int z)=>Outer(z)+V.right*Width;
    public static float Centre(float z){
        if(z<=End-6||z>=Start+6)return Ridge.X(1,z);
        int k=FloorToInt(z);
        float lane=Lerp(Outer(k).x,Outer(k+1).x,z-k)+Width*.5f;
        return Lerp(Ridge.X(1,z),lane,SmoothStep(0,1,Min(InverseLerp(Start+6,Start-6,z),InverseLerp(End-6,End+6,z))));
    }
    public static bool OnLine(V p)=>p.z>=Tail&&p.z<=Nose&&Abs(p.x-Centre(p.z))<=Width*.5f;
    public static bool Alternate(V p){
        if(p.z<End||p.z>Start||!Open&&p.z>=Foot&&p.z<=Nose)return false;
        int k=FloorToInt(p.z);
        float x=Lerp(Outer(k).x,Outer(k+1).x,p.z-k);
        return p.x>=x && p.x<=x+Width;
    }
    // Nearest segment of the union. Retain the main road wall between
    // splitter noses. Until both leaves land the fence and both abutments close the crossing.
    static readonly V[] left=new V[Start-End+17],right=new V[Start-End+17],spur=new V[Start-End+17];
    static Spur(){
        for(int i=0;i<left.Length;i++){
            int z=i+End-8;
            left[i]=Lip(z);right[i]=Ridge.Edge(1,z,1);spur[i]=Outer(z);
        }
    }
    public static V Gap(V p){
        p.y=0;V best=V.right*50;
        void Test(V a,V b){
            V d=b-a,m=p-a-d*Clamp01(V.Dot(p-a,d)/d.sqrMagnitude);
            if(m.sqrMagnitude<best.sqrMagnitude)best=m;
        }
        int index=FloorToInt(p.z)-End+8;
        for(int i=Max(0,index-7);i<=Min(left.Length-2,index+7);i++){
            int z=i+End-8;
            if(!Open&&(z==Foot||z==Nose))Test(spur[i],spur[i]+V.right*Width);
            Test(right[i],right[i+1]);
            Test(spur[i],spur[i+1]);
            if(z>=Tail && z<Nose){
                Test(left[i],left[i+1]);
                Test(spur[i]+V.right*Width,spur[i+1]+V.right*Width);
            }else if(!Open&&z>=Nose&&z<Start)Test(left[i],left[i+1]);
        }
        return best;
    }
}
