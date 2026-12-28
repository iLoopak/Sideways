using System;
using UnityEngine;
using V=UnityEngine.Vector3;

static class Bench
{
    static readonly Valley world=new();
    static void Check(bool success,string label)
    {
        if(!success)throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    static Duel Run(Vehicle model,int level,int skill,int delay=0,bool grip=false)
    {
        Duel race=new();
        race.Begin(new Motor{spec=model},level);
        Duel.Input cmd=default;
        while(!race.Complete)
        {
            if(race.ticks>=delay && race.ticks%3==0)
            {
                cmd=race.Pilot(race.You,skill);
                if(grip)
                {
                    var car=race.You.m;
                    float z=car.pos.z;
                    float slope=1.166667f*MathF.Cos((z-30)/18);
                    float look=Math.Clamp(car.speed*.61f,4.4f,9)/MathF.Sqrt(1+slope*slope);
                    float heading=MathF.Atan2(Duel.Line(z-look)+race.You.offset-car.pos.x,-look);
                    cmd.turn=Math.Clamp(Mathf.DeltaAngle(car.heading*Mathf.Rad2Deg,heading*Mathf.Rad2Deg)/27-.27f*car.yaw,-1,1);
                    float target=15.8f-MathF.Abs(Duel.Line(z))*.144f;
                    cmd.gas=Math.Clamp((target-car.speed)*.72f,0,1);
                    cmd.brake=Math.Clamp((car.speed-target-.5f)*.38f,0,1);
                    cmd.hand=false;
                }
            }
            race.Step(world,cmd);
        }
        return race;
    }
    static void Show(Duel r)
    {
        foreach(var d in r.grid)
            Console.WriteLine($"{Duel.levels[r.level]} {d.name} {d.m.spec.id} {d.finish/180f:F3}s {d.reason} {d.Score} pts {d.slide:F1}m slide {d.peak:F1}deg {d.clips} clips {d.links} links {d.hits} penalties {d.gate} gates");
    }
    static void Rules()
    {
        Duel race=new();
        void Reset()=>race.Begin(new Motor(),1);
        Reset();
        var a=race.You;var b=race.grid[1];var c=race.grid[2];
        a.bank=340;a.finish=4000;b.bank=214;b.finish=3500;c.bank=920;c.reason="Time";
        Check(race.At(1)==a && race.Place(c)==3,"slower qualifying style beats speed, high-style DNF excluded");
        b.bank=a.bank;
        Check(race.At(1)==b,"clock breaks equal style");
        b.finish=a.finish;
        Check(race.At(1)==a,"exact tie resolved by grid order");
        Reset();a=race.You;
        a.m.vel=V.back*10;a.m.pos=new V(0,0,115);a.Judge(1,0);
        Check(a.gate==0&&a.reason!="" && a.finish==0,"skipped gates");
        Reset();a=race.You;a.m.vel=V.back*12;a.m.speed=12;a.m.angle=30;
        for(int i=1;i<2000;i++){
            a.m.pos=new V(Duel.Line(194),0,194);
            a.Judge(i,0);
        }
        Check(a.Score==0&&a.finish==0&&a.reason=="Stalled","stationary drift");
        Reset();a=race.You;
        a.m.vel=V.back*12;a.m.speed=12;a.m.angle=31;
        for(int i=0;i<400;i++){
            float z=194-i*.04f;
            a.m.pos=new V(Duel.Line(z),0,z);a.Judge(i+1,0);
        }
        int earned=a.Score;
        for(int i=0;i<720;i++){
            float z=178.04f+MathF.Min(i,720-i)*.04f;
            a.m.pos=new V(Duel.Line(z),0,z);a.Judge(i+401,0);
        }
        Check(earned>0&&a.Score==earned&&a.gate==1,"reverse and repeat crossings cannot earn style or gates");
        Reset();a=race.You;b=race.grid[1];
        void Hit(float z){
            a.m.Reset(V.zero,0);b.m.Reset(V.forward*z,0);a.m.vel=V.forward*8;
            race.Contact(a,b);
        }
        for(int i=0;i<320;i++)Hit(3.8f);
        Check(a.hits==1&&b.hits==0&&a.m.vel.z<8&&b.m.vel.z>0,"one impulse penalty per sustained contact, struck car protected");
        for(int i=0;i<40;i++)Hit(10);
        Hit(3.8f);Check(a.hits==2,"rearmed after separation");
        Reset();Check(race.You.hits==0&&race.You.gate==0&&race.ticks==-540,"fresh grid");
        var late=Run(Vehicle.Standard,2,2,1180);
        Show(late);
        Check(late.You.finish==0 && late.You.Score>0 && late.deadline<5400 && late.Place(late.You)==3,"late style DNF on real clock");
    }
    static void Main()
    {
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        for(int i=0;i<3;i++)
        {
            var r=Run(Vehicle.Standard,i,2);
            Show(r);
            int finished=0,penalties=0,clips=0,links=0;
            float slide=0;
            foreach(var model in Vehicle.All)foreach(int skill in new[]{0,1,2})
            {
                var sim=Run(model,i,skill);
                for(int j=1;j<=2;j++){
                    var d=sim.grid[j];
                    if(d.finish!=0)finished++;
                    penalties+=d.hits;clips+=d.clips;links+=d.links;slide+=d.slide;
                }
            }
            int expected=Vehicle.All.Length*3*2;
            Check(finished==expected,"both rivals qualified for every fleet and skill combination");
            Console.WriteLine($"Field {i} finishes {finished}/{expected}, penalties {penalties}, clips {clips}, links {links}, mean slide {slide/expected:F2} m");
        }
        Rules();
        Duel reverse=new();
        reverse.Begin(new Motor(),1);
        var wrong=reverse.You;
        wrong.m.Reset(new V(Duel.Line(181),0,181.1f),0);
        wrong.lastZ=181.2f;
        wrong.m.pos.z=180.99f;
        wrong.m.vel=V.back*10;
        wrong.Judge(1,0);
        Check(wrong.reason!="" && wrong.finish==0,"reverse across timing beam");
        var neutral=new Motor{spec=Vehicle.Pico};
        var opponent=new Duel();opponent.Begin(new Motor(),1);
        var same=opponent.grid[1].m;
        neutral.Reset(same.pos,same.heading*Mathf.Rad2Deg);
        for(int i=0;i<180;i++){
            same.Step(1f/180,.08f,1,0,false,world);
            neutral.Step(1f/180,.08f,1,0,false,world);
        }
        Check((same.pos-neutral.pos).magnitude<.001f&&MathF.Abs(same.speed-neutral.speed)<.001f,"same Pico profile and input produce same acceleration and steering");
        var quick=Run(Vehicle.Standard,0,2,0,true);
        Show(quick);
        Check(quick.You.finish>0 && quick.You.finish<quick.grid[1].finish && quick.You.finish<quick.grid[2].finish && quick.Place(quick.You)>1,"first across the stripe loses on style");
        var repeat=Run(Vehicle.Standard,1,2);
        var second=Run(Vehicle.Standard,1,2);
        for(int j=0;j<3;j++)
            Check(repeat.grid[j].finish==second.grid[j].finish&&repeat.grid[j].bank==second.grid[j].bank&&repeat.grid[j].m.pos==second.grid[j].m.pos,"seeded finish "+j);
        int clean=0;
        foreach(int start in new[]{630,810,990,1170})foreach(int speed in new[]{8,9,10})
        {
        var pass=new Duel();pass.Begin(new Motor{spec=Vehicle.Strix},0);
        float lead=0;
        while(!pass.Complete)
        {
            var c=pass.Pilot(pass.You,2);
            if(pass.ticks<335)c.gas=1;
            if(pass.ticks>start){c.gas=pass.You.m.speed<speed?.5f:0;c.brake=pass.You.m.speed>speed+.5f?.65f:0;c.hand=false;}
            pass.Step(world,c);
            if(pass.ticks<start)lead=Math.Max(lead,pass.grid[2].m.pos.z-pass.You.m.pos.z);
        }
        bool clear=lead>3 && pass.grid[2].finish>0 && pass.You.finish>pass.grid[2].finish && pass.grid[2].hits==0 && pass.You.hits==0;
        if(clear)clean++;
        Console.WriteLine($"Lift at {start/180f:F1}s to {speed} m/s, lead {lead:F2} m along Z, player {pass.You.finish/180f:F2} vs Radek {pass.grid[2].finish/180f:F2} s, penalties {pass.You.hits}/{pass.grid[2].hits}, clean pass {clear}");
        }
        Check(clean>0,$"clean on-road overtakes {clean}/12");
    }
}
