using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Both circuits are closed. Cars never materialise between frames.
public sealed class RoadTraffic
{
    const float dt=1f/180;
    public const int Seed=7301;
    public sealed class Lane
    {
        readonly List<V> path=new();
        readonly List<float> stations=new();
        public float length=>stations[stations.Count-1];
        void Add(V p)
        {
            float s=path.Count==0?0:length+V.Distance(path[path.Count-1],p);
            stations.Add(s);path.Add(p);
        }
        public Lane(bool hill)
        {
            if(!hill)
            {
                Add(new V(72,0,-32.1f));
                Add(new V(-72,0,-32.1f));
                Arc(new V(-72,0,-34.5f),V.forward,2.4f);
                Add(new V(72,0,-36.9f));
                Arc(new V(72,0,-34.5f),V.back,2.4f);
                return;
            }
            V Center(int z)=>new(Valley.Road(z),0,z);
            V Right(int z)=>new V(1,0,-1.166667f*Cos((z-30)/18f)).normalized;
            for(int z=44;z<=176;z++)Add(Center(z)+Right(z)*2.22f);
            Arc(Center(176),Right(176),2.22f);
            for(int z=175;z>=44;z--)Add(Center(z)-Right(z)*2.22f);
            Arc(Center(44),-Right(44),2.22f);
        }
        void Arc(V origin,V radial,float radius)
        {
            for(int i=1;i<=32;i++)Add(origin+Quaternion.Euler(0,-180f*i/32,0)*radial*radius);
        }
        public V At(float s)
        {
            s=Repeat(s,length);
            int i=0,k=path.Count-1;
            while(k>i+1){int mid=(k+i)/2;if(stations[mid]<s)i=mid;else k=mid;}
            return V.Lerp(path[i],path[k],InverseLerp(stations[i],stations[k],s));
        }
        public V Direction(float s)=>(At(s+.65f)-At(s-.65f)).normalized;
    }
    public sealed class Auto
    {
        public Lane lane;
        public float station,speed,cruise,target;
        public int stopLamp;
        public Vehicle model;
        public V pos,forward;
        public bool brake,signal,enabled,passed;
        public void Place(float s)
        {
            station=Repeat(s,lane.length);pos=lane.At(station);forward=lane.Direction(station);
        }
    }
    public readonly Lane river=new(false),hill=new(true);
    public readonly Auto[] cars=new Auto[8];
    public readonly Incidents damage=new();
    public bool active,challenge;
    public int ticks,passes,gate;
    public float metres,style,stuck;
    public bool finished,expired;
    public const int Limit=31;
    public static readonly float[] gates={48,22,-4,-30,-54,-66};
    public static readonly string[] labels={"Approach","Intake","Crossing","Weir","Quay","Finish"};
    public float left=>Max(0,Limit-ticks*dt);
    public int Score=>Max(0,RoundToInt(metres*3+style+passes*230+(finished?200+left*15:0))-damage.cost);
    public string Key(Vehicle v)=>"svit.traffic.v1."+Seed+"."+v.id;
    public RoadTraffic()
    {
        for(int i=0;i<cars.Length;i++)cars[i]=new Auto{lane=i<5?river:hill,model=i%2==0?Vehicle.Regent:Vehicle.Pico};
    }
    public void Begin(Motor m,bool trial)
    {
        active=true;challenge=trial;
        ticks=gate=passes=0;metres=style=stuck=0;expired=finished=false;
        damage.Reset();m.powerLoss=0;
        var rng=new System.Random(Seed);
        float[] stations={33,96,246,158,278,26,135,247};
        float[] speeds={4.25f,4.7f,6.1f,4.35f,4.4f,6,6.4f,6};
        for(int i=0;i<cars.Length;i++)
        {
            var a=cars[i];
            a.Place(stations[i]+(float)rng.NextDouble());
            a.enabled=trial||(a.pos-m.pos).sqrMagnitude>38*38;
            a.speed=a.cruise=speeds[i]+.16f*(float)rng.NextDouble();
            a.brake=a.signal=a.passed=false;
            a.stopLamp=0;
        }
    }
    // Check along the curve instead of projecting the tangent across the
    // opposite lane. A broadside vehicle can occupy a lane with just its nose.
    static float Obstacle(Auto a,Motor m)
    {
        V delta=m.pos-a.pos;
        if(delta.sqrMagnitude>26*26)return float.PositiveInfinity;
        float ahead=V.Dot(delta,a.forward);
        if(!a.signal && Abs(a.forward.x)>.999f && a.pos.z<0)
            return ahead>0 && Abs(V.Cross(delta,a.forward).y)<2.13f?ahead:float.PositiveInfinity;
        float radius=a.model.width+m.spec.width+.28f;
        for(int step=1;step<=8;step++)
        {
            float s=2*step;
            V d=m.pos-a.lane.At(a.station+s);
            float extension=Clamp(V.Dot(-d,m.forward),-m.spec.reach,m.spec.reach);
            if((d+m.forward*extension).sqrMagnitude<radius*radius)
                return s+Abs(extension);
        }
        return float.PositiveInfinity;
    }
    // Compute all following targets against the same snapshot.
    public void Advance(Motor m)
    {
        ticks++;
        foreach(var a in cars)
        {
            if(!a.enabled)continue;
            float s=a.station;
            a.signal=V.Dot(a.forward,a.lane.Direction(s+9))<.32f ||
                V.Dot(a.forward,a.lane.Direction(s-3))<.54f;
            float target=a.signal?2.1f:a.cruise;
            foreach(var b in cars)
            {
                if(b==a || !b.enabled || a.lane!=b.lane)continue;
                float gap=Repeat(b.station-s,a.lane.length);
                target=Min(target,Max(0,(gap-6.2f)*.65f));
            }
            float ahead=Obstacle(a,m);
            target=Min(target,Max(0,(ahead-5.8f)*.72f));
            a.target=target;
        }
        foreach(var a in cars)
        {
            if(!a.enabled)continue;
            bool slowing=a.target+.24f<a.speed || a.speed<.2f;
            // Keep the lamp on for a readable pulse even when following a queue.
            a.stopLamp=slowing?63:Max(0,a.stopLamp-1);
            a.brake=a.stopLamp>0;
            a.speed=MoveTowards(a.speed,a.target,dt*(slowing?6.8f:1.55f));
            a.Place(a.station+a.speed*dt);
        }
    }
    public float Resolve(Motor m)
    {
        float peak=0;
        for(int i=0;i<cars.Length;i++)
        {
            var a=cars[i];
            if(!a.enabled || (a.pos-m.pos).sqrMagnitude>64)continue;
            for(int j=-1;j<=1;j++)
            for(int k=-1;k<=1;k++)
            {
                V arm=m.forward*(j*m.spec.reach);
                V d=m.pos+arm-a.pos-a.forward*(k*a.model.reach);
                float r=d.magnitude,gap=r-m.spec.width-a.model.width;
                if(gap>.5f)continue;
                V n=r>.0001f?d/r:-a.forward;
                V relative=m.vel+m.right*(m.yaw*j*m.spec.reach)-a.forward*a.speed;
                damage.Touch(i,gap,m,n,arm,relative,true);
                if(gap>=0)continue;
                float closing=Max(0,-V.Dot(relative,n));
                m.pos-=gap*n;
                float torque=V.Cross(arm,n).y;
                float impulse=1.09f*closing/(1+torque*torque/m.spec.inertia);
                m.vel+=n*impulse;
                m.yaw=Clamp(m.yaw+torque*impulse/m.spec.inertia,-2.9f,2.9f);
                peak=Max(peak,closing);
            }
        }
        return peak;
    }
    public void Progress(Motor m,bool hand)
    {
        stuck=m.speed<.65f && (m.gas>.4f || damage.count>0)?stuck+dt:0;
        if(!challenge || finished || expired)return;
        if(ticks>=Limit*180){expired=true;return;}
        if(m.pos.z< -38.55f || m.pos.z> -30 || m.vel.x>=-1)return;
        float station=65-m.pos.x;
        float fresh=Clamp(station-metres,0,-m.vel.x*dt+.0001f);
        metres=Max(metres,station);
        if(!hand && !m.gravel)
            style+=fresh*23*Mastery.Angle(Abs(m.angle))*InverseLerp(4,11,-m.vel.x);
        var lead=cars[0];
        if(!lead.passed && lead.pos.x-m.pos.x>5 && lead.forward.x<-.95f && m.pos.z> -34.4f)
        {
            lead.passed=true;
            if(!damage.Touched(0))passes++;
        }
        if(m.pos.x<=gates[gate] && m.pos.x>gates[gate]-1.5f && ++gate==gates.Length)
            finished=true;
    }
}
