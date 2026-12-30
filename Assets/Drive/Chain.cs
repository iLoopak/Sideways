using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Simulation ticks, including during bullet time. Arcade position alone ranks
// finishers. The existing judge supplies ordered gates and fresh slide metres.
public sealed class Chain : Duel.ICourse
{
    public const int Id=Ridge.Arcade, Break=87, Fall=207, Cool=612;
    public const float Unit=4;
    public static readonly string[] Fields={"Club","Expert"};
    public sealed class Scene
    {
        public readonly int z,cost,impact,early,late;
        public int fire,hit;
        public Scene(int z,int cost,int impact,int early,int late){
            this.z=z;this.cost=cost;this.impact=impact;this.early=early;this.late=late;
        }
        public int Age(int now)=>fire==0?-10000:now-fire;
        public void Clear(){fire=hit=0;}
    }
    // A folding crossing at the gallery, then a short fall of stage stone.
    public readonly Scene gallery=new(629,2,Break,16,6), scree=new(483,1,Fall,38,5);
    public readonly int[] reactions=new int[3],branches=new int[3];
    public int field,shots,hits,self,ready,burstAt;
    public float charge;
    public V burst;
    public Scene last;
    Duel race;
    float slide;
    int tick=>race.ticks;
    public Scene Next=>gallery.fire==0&&race.You.m.pos.z>=gallery.z+gallery.late?gallery:
        scree.fire==0&&race.You.m.pos.z>=scree.z+scree.late?scree:null;
    public float Distance=>Next==null?0:race.You.m.pos.z-Next.z;
    public bool CanFire=>Next!=null&&tick>0&&!race.You.Done&&tick>=ready&&charge>=Next.cost&&
        Distance<=Next.early&&Distance>=Next.late&&race.You.m.vel.z<0;
    public int Age=>last==null?-10000:last.Age(tick);
    public float Rate{
        get{
            if(last==null)return 1;
            float offset=Age-last.impact;
            float ramp=SmoothStep(0,1,InverseLerp(-51,-12,offset))*SmoothStep(0,1,InverseLerp(69,23,offset));
            return 1-.70f*ramp;
        }
    }
    public int Misses=>(gallery.fire>0&&branches[0]!=1?1:0)+(scree.fire>0&&scree.hit==0?1:0);
    public void Reset(){
        if(race!=null)race.course=null;
        race=null;Spur.Set(false);
        Clear();
    }
    void Clear(){
        gallery.Clear();scree.Clear();
        for(int i=0;i<3;i++)reactions[i]=branches[i]=0;
        shots=hits=self=ready=burstAt=0;
        charge=slide=0;last=null;
    }
    public void Begin(Duel r,Motor player){
        Clear();Spur.Set(true);
        race=r;r.Begin(player,field*2,true);r.course=this;
    }
    public bool Fire(){
        if(!CanFire)return false;
        last=Next;shots++;
        charge-=last.cost;ready=tick+Cool;last.fire=tick;
        return true;
    }
    public int Place(Duel.Driver d){
        int n=1;
        foreach(var o in race.grid){
            if(o==d)continue;
            if(o.finish>0||d.finish>0){
                if(o.finish>0&&(d.finish==0||o.finish<d.finish||o.finish==d.finish&&o.id<d.id))n++;
                continue;
            }
            if(d.Done!=o.Done){if(d.Done)n++;continue;}
            if(o.gate>d.gate || o.gate==d.gate && (o.m.pos.z<d.m.pos.z||o.m.pos.z==d.m.pos.z&&o.id<d.id))n++;
        }
        return n;
    }
    public Duel.Driver At(int place)=>Place(race.You)==place?race.You:Place(race.grid[1])==place?race.grid[1]:race.grid[2];
    // Keep rolling clear of the line while the field finishes. These inputs
    // are used only after classification and never act on a live contender.
    public Duel.Input Runout(Duel.Driver d){
        Motor m=d.m;
        float z=m.pos.z;
        int order=Place(d);
        float lane=order==2?1.8f:-1.8f;
        float ahead=Clamp(m.speed*.42f,3.2f,6);
        float heading=Atan2(Ridge.X(1,z-ahead)+lane-m.pos.x,-ahead)*Rad2Deg;
        float turn=Clamp(DeltaAngle(m.heading*Rad2Deg,heading)/27-.27f*m.yaw,-1,1);
        float pace=Clamp((z-(436+6*(order-1)))*.95f,0,12);
        return new Duel.Input{turn=turn,gas=Clamp01((pace-m.speed)*.54f),brake=Clamp01((m.speed-pace)*.33f)};
    }
    public bool Route(Duel.Driver d,ref float target,ref float pace){
        Motor m=d.m;float z=m.pos.z;
        if(d.cut&&z>Spur.End-5){
            target=Clamp(target,-1.62f,1.62f);
            if(z<584)pace=Min(pace,11.8f);
            return true;
        }
        if(z>Spur.Nose&&z<Spur.Start+2 && gallery.fire>0){
            target=Max(.7f,target);return true;
        }
        float dist=z-scree.z;
        int age=scree.Age(tick);
        float when=age+dist*180/Max(5,-m.vel.z);
        if(dist< -3 || dist>25 || age<(d.id==0?0:field==0?105:59) || when<Fall-23||when>Fall+290)return false;
        reactions[d.id]|=2;
        if(dist<12 && m.pos.x-Ridge.X(1,z)<1)pace=Min(pace,field==0?6.5f:8.7f);
        foreach(var o in race.grid){
            if(o==d||o.Done)continue;
            float gap=z-o.m.pos.z;
            if(gap>0&&gap<8&&o.m.pos.x-Ridge.X(1,o.m.pos.z)>1)
                pace=Min(pace,Max(3,o.m.speed+gap-6));
        }
        target=Lerp(target,3.54f,InverseLerp(25,11,dist));
        return dist<16;
    }
    public const int Stones=6;
    public static V Stone(int i)=>new(Ridge.X(1,483)-6.3f+i*1.11f,0,483+(i%2==0?-.56f:.38f));
    public static float Size(int i)=>i==5?.84f:1.04f+.16f*(i%3);
    public static int Landing(int i)=>Fall+i*10;
    public static int Release(int i)=>Fall+252-i*14;
    public void BeforeJudge(Duel r){
        int age=scree.Age(tick);
        if(gallery.Age(tick)==Break)Spur.Set(true,true);
        foreach(var d in r.grid){
            if(d.Done)continue;
            var m=d.m;float z=m.pos.z;
            if(z>Spur.Nose&&z<Spur.Start+6&&Spur.Open&&!d.cut&&
                gallery.Age(tick)>=(d.id==0?Break:Break+32)){
                // Enter only from a reachable heading and with room for a
                // clean merge. A car already committed to the bend stays out.
                bool possible=z>=629 && m.pos.x<Spur.Centre(z)+6.2f;
                bool clear=true;
                foreach(var o in r.grid)if(o!=d&&o.cut&&Abs(o.m.pos.z-z)<6)clear=false;
                if(possible&&(clear||d.id==0)){d.cut=true;reactions[d.id]|=1;}
            }
            if(z<=Spur.Nose&&z>=Spur.Tail){
                d.cut=Spur.Open&&Spur.OnLine(m.pos);
                if(z<=602&&branches[d.id]==0)branches[d.id]=d.cut?1:2;
            }else if(z<Spur.Tail-8)d.cut=false;
            if(Abs(z-scree.z)>6||age<Fall||age>Fall+252)continue;
            for(int j=0;j<Stones;j++){
                if(age<Landing(j)||age>=Release(j))continue;
                V point=Stone(j),delta=m.pos-point;
                delta-=m.forward*Clamp(RoundToInt(V.Dot(delta,m.forward)/m.spec.reach),-1,1)*m.spec.reach;
                float dist=delta.magnitude,depth=m.spec.width+Size(j)-dist;
                if(depth<=0)continue;
                V n=dist>.01f?delta/dist:V.right;
                m.pos+=n*depth;
                float closing=Max(0,-V.Dot(n,m.vel));m.vel+=n*closing;
                if((scree.hit&(1<<d.id))==0){
                    scree.hit|=1<<d.id;
                    m.vel*=.76f;
                    burst=point;burstAt=tick;
                    if(d.id==0)self++;else hits++;
                }
            }
        }
    }
    public void AfterJudge(Duel r){
        var p=r.You;
        if(!p.Done&&p.cleanUntil<tick)charge=Min(2,charge+(p.slide-slide)/Unit);
        slide=p.slide;
        if(p.reason.Length>0)foreach(var o in r.grid)if(!o.Done)o.reason="Stopped";
    }
}
