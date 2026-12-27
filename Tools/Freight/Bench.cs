using System;
using UnityEngine;
class Bench
{
    static void Main(){
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        var world=new Valley();
        float length=0;
        var axis=Freight.axis;
        for(int i=1;i<axis.Count;i++){
            length+=Vector3.Distance(axis[i-1],axis[i]);
            for(int j=-6;j<=6;j++)
                for(int k=0;k<4;k++){
                    var p=Vector3.Lerp(Freight.At(i-1,j),Freight.At(i,j),k*.25f);
                    if(!Valley.Paved(p)||Valley.Height(p.z)!=0)throw new Exception($"strip {i} {j} {k}");
                }
        }
        Console.WriteLine($"{length:F2} m between gates, {(axis.Count-1)*52} pavement samples");
        foreach(var v in Vehicle.All){
            var m=new Motor{spec=v};var pilot=new Coach(false);var run=new Mastery();
            foreach(int z in new[]{10,-14})
                foreach(int dir in new[]{-1,1}){
                    for(int i=-40;i<=40;i++)for(int j=-5;j<=5;j++){
                        m.Reset(new Vector3(-81+i*.1f,0,z+j),90*dir);
                        if(world.Resolve(m)>0||m.near<=0||!Valley.Paved(m.pos))throw new Exception("seam");
                    }
                    m.Reset(new Vector3(-84,0,z+dir*6.6f),90);
                    m.vel=Vector3.forward*dir*7;
                    if(world.Resolve(m)<6.99f||Math.Abs(m.pos.z-z)>6.2f)throw new Exception("guard");
                }
            run.Begin(12,m);
            float peak=0,gap=10;int gravel=0;
            while(!run.finished){
                pilot.Input(m,out var turn,out var gas,out var brake,out var hand);
                for(int j=0;j<3&&!run.finished;j++){
                    float h=m.Step(1f/180,turn,gas,brake,hand,world);
                    run.Step(m,hand,h);
                    gap=Math.Min(gap,m.near);peak=Math.Max(peak,h);
                    if(m.gravel)gravel++;
                }
            }
            if(peak>0||gravel>0||run.failed||run.sector!=5||run.total<550)throw new Exception(v.id);
            Console.WriteLine($"{v.id} 3564 seam probes + 4 guard hits OK, {run.elapsed:F2}s s{run.sector} {run.total} [{string.Join(",",run.splits)}] {string.Join(",",run.notes)} close {gap:F2} hit {peak:F3} gravel {gravel}");
        }
    }
}
