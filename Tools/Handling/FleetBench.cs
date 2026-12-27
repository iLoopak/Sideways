using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static System.Math;
class FleetBench
{
    static void Check(bool b,string msg){if(!b)throw new Exception(msg);}
    public static void Run(Valley world)
    {
        const int hz=180;
        var seen=new HashSet<string>();
        Check(Vehicle.Find("invalid")==Vehicle.Standard && Vehicle.Find("RS",false)==Vehicle.Standard,"fallback");
        Console.WriteLine("model,0-60_kmh_s,60-0_m,reverse_kmh,init15_s,angle10s_deg,catch5_s,switch15_s,30min_km,peak_deg,links");
        using var log=File.CreateText("Evidence/Fleet/Inputs.csv");
        log.WriteLine("id,t,steer,speed,angle,yaw");
        foreach(var v in Vehicle.All)
        {
            Check(seen.Add(v.id)&&Vehicle.Find(v.id)==v && v.mass>=750 && v.mass<=2000 && v.inertia>1 && v.inertia<2.5 && v.wheelbase>2 && v.wheelbase<3.2 &&
                v.spin>0 && v.spin<.9 && v.gear>6 && v.spring>4 && v.brake>8 && v.hand>3 && v.thrust<13 && v.rack>.6 && v.rack<1.4 && v.gripF>5 && v.gripR>5,"spec "+v.id);
            Check(Abs(v.Wheel(0).z-v.Wheel(2).z-v.wheelbase)<.001 && v.track<v.width && v.width-v.track<.12 &&
                v.reach+v.width>Max(v.front,v.rear)+v.radius,"axles");
            Motor m=new(){spec=v};
            void Reset()=>m.Reset(Vector3.zero,0);
            void Step(float steer=0,float gas=1,float brake=0,bool hand=false)=>m.Step(1f/hz,steer,gas,brake,hand,world);
            Reset();int i=0;
            while(m.speed<60/3.6 && i++<hz*8)Step();
            double accel=i/(double)hz;
            Reset();m.vel=m.forward*(60/3.6f);
            for(i=0;i<hz*5 && m.vel.z>0;i++)Step(0,0,1);
            float stop=m.pos.z;
            for(i=0;i<hz*3;i++)Step(0,0,1);
            float reverse=-m.vel.z*3.6f;
            Check(accel<6 && stop>5 && stop<25 && reverse>12,"straight");
            double init=0,catchTime=0,transition=0;
            float drift=0;
            for(int run=0;run<3;run++)
            {
                Reset();
                for(i=0;i<hz*10;i++)
                {
                    float t=i/(float)hz;
                    float turn=t<1.4f?0:1;
                    if(run==1 && t>=3)turn=t<3.45f?-.7f:0;
                    if(run==2 && t>=3)turn=-1;
                    Step(turn);
                    if(run==2 && i%6==0)log.WriteLine($"{v.id},{t:F3},{turn},{m.speed:F3},{m.angle:F3},{m.yaw:F3}");
                    if(t>1.4 && init==0 && m.angle< -15)init=t-1.4;
                    if(run==1 && t>=3 && Abs(m.angle)<5 && catchTime==0)catchTime=t-3;
                    if(run==2 && t>=3 && m.angle>15 && transition==0)transition=t-3;
                }
                if(run==0)drift=Abs(m.angle);
                if(run==1)Check(Abs(m.angle)<1,"catch");
            }
            Reset();float travel=0,peak=0;int last=0,links=0;
            for(i=0;i<1800*hz;i++)
            {
                float t=i/(float)hz;
                Step((float)Sin(t*1.12)*(t%24<18?1:.15f),t%24<14?1:.65f,0,t%37<.19f);
                Check(float.IsFinite(m.speed+m.angle+m.yaw) && m.speed<40,"stability");
                peak=Max(peak,Abs(m.angle));travel+=m.speed/hz;
                if(Abs(m.angle)>15 && Abs(m.angle)<65 && m.speed>5)
                {
                    if(last!=0 && last!=Sign(m.angle))links++;
                    last=Sign(m.angle);
                }
            }
            Console.WriteLine($"{v.name},{accel:F3},{stop:F2},{reverse:F1},{init:F3},{drift:F2},{catchTime:F3},{transition:F3},{travel/1000:F2},{peak:F2},{links}");
            Check(peak<85 && links>100 && init>0 && drift>20 && drift<58 && transition>0 && catchTime>0 && catchTime<1.6,"drift "+v.id);
        }
    }
}
