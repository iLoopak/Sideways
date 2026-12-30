using System;
using UnityEngine;
using static UnityEngine.Mathf;

// Linked against the real motors, pilots, solver, and judges. No Unity rendering.
class Bench {
    static void Require(bool good,string why){if(!good)throw new Exception(why);}

    static void Limits(Valley valley){
        var c=new Chain();var r=new Duel();var m=new Motor{spec=Vehicle.Standard};
        c.Begin(r,m);
        var lip=Spur.Lip(629);
        Require(Spur.Gap(lip).magnitude<.001f&&!c.Fire(),"closed gate");
        Vector3 Centre(int z)=>new Vector3(Spur.Centre(z),0,z);
        Require(!Valley.Paved(Centre(Spur.Joint)),"raised leaves must expose a gap");
        Require(Spur.Gap(Centre(Spur.Nose)).magnitude<.001f&&Spur.Gap(Centre(Spur.Foot)).magnitude<.001f,"both approaches blocked");
        var d=r.You;
        d.gate=7;
        d.low=d.lastZ=d.checkpoint=602.1f;
        m.pos=new Vector3(Spur.Centre(602),0,602);
        m.vel=Vector3.forward*-14;m.forward=-Vector3.forward;m.speed=14;
        d.Judge(1,0);
        Require(d.finish==0&&d.reason.StartsWith("Missed"),"unauthorized crossing");
        c.Begin(r,m);
        int station=c.gallery.z+c.gallery.early;
        m.pos=new Vector3(Ridge.X(1,station),0,station);
        m.vel=-Vector3.forward*14;m.speed=14;
        r.ticks=120;
        Require(!c.Fire(),"empty");
        c.charge=2;
        Require(c.Fire()&&c.charge==0&&!c.Fire(),"spend two");
        r.ticks+=Chain.Break-1;
        c.BeforeJudge(r);Require(!Spur.Open,"opened early");
        r.ticks++;c.BeforeJudge(r);
        Require(Spur.Open&&Spur.Gap(lip).magnitude>1.5f,"opening");
        for(int z=Spur.Foot;z<=Spur.Nose;z++)
            Require(Valley.Paved(Centre(z))&&Spur.Gap(Centre(z)).magnitude>3,"continuous deck "+z);
        Console.WriteLine("PASS unpaved channel, sealed approaches, continuous open deck");
        d=r.You;
        d.cut=true;d.gate=7;d.low=d.lastZ=d.checkpoint=606;
        m.angle=26;
        for(int i=1;i<=30;i++){
            float z=606-i*.075f;
            m.pos=new Vector3(Spur.Centre(z),0,z);
            d.Judge(++r.ticks,0);c.AfterJudge(r);
        }
        Require(c.charge>0,"fresh drift within gallery");
        float held=c.charge;
        for(int i=0;i<200;i++){
            m.pos.z=604+Sin(.15f*i)*.2f;
            d.Judge(++r.ticks,0);c.AfterJudge(r);
        }
        Require(c.charge==held,"backtrack farm");
        m.pos.z=500;c.charge=1;
        Require(!c.Fire(),"cooldown");
        r.ticks=c.ready;
        m.vel=Vector3.forward;Require(!c.Fire(),"wrong way");
        m.vel=-Vector3.forward;Require(c.Fire()&&c.charge==0,"spend one");
        r.ticks+=Chain.Fall;
        m.pos=Chain.Stone(0);
        c.BeforeJudge(r);c.BeforeJudge(r);
        Require(c.self==1&&c.hits==0,"single self hit");
        c.Reset();
        Require(!Spur.Active&&!Spur.Open&&r.course==null&&c.self==0&&c.charge==0,"reset");
        c.Begin(r,m);
        while(!r.Complete)r.Step(valley,default);
        Require(r.You.finish==0&&r.You.reason!=""&&c.charge==0,"idle DNF");
        c.Reset();
        Console.WriteLine("PASS closed gate, missed gate, break tick, open gate, gallery charge, backtrack, cooldown, wrong way, self-hit once, reset, stationary DNF");
    }
    static void Race(Valley w,Vehicle vehicle,int level,int pilot,int threshold){
        var c=new Chain{field=level};var r=new Duel();c.Begin(r,new Motor{spec=vehicle});
        Duel.Input cmd=default;string fire="";
        while(!r.Complete){
            if(r.ticks>=0&&r.ticks%3==0){
                cmd=r.Pilot(r.You,pilot);
                if(c.CanFire&&c.Distance<threshold){
                    fire+=" "+c.Next.z+"@"+RoundToInt(c.Distance);
                    c.Fire();Require(!c.Fire(),"double spend");
                }
            }
            r.Step(w,cmd);
            Require(c.charge>=0&&c.charge<=2,"charge bounds");
        }
        Console.Write($"{vehicle.id}/{level}/{pilot}/{threshold} #{c.Place(r.You)}");
        foreach(var d in r.grid)Console.Write($" {d.finish/180f:F1}s {d.slide:F1}m b{c.branches[d.id]} r{c.reactions[d.id]}{d.reason}");
        Console.WriteLine($" hit{c.hits} self{c.self} miss{c.Misses}"+fire);
        if(level==0&&pilot==2&&(threshold==0||threshold==20)){
            Require(r.You.finish>0&&r.You.gate==10,"fleet finish");
            Require(c.branches[0]==(threshold==0?2:1),"fleet branch");
            Require(c.shots==(threshold==0?0:2),"timed activation");
        }
        c.Reset();
    }
    static void Main(){
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        var w=new Valley();
        Limits(w);
        foreach(int level in new[]{0,1})
            foreach(int pilot in new[]{1,2})foreach(int threshold in new[]{0,26,19,14,7})
                Race(w,Vehicle.Standard,level,pilot,threshold);
        foreach(var v in Vehicle.All)
            foreach(int distance in new[]{0,20})Race(w,v,0,2,distance);
    }
}
