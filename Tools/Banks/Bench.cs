using System;
using UnityEngine;
using static UnityEngine.Mathf;
class Bench{
 static void Main(){
  System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
  var w=new Valley();
  Console.WriteLine($"underpass {2*Quays.narrow:F3} m");
  var keys=new System.Collections.Generic.HashSet<string>();
  int failures=0;
  foreach(var v in Vehicle.All){
    foreach(int id in new[]{5,6,7,8,12,13,14,15,17,18}){
      if(!keys.Add(Mastery.Key(id,v)))throw new Exception("duplicate record");
      if(!Quays.Event(id))continue;
      Motor idle=new(){spec=v};Mastery timeout=new();
      timeout.Begin(id,idle);
      for(int tick=0;tick<20000&&!timeout.finished;tick++)timeout.Step(idle,false,0);
      if(!timeout.failed||timeout.sector!=0||timeout.total!=0)throw new Exception("stationary qualification");
    }
    foreach(int mode in new[]{4,-4,40,-40,17,18}){
      Motor m=new(){spec=v};bool free=!Quays.Event(mode);
      var pilot=new QuayCoach(free?4:mode,mode<0,Abs(mode)==40);var run=new Mastery();
      if(free)m.Reset(new Vector3(-10,0,-17),28);else run.Begin(mode,m);
      float gap=10,peak=0,dist=0;int gravel=0,step=0;Vector3 at=default;
      while(step<34000&&(free?!pilot.Done:!run.finished)){
         pilot.Input(m,out var t,out var g,out var b,out var hand);
         for(int j=0;j<3&&!run.finished;j++){
           step++;float hit=m.Step(1f/180,t,g,b,hand,w);
           if(!free)run.Step(m,hand,hit);
           if(m.near<gap){gap=m.near;at=m.pos;}
           peak=Max(peak,hit);dist+=m.speed/180;if(m.gravel)gravel++;
         }
      }
      if(run.failed||step>=34000||peak>0||gravel>0||(!free&&(run.sector!=5||run.total<850)))failures++;
      Console.WriteLine($"{v.id} {mode} {step/180f:F2}s {dist:F2}m gap {gap:F3} at {at.x:F1}/{at.z:F1} hit {peak:F2} gravel {gravel} s{run.sector} {run.total} {(run.failed||step>=34000||peak>0||gravel>0?"FAIL":"OK")} end {m.pos.x:F2} {m.pos.z:F2}");
    }
  }
  Console.WriteLine($"{keys.Count} distinct records, 20 stationary DNFs, {failures} driving failures");
  if(failures!=0)Environment.Exit(1);
 }
}
