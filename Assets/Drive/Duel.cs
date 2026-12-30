using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Summit road. World Z decreases throughout so each metre can pay only once.
public sealed class Duel
{
    public const int Hz=180, Limit=30*Hz, Window=7*Hz;
    // Fixed line-error phase. Every retry uses the same seed and no global RNG.
    const int LineSeed=4;
    public static readonly int[] marks={181,172,146,126,115,89,70,58,40,30};
    public static readonly string[] levels={"Club","Sport","Pro"};
    public static bool Apex(int gate)=>gate==1||gate==4||gate==7;
    public static float Line(float z)=>Valley.Road(z);
    public static float Target(int gate)=>Line(marks[gate])-(Apex(gate)?Sign(Line(marks[gate]))*1.6f:0);
    public bool ridge;
    public int Cap=>ridge?60*Hz:Limit;
    public int Mark(int gate)=>ridge?Ridge.marks[gate]:marks[gate];
    public static string Key(Vehicle v,int level,bool high=false)=>high?$"svit.duel.ridge.1.{v.id}.{level}":$"svit.duel.summit.1.{v.id}.{level}";
    public sealed class Driver
    {
        public readonly Motor m;
        public readonly int id;
        public readonly string name;
        public Driver(int index,Motor motor,string label){id=index;m=motor;name=label;}
        public bool high,cut;
        public int gate,finish,cost,clips,links,hits,stale,drifting,cleanUntil,flash;
        public string reason="",note="";
        public float bank,peak,low=194,lastZ=194,slide,offset;
        int hold,direction,lastSlide,lastDirection,wallClear;
        float previousAngle;public float checkpoint=194;
        bool wall;
        public int Score=>Max(0,RoundToInt(bank)-cost);
        public bool Done=>finish>0 || reason.Length!=0;
        public void Penalty(int ticks,float speed,string cause)
        {
            int amount=RoundToInt(18+Min(speed,12)*9);
            cost+=amount;hits++;cleanUntil=ticks+Hz;lastDirection=hold=0;
            Note(ticks,cause+"  −"+amount);
        }
        void Note(int ticks,string msg){note=msg;flash=ticks+Hz;}
        public void Judge(int ticks,float wallHit)
        {
            if(Done)return;
            if(m.near>.45f){if(++wallClear>=36)wall=false;}else wallClear=0;
            if(wallHit>.8f&&!wall){Penalty(ticks,wallHit,"RAIL");wall=true;}
            float z=m.pos.z,x=m.pos.x;
            float end=high?Ridge.Finish:30;
            float fresh=Max(0,low-Max(end,z));
            if(fresh>0)low=Max(end,z);
            if(low<=checkpoint-.5f){checkpoint=low;stale=0;}else stale++;
            if(stale>Hz*7){reason="Stalled";return;}
            float a=Abs(m.angle);
            float slope=cut&&z>Spur.End&&z<Spur.Start?(Spur.Centre(z+1)-Spur.Centre(z-1))*.5f:high?Ridge.Gradient(z):1.166667f*Cos((z-30)/18);
            float speed=-(m.vel.z+slope*m.vel.x)/Sqrt(1+slope*slope);
            bool inGallery=cut && Spur.Open && Spur.Alternate(m.pos);
            bool drift=fresh>0 && ticks>cleanUntil && a>=10 && a<=56 && m.speed>5 &&
                speed>m.speed*.63f && Abs(m.yaw)<2.7f && !m.gravel && (inGallery || (high?Abs(x-Ridge.X(1,z))<Ridge.Half(1,z)*Sqrt(1+slope*slope):Abs(x-Line(z))<5.4f));
            int sign=m.angle>0?1:-1;
            if(!drift || sign!=direction)hold=0;
            direction=sign;
            if(drift)hold++;
            bool controlled=hold>=16;
            if(controlled)
            {
                float smooth=1-.5f*Clamp01(Abs(m.angle-previousAngle));
                float quality=(1-Abs(a-32)/40)*smooth;
                float distance=fresh*Sqrt(1+slope*slope);
                bank+=distance*(5+14*quality)*(1+.4f*InverseLerp(6,16,speed));
                slide+=distance;drifting++;peak=Max(peak,a);
                if(lastDirection==-sign && ticks-lastSlide<Hz*8 && hold==16 && links<=gate/3)
                {bank+=65;links++;Note(ticks,"LINK  +65");}
                lastDirection=sign;lastSlide=ticks;
            }
            previousAngle=m.angle;
            int mark=(high?Ridge.marks:marks)[gate];
            if(lastZ>mark && z<=mark)
            {
                bool throughCut=high&&mark==602&&cut&&Spur.Open&&Spur.OnLine(m.pos);
                if(lastZ-z>.5f || !throughCut && (high?Abs(x-Ridge.X(1,mark))>Ridge.Half(1,mark)*Sqrt(1+slope*slope):Abs(x-Line(mark))>5.4f) || speed<=0 || V.Dot(m.vel,m.forward)<=0)
                {reason="Missed "+(gate+1);return;}
                if(controlled && Apex(gate) && Abs(x-(high?Ridge.X(1,mark)-Sign(Ridge.Wave(mark))*1.6f:Target(gate)))<3.2f)
                {bank+=90;clips++;Note(ticks,"APEX  +90");}
                if(++gate==marks.Length)finish=ticks;
            }
            lastZ=z;
        }
    }
    // A closed course can offer different lines and timed props. With no
    // course attached, both classic Duels use their original pilot and judge.
    public interface ICourse {
        bool Route(Driver d,ref float target,ref float pace);
        Input Runout(Driver d);
        void BeforeJudge(Duel race);
        void AfterJudge(Duel race);
    }
    public ICourse course;
    public Driver[] grid;
    public int ticks,deadline,level;
    readonly bool[] touching=new bool[9];
    readonly int[] clear=new int[9];
    public Driver You=>grid[0];
    public bool Complete=>You.Done && grid[1].Done && grid[2].Done;
    public static V PlayerGrid(bool high)=>high?new V(Ridge.X(1,Ridge.Grid),0,Ridge.Grid):new V(Line(194),0,194);
    public void Begin(Motor player,int difficulty,bool high=false)
    {
        course=null;ridge=high;ticks=-3*Hz;deadline=Cap;level=Clamp(difficulty,0,2);
        System.Array.Clear(touching,0,9);System.Array.Clear(clear,0,9);
        grid=new[]{new Driver(0,player,"YOU"),new Driver(1,new Motor{spec=Vehicle.Pico},"IVA"),new Driver(2,new Motor{spec=Vehicle.RS},"RADEK")};
        foreach(var d in grid)
        {
            d.offset=d.id==0?0:d.id==1?-3.42f:3.42f;
            if(ridge){
                d.high=true;d.low=d.lastZ=d.checkpoint=Ridge.Grid;
                d.m.Reset(PlayerGrid(true)+V.right*d.offset,180+Atan(Ridge.Gradient(Ridge.Grid))*Rad2Deg);
            }else d.m.Reset(PlayerGrid(false)+V.right*d.offset,180+Atan(1.166667f*Cos(164f/18))*Rad2Deg);
        }
    }
    public static bool Ahead(Driver a,Driver b)
    {
        if((a.reason=="")!=(b.reason==""))return b.reason!="";
        if(a.Score!=b.Score)return a.Score>b.Score;
        if(a.finish!=b.finish)return (a.finish==0?int.MaxValue:a.finish)<(b.finish==0?int.MaxValue:b.finish);
        return a.id<b.id;
    }
    public int Place(Driver d)
    {
        int n=1;
        foreach(var other in grid)if(Ahead(other,d))n++;
        return n;
    }
    public Driver At(int rank)=>Place(grid[0])==rank?grid[0]:Place(grid[1])==rank?grid[1]:grid[2];
    public struct Input {public float turn,gas,brake;public bool hand;}
    public Input Pilot(Driver d,int skill)
    {
        Motor m=d.m;
        if(d.id==1 && ticks<78)return default;
        float Road(float k)=>d.cut?Spur.Centre(k):ridge?Ridge.X(1,k):Line(k);
        float z=m.pos.z,side=m.pos.x-Road(z);
        float curve=ridge?Ridge.Wave(z):Line(z),slope=ridge?Ridge.Gradient(z):1.166667f*Cos((z-30)/18);
        float pace=10.1f+skill*.83f+(d.id==2?1.1f:0)+2.5f*(1-Abs(curve)/21);
        float target=(d.id==1?-1:1)*.52f+Sin(z*.16f+d.id*LineSeed)*(.57f-.17f*skill);
        bool boxed=false;
        if(z>(ridge?Ridge.Grid-10:184))target=d.offset;
        foreach(var o in grid)
        {
            if(o==d||o.Done)continue;
            float gap=z-o.m.pos.z;
            if(d.cut!=o.cut&&z<Spur.Nose&&z>Spur.Tail)continue;
            float lane=o.m.pos.x-Road(o.m.pos.z);
            if(gap< -5.7f || gap>12)continue;
            if(Abs(gap)<7 && o.m.speed<10.7f && Abs(lane-side)<3.9f)boxed=true;
            float pass=side>lane?1:-1;
            if(gap>6 && Abs(lane)>1.1f)pass=-Sign(lane);
            if(Abs(lane-side)>4.1f)continue;
            target=Clamp(pass>0?Max(target,lane+3.85f):Min(target,lane-3.85f),-3.55f,3.55f);
            // Outside car yields a little before the leader rotates across the apex.
            if(gap>2.25f && gap<6 && Abs(lane-side)<3.9f && curve*(side-lane)>0 && Abs(side)>2.35f &&
                Abs(curve)>16 && Abs(curve)<20.95f && curve*slope<0)
                pace=Min(pace,Clamp(o.m.speed-5.8f,7,8.85f));
            if(gap>1.6f && gap<7 && Abs(lane-side)<3.15f)
                pace=Min(pace,Max(2,o.m.speed+gap-5.8f));
        }
        if(ridge){
            float room=Min(Ridge.Half(1,z),Ridge.Half(1,z-12))-1.55f;
            target=Clamp(target,-room,room);
        }
        bool guided=course!=null && course.Route(d,ref target,ref pace);
        d.offset=MoveTowards(d.offset,target,.024f);
        float look=Clamp(m.speed*.61f,4.4f,9)/Sqrt(1+slope*slope);
        float aim=Atan2(Road(z-look)+d.offset-m.pos.x,-look)*Rad2Deg;
        float error=DeltaAngle(m.heading*Rad2Deg,aim);
        if(Abs(error)>51)pace=Min(6,pace);
        Input cmd=new(){turn=Clamp(error/27-.27f*m.yaw,-1,1),gas=Clamp01((pace-m.speed)*.72f),brake=Clamp01((m.speed-pace-.5f)*.38f)};
        if(!guided && !boxed && curve*slope<0 && Abs(curve)>18.2f && Abs(curve)<20.94f && m.speed>8 && pace>=9 && Abs(side)<4.4f)
        {
            cmd.turn=Sign(curve)*(.72f+skill*.09f);
            cmd.hand=Abs(curve)>20.42f-skill*.26f;
            cmd.gas=.72f;cmd.brake=0;
        }
        if(d.stale>Hz && (d.stale-Hz)%(Hz*2)<Hz){cmd.brake=1;cmd.gas=0;cmd.turn=-Sign(error);cmd.hand=false;}
        return cmd;
    }
    public void Contact(Driver a,Driver b)
    {
        int k=a.id*3+b.id;
        Motor u=a.m,v=b.m;
        float min=100;V axis=V.zero;
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
            V delta=u.pos+u.forward*(i*u.spec.reach)-v.pos-v.forward*(j*v.spec.reach);
            if(delta.sqrMagnitude<min){min=delta.sqrMagnitude;axis=delta;}
        }
        float gap=Sqrt(min)-u.spec.width-v.spec.width;
        if(gap>.5f){if(++clear[k]>=36)touching[k]=false;return;}
        clear[k]=0;if(gap>=0)return;
        V n=min<1e-8f?V.right:axis.normalized;
        float speed=Max(0,V.Dot(v.vel-u.vel,n));
        if(!a.Done && !b.Done && !touching[k] && speed>.55f){
            touching[k]=true;
            float blame=V.Dot(-n,u.vel)-V.Dot(n,v.vel);
            if(blame>=-.45f)a.Penalty(ticks,speed,"CONTACT");
            if(blame<=.45f)b.Penalty(ticks,speed,"CONTACT");
        }
        float share=v.spec.mass/(u.spec.mass+v.spec.mass);
        u.pos-=n*(gap*share);v.pos+=n*(gap*(1-share));
        u.vel+=n*(speed*1.1f*share);v.vel-=n*(speed*1.1f*(1-share));
    }
    readonly float[] impact=new float[3];
    readonly Input[] controls=new Input[3];
    public float Step(Valley valley,Input input)
    {
        if(++ticks<=0)return 0;
        // Past the timing line, brake into the run-off outside competition.
        foreach(var d in grid)if(d.finish>0 && d.m.vel.sqrMagnitude>.16f){
            if(course==null)d.m.Step(1f/Hz,0,0,.84f,false,valley);
            else{
                var rolling=course.Runout(d);
                d.m.Step(1f/Hz,rolling.turn,rolling.gas,rolling.brake,false,valley);
            }
        }
        controls[0]=input;
        for(int i=1;i<3;i++)if(!grid[i].Done)controls[i]=Pilot(grid[i],level);
        foreach(var d in grid)if(!d.Done)
        {
            var c=controls[d.id];
            impact[d.id]=d.m.Step(1f/Hz,c.turn,c.gas,c.brake,c.hand,valley);
        }
        for(int i=0;i<2;i++)for(int j=i+1;j<3;j++)
            if(!grid[i].Done&&!grid[j].Done || course!=null&&grid[i].finish>0&&grid[j].finish>0)
                Contact(grid[i],grid[j]);
        course?.BeforeJudge(this);
        foreach(var d in grid)if(!d.Done)
        {
            d.Judge(ticks,impact[d.id]);
            if(d.finish!=0)deadline=Min(deadline,ticks+Window);
            else if(ticks>=deadline && !d.Done)d.reason="Time";
        }
        course?.AfterJudge(this);
        return You.Done?0:impact[0];
    }
}
