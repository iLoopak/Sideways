using System;
using UnityEngine;
class Bench
{
    static void Main(){
        System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
        var world=new Valley();
        foreach(var v in Vehicle.All){
            var m=new Motor{spec=v};var pilot=new EstateCoach(false);var run=new Mastery();
            for(int z=215;z<=386;z++)foreach(int side in new[]{-1,1}){

                float x=Estate.Centre(side,z);
                for(int j=-3;j<=3;j++)foreach(int dir in new[]{0,180}){
                    m.Reset(new Vector3(x+j,0,z),dir);
                    if(!Valley.Paved(m.pos)||world.Resolve(m)>0||m.near<=0)throw new Exception($"join {v.id} {z} {j}");
                }
            }
            for(int i=0;i<=80;i++)foreach(int side in new[]{-1,1}){
                var p=Estate.Arc(i,24+side*3);
                m.Reset(p,-i*180f/80);
                if(!Valley.Paved(p)||world.Resolve(m)>0||m.near<=0)throw new Exception("arc");
            }
            foreach(int z in new[]{255,310,348,386})
            foreach(int side in new[]{-1,1}){
                float x=Estate.Edge(side,z,false);
                float yaw=MathF.Atan((Estate.Edge(side,z+1,false)-Estate.Edge(side,z-1,false))*.5f);
                m.Reset(new Vector3(x-side*.65f,0,z),yaw*57.29578f);
                m.vel=m.right*side*6;
                if(world.Resolve(m)<5||Math.Abs(m.pos.x-x)<v.width-.08f)throw new Exception("guard "+z);
            }
            run.Begin(13,m);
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
            if(peak>0||gravel>0||run.failed||run.sector!=5||run.total<700)throw new Exception(v.id);
            Console.WriteLine($"{v.id} 4816 probes + 162 arc + 8 guard hits OK, {run.elapsed:F2}s s{run.sector} {run.total} [{string.Join(",",run.splits)}] {string.Join(",",run.notes)} close {gap:F2} hit {peak:F3} gravel {gravel}");
        }
    }
}
