using System;
using UnityEngine;
using static UnityEngine.Mathf;
class Bench{
 static void Main(){
  System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
  var w=new Valley();
  Console.WriteLine($"Weighbridge {2*Ridge.throat:F3}m");
  foreach(int s in new[]{-1,1}){
    float radius=500,lo=50,hi=0;
    for(int z=427;z<882;z++){
      float a=Ridge.X(s,z-1),b=Ridge.X(s,z),c=Ridge.X(s,z+1);
      radius=Min(radius,Pow(1+(c-a)*(c-a)/4,1.5f)/Max(.0001f,Abs(c+a-2*b)));
      lo=Min(lo,2*Ridge.Half(s,z));hi=Max(hi,2*Ridge.Half(s,z));
    }
    Console.WriteLine($"side {s} nominal {lo:F3}–{hi:F3} m min radius {radius:F2} m");
  }
  var keys=new System.Collections.Generic.HashSet<string>();
  foreach(var v in Vehicle.All){
    for(int id=0;id<3;id++)foreach(bool high in new[]{true,false})
      if(!keys.Add(Duel.Key(v,id,high)))throw new Exception("duel key overlap");
    foreach(int id in new[]{5,6,7,8,12,13,14,15})
      if(!keys.Add(Mastery.Key(id,v)))throw new Exception("mastery key overlap");
    float minGap=10; int probes=0;
    var check=new Motor{spec=v};
    foreach(int side in new[]{-1,1})for(int z=426;z<=882;z++){
      float x=Ridge.X(side,z),yaw=Atan((Ridge.X(side,z+1)-Ridge.X(side,z-1))*.5f)*Rad2Deg;
      foreach(int dir in new[]{0,180})foreach(int slip in new[]{-10,0,10}){
        check.Reset(new Vector3(x,0,z),yaw+dir+slip);
        w.Resolve(check);minGap=Min(minGap,check.near);probes++;
        if(check.near<.1f||!Valley.Paved(check.pos))throw new Exception("clearance "+v.id);
      }
    }
    foreach(int side in new[]{-1,1})foreach(int edge in new[]{-1,1})
      for(int z=430;z<880;z+=5){
        var a=Ridge.Edge(side,z,edge);
        var tangent=Ridge.Edge(side,z+1,edge)-Ridge.Edge(side,z-1,edge);
        var outside=Vector3.Cross(Vector3.up,tangent).normalized*edge;
        check.Reset(a-outside*(v.width-.12f),Atan2(tangent.x,tangent.z)*Rad2Deg);
        check.vel=outside*5;
        if(w.Resolve(check)<3)throw new Exception("rail "+z);
      }
    Console.WriteLine($"{v.id} {probes} centre probes both headings incl ±10°, min gap {minGap:F3}, 360 barrier contacts OK");
    var missed=new Mastery();
    missed.Begin(14,check);
    for(int i=0;i<13000&&!missed.finished;i++)missed.Step(check,false,0);
    if(!missed.failed||missed.sector!=0)throw new Exception("stationary qualification");
    var bad=new Duel();bad.Begin(check,0,true);
    check.pos=new Vector3(50,0,700);check.vel=Vector3.back*12;
    bad.You.Judge(10,0);
    if(bad.You.reason==""||bad.You.finish!=0)throw new Exception("gate skip");

    foreach(int mode in new[]{4,-4,14,15}){
      Motor m=new(){spec=v};var pilot=new RidgeCoach(Abs(mode),mode<0);var run=new Mastery();
      if(mode<10)m.Reset(new Vector3(-10,0,-17),0);else run.Begin(mode,m);
      float gap=10,peak=0,dist=0;int gravel=0,step=0;Vector3 at=default;
      while(step<48000&&(mode<10?!pilot.Done:!run.finished)){
         pilot.Input(m,out var t,out var g,out var b,out var hand);
         for(int j=0;j<3&&!run.finished;j++){
           step++;float hit=m.Step(1f/180,t,g,b,hand,w);
           if(mode>=10)run.Step(m,hand,hit);
           if(m.near<gap){gap=m.near;at=m.pos;}
           peak=Max(peak,hit);dist+=m.speed/180;if(m.gravel)gravel++;
         }
      }
      if(run.failed||step>=48000||peak>0||gravel>0||mode>=10&&run.sector!=5)throw new Exception("drive "+v.id);
      Console.WriteLine($"{v.id} {mode} {step/180f:F2}s {dist:F2}m gap {gap:F3} at {at.x:F1}/{at.z:F1} hit {peak:F2} gravel {gravel} s{run.sector} {run.total} {(run.failed||step>=48000||peak>0||gravel>0?"FAIL":"OK")}");
    }
    for(int i=0;i<3;i++){
     Duel r=new();r.Begin(new Motor{spec=v},i,true);
     Duel.Input cmd=default;
     while(!r.Complete){if(r.ticks>=0&&r.ticks%3==0)cmd=r.Pilot(r.You,2);r.Step(w,cmd);}
     foreach(var d in r.grid)if(d.finish<=0||d.gate!=10||d.slide<1)throw new Exception("race "+v.id);
     Console.Write($"{v.id} level{i}");
     foreach(var d in r.grid)Console.Write($" {d.name} {d.finish/180f:F2}s {d.Score}pt {d.slide:F1}m {d.hits}hits {d.reason}");
     Console.WriteLine();
    }
  }
  Console.WriteLine($"PASS {keys.Count} distinct keys, timeouts and skipped starts rejected for all profiles");
 }
}
