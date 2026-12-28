using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Both bridge approaches, the island and the west tee use the same metre
// stations for the pavement, the rails and the road contact queries.
public static class Quays
{
    public const int Loop=17,Arcade=18,West=214,East=540;
    public static bool Event(int id)=>id==Loop||id==Arcade;
    public static float Crown(float z)=>z< -39.5f&&z> -60.5f?.38f*Pow(Sin(PI*(z+39.5f)/21),2):0;
    public static float Pitch(float z)=>z< -39.5f&&z> -60.5f?.38f*PI/21*Sin(2*PI*(z+39.5f)/21):0;
    public static float Depth(float z)=>Valley.Height(z)+Crown(z);
    public readonly struct Slab{
        public readonly V a,b,c,d;
        public readonly bool left,right,line;
        public Slab(V a,V b,V c,V d,bool left,bool right,bool line){
            this.a=a;this.b=b;this.c=c;this.d=d;this.left=left;this.right=right;this.line=line;
        }
        public bool Contains(V p){
            bool Inside(V u,V v)=>(v.z-u.z)*(p.x-u.x)>=(v.x-u.x)*(p.z-u.z)-.0001f;
            return Inside(a,b)&&Inside(b,c)&&Inside(c,d)&&Inside(d,a);
        }
    }
    public static readonly List<Slab> surface=new();
    static readonly List<int>[] bins=new List<int>[120];
    static int Bin(float x)=>Clamp((int)((x-80)/4),0,bins.Length-1);
    static void Add(V a,V b,V c,V d,bool left=true,bool right=true,bool line=true){
        int lo=Bin(Min(Min(a.x,b.x),Min(c.x,d.x))),hi=Bin(Max(Max(a.x,b.x),Max(c.x,d.x)));
        for(int i=lo;i<=hi;i++)bins[i].Add(surface.Count);
        surface.Add(new Slab(a,b,c,d,left,right,line));
    }
    public static bool Paved(V p){
        foreach(int i in bins[Bin(p.x)])if(surface[i].Contains(p))return true;
        return false;
    }
    public static V Gap(V p){
        p.y=0;
        V best=V.right*10;
        void Test(V a,V b){
            if(Abs(a.z-p.z)>12&&Abs(b.z-p.z)>12)return;
            V d=b-a;
            V gap=p-a-d*Clamp01(V.Dot(p-a,d)/d.sqrMagnitude);
            if(gap.sqrMagnitude<best.sqrMagnitude)best=gap;
        }
        int k=Bin(p.x);
        for(int j=Max(0,k-2);j<=Min(k+2,bins.Length-1);j++)foreach(int i in bins[j]){
            Slab q=surface[i];
            if(q.left)Test(q.a,q.b);
            if(q.right)Test(q.d,q.c);
        }
        return best;
    }
    static float Bend(float x,float a,float b)=>.5f-.5f*Cos(PI*InverseLerp(a,b,x));
    static float Band(float x,float a,float b,float c,float d)=>Bend(x,a,b)-Bend(x,c,d);
    public static float North(float x)=>-34.5f+24*Bend(x,90,145)-8.5f*Bend(x,145,194)
        +23*Bend(x,234,286)-31*Bend(x,286,344)+23*Bend(x,344,400)-24*Bend(x,400,460)+9*Bend(x,460,520);
    public static float South(float x)=>-83-24*Bend(x,262,318)+35*Bend(x,318,382)-25*Bend(x,382,440)+14*Bend(x,440,494);
    public static float Lane(float x)=>-83-55*Bend(x,262,321)+14*Bend(x,321,353)-27*Bend(x,376,416)+68*Bend(x,416,494);
    static float Throat(){
        float half=0;
        foreach(var v in Vehicle.All)half=Max(half,v.width+v.reach*Sin(12*Deg2Rad));
        return half+.66f;
    }
    public static readonly float narrow=Throat();
    public static float Half(int row,float x)=>row==0?5+Bend(x,90,140)+4*Band(x,236,266,296,331)
        -1.5f*Band(x,339,352,376,390)+2*Band(x,400,437,467,512):
        row==1?6+2.6f*Band(x,293,317,328,354)-1.4f*Band(x,399,422,436,459):
        6-(6-narrow)*Band(x,322,353,376,405)-1.8f*Band(x,405,419,439,464);
    static float Axis(int row,float x)=>row==0?North(x):row==1?South(x):Lane(x);
    static float Width(int row,float x){
        float g=(Axis(row,x+1)-Axis(row,x-1))*.5f;
        return Half(row,x)*Sqrt(1+g*g);
    }
    public static V Edge(int row,int x,int side)=>new(x,0,Axis(row,x)+side*Width(row,x));
    public static float Span(int x,float z)=>x==West?5-.9f*Band(-z,39,47,55,63):6-.55f*Band(-z,39,48,54,63);
    public static V Arc(int x,int z,float angle,float radius=20)=>new(x+radius*Cos(angle*Deg2Rad),0,z+radius*Sin(angle*Deg2Rad));
    static Quays(){
        for(int i=0;i<bins.Length;i++)bins[i]=new List<int>();
        // The north tee spans x=194..234. Its two flared returns share the
        // inside radius of a 20 m corner with the bridge guardrails.
        V Lip(int x){
            float d=Min(15,Min(x-194,234-x));
            return new V(x,0,-39+14*Sqrt(Max(0,1-d*d/225)));
        }
        for(int x=81;x<520;x++){
            bool tee=x>=194&&x<234;
            V Low(int k)=>tee?Lip(k):Edge(0,k,-1);
            Add(Edge(0,x,1),Edge(0,x+1,1),Low(x+1),Low(x),true,x<209||x>=219,!tee);
        }
        // The island nose opens only when the two carriageways have separated.
        bool Split(int x)=>Edge(1,x,-1).z>Edge(2,x,1).z;
        for(int x=234;x<520;x++){
            bool split=Split(x)||Split(x+1);
            V Island(int k,int row){
                if(Split(k))return Edge(row,k,row==1?-1:1);
                return (Edge(1,k,-1)+Edge(2,k,1))*.5f;
            }
            if(split){
                Add(Edge(1,x,1),Edge(1,x+1,1),Island(x+1,1),Island(x,1));
                Add(Island(x,2),Island(x+1,2),Edge(2,x+1,-1),Edge(2,x,-1),true,true,Half(2,x)>4);
            }else Add(Edge(1,x,1),Edge(1,x+1,1),Edge(2,x+1,-1),Edge(2,x,-1),true,true,x<264||x>491);
        }
        foreach(int x in new[]{West,East})for(int z=-39;z> -63;z--){
            V A(int k,int side)=>new(x+side*Span(x,k),0,k);
            Add(A(z,1),A(z-1,1),A(z-1,-1),A(z,-1),true,true,x==East);
        }
        void Corner(int x,int z,int start,bool west=false){
            V E(int k,int side)=>Arc(x,z,start-k*3,20+side*(west?Lerp(6,5,Bend(k,0,30)):6));
            for(int i=0;i<30;i++)Add(E(i,1),E(i+1,1),E(i+1,-1),E(i,-1));
        }
        Corner(520,-39,90);Corner(520,-63,0);Corner(234,-63,-90,true);
    }
    public sealed class Path{
        public readonly List<V> axis=new();
        public readonly List<int> clips=new(),exits=new(),signs=new();
        public readonly List<string> names=new();
        public Path(bool technical){
            void Go(V v){
                if(axis.Count==0){axis.Add(v);return;}
                V a=axis[axis.Count-1];int n=CeilToInt(V.Distance(v,a));
                for(int i=1;i<=n;i++)axis.Add(V.Lerp(a,v,i/(float)n));
            }
            void Note(string label,int sign){names.Add(label);clips.Add(axis.Count-1);signs.Add(sign);}
            void Exit()=>exits.Add(axis.Count-1);
            void Turn(int x,int z,int start,int d,string label=null){
                for(int i=1;i<=30;i++){
                    Go(Arc(x,z,start+3*i*d));
                    if(i==15&&label!=null)Note(label,d);
                }
            }
            void Bridge(int x,int end)=>Go(new V(x,0,end));
            if(!technical){
                for(int x=227;x<=520;x++){
                    Go(new V(x,0,North(x)));
                    if(x==286)Note("Market sweep",-1);
                    if(x==344)Note("Rail bend",1);
                    if(x==310||x==374)Exit();
                }
                Turn(520,-39,90,-1,"East arch");Bridge(East,-63);Exit();
                Turn(520,-63,0,-1);
                for(int x=519;x>=234;x--){
                    Go(new V(x,0,South(x)));
                    if(x==382)Note("Boat club",1);
                    if(x==351)Exit();
                }
                Turn(234,-63,-90,-1,"Lock turn");Bridge(West,-39);
                Turn(194,-39,0,1);
                for(int x=193;x>=165;x--)Go(new V(x,0,North(x)));
            }else{
                for(int x=141;x<=194;x++)Go(new V(x,0,North(x)));
                Turn(194,-39,90,-1,"Inlet");Bridge(West,-63);Exit();
                Turn(234,-63,-180,1,"Crane");Go(new V(254,0,-83));Exit();
                for(int x=255;x<=520;x++){
                    Go(new V(x,0,Lane(x)));
                    if(x==321)Note("Coal store",1);
                    if(x==350)Exit();
                    if(x==416)Note("Cooperage",1);
                    if(x==444)Exit();
                }
                Turn(520,-63,-90,1,"East landing");Bridge(East,-39);
                Turn(520,-39,0,1);
                for(int x=519;x>=476;x--)Go(new V(x,0,North(x)));
            }
            Exit();
        }
    }
    public static readonly Path circuit=new(false),arcade=new(true);
}
