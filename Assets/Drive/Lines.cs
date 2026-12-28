using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// Coordinates are metres on the existing valley footprint. Each sector has
// one designated apex and a separate exit. Shared endpoints allow a flying handoff.
public sealed class Lines
{
    public readonly List<V> points = new();
    public readonly List<float> lengths = new();
    public readonly List<int> clips = new(), exits = new();
    public readonly List<string> names = new();
    public readonly List<int> direction = new();
    public readonly float heading;
    public readonly int id;
    public static int Slot(int id)=>Quays.Event(id)?id-9:id>=Ridge.Works?id-8:id==Estate.Id?5:id==Freight.Id?4:id-5;
    public float limit => id==Quays.Loop?106:id==Quays.Arcade?78:id>=Ridge.Works?72:id==Estate.Id?52:id==Freight.Id?48: id == 8 ? 165 : id == 7 ? 68 : 54;
    public Lines(int mode)
    {
        id = mode;
        if(Quays.Event(mode)){
            var course=mode==Quays.Loop?Quays.circuit:Quays.arcade;
            V tangent=course.axis[4]-course.axis[0];
            heading=Atan2(tangent.x,tangent.z)*Rad2Deg;
            int sector=0;
            for(int i=0;i<course.axis.Count;i++){
                V p=course.axis[i];
                if(i==course.clips[sector])Clip(course.names[sector],course.signs[sector],p.x,p.z);
                else if(i==course.exits[sector]){Exit(p.x,p.z);sector++;}
                else if(i%5==0)To(p.x,p.z);
            }
            return;
        }
        if(mode>=Ridge.Works){
            bool up=mode==Ridge.Works;
            int side=up?-1:1,step=-side,first=up?432:Ridge.Grid,last=up?855:Ridge.Finish;
            int[] apex=up?Ridge.west:Ridge.east;
            int sector=0;
            if(up){
                for(int k=332;k<386;k+=3)To(Estate.Centre(-1,k),k);
                for(int k=0;k<=16;k+=2){V p=Estate.Arc(k,24);To(-p.x,p.z);}
                To(-21,407);To(-24,415);To(-27,426);
                heading=Atan2(points[1].x-points[0].x,3)*Rad2Deg;
            }else heading=Atan2(Ridge.X(side,first+step)-Ridge.X(side,first),step)*Rad2Deg;
            for(int z=first;;z+=step){
                float x=Ridge.X(side,z);
                if(z==apex[sector])Clip((up?Ridge.pit:Ridge.hill)[sector],(up?x< -52:x<50)?-step:step,x,z);
                else if(z==last){Exit(x,z);break;}
                else if(sector<4&&z==apex[sector]+step*23){Exit(x,z);sector++;}
                else if((z-first)%4==0)To(x,z);
            }
            return;
        }
        if(mode==Estate.Id){
            V first=Estate.axis[0],d=Estate.axis[1]-first;
            heading=Atan2(d.x,d.z)*Rad2Deg;
            int sector=0;
            for(int i=0;i<Estate.axis.Count;i++){
                V p=Estate.axis[i];
                if(i==Estate.apex[sector])Clip(Estate.labels[sector],sector==0||sector==2||sector==3?1:-1,p.x,p.z);
                else if(sector<4&&i==Estate.apex[sector]+19){Exit(p.x,p.z);sector++;}
                else if(i==Estate.axis.Count-1)Exit(p.x,p.z);
                else if(i%5==0)To(p.x,p.z);
            }
            return;
        }
        if(mode==Freight.Id)
        {
            heading=-90;
            To(-71,10);
            int sector=0;
            for(int i=0;i<Freight.axis.Count;i++)
            {
                V p=Freight.axis[i];
                if(i==Freight.apex[sector])Clip(Freight.labels[sector],sector%2==0?1:-1,p.x,p.z);
                else if(sector<4 && i==Freight.exit[sector]){Exit(p.x,p.z);sector++;}
                else if(i%6==0||i==Freight.axis.Count-1)To(p.x,p.z);
            }
            Exit(-74,-14);
            return;
        }
        heading = mode == 6 ? 80 : mode == 7 ? 24 : 132;
        if (mode == 5 || mode == 8) Factory();
        if (mode == 6 || mode == 8) River();
        if (mode == 7 || mode == 8) Forest();
    }
    void To(float x,float z)
    {
        var p = new V(x,0,z);
        int n = points.Count;
        float d = n == 0 ? 0 : V.Distance(points[n-1],p);
        if(n > 0 && d < .1f) return;
        lengths.Add(n == 0 ? 0 : lengths[n-1]+d);
        points.Add(p);
    }
    void Road(int z) => To(Valley.Road(z),z);
    void Clip(string name,int sign,float x,float z)
    {
        To(x,z);
        names.Add(name);
        clips.Add(points.Count-1);
        direction.Add(sign);
    }
    void Exit(float x,float z)
    {
        To(x,z);
        exits.Add(points.Count-1);
    }
    void Factory()
    {
        Road(82); Road(73); Road(67);
        Clip("Mill approach",-1,21,60); Road(53); Road(44); Exit(9,38);
        To(0,30); To(-7,21); To(-9,13);
        Clip("Gate flick",1,-8,6); Exit(-2,0);
        To(3,-6); Clip("Loading hook",-1,6,-13); To(4,-20); Exit(-2,-22);
        To(-9,-19); To(-10,-12); To(-5,-5); To(3,0); To(17,0); To(30,0);
        To(40,2); To(49,9); Clip("Boiler entry",-1,61,11); Exit(70,4);
        To(71,-4); To(67,-11); To(58,-13); Clip("East carousel",-1,50,-8);
        To(48,0); Exit(54,10);
    }
    void River()
    {
        To(54,10); To(64,10); To(71,3); To(69,-6); To(61,-13); To(57,-21);
        Clip("Quay turn",-1,54,-31); Exit(42,-34);
        Clip("Intake",-1,30,-32); Exit(20,-33);
        Clip("Tailrace",1,11,-36); To(1,-36); Exit(-5,-34);
        Clip("Weir",-1,-11,-32); To(-20,-34); To(-29,-36); To(-42,-35);
        To(-51,-33); Exit(-57,-26);
        To(-57,-14); To(-60,-3); To(-61,5); To(-56,10); To(-50,11);
        Clip("West switch",-1,-43,7); To(-39,1); To(-31,-1); To(-20,0); To(-11,6); Exit(-8,20);
    }
    void Forest()
    {
        To(-8,20); Road(30); Road(41); Road(50); Clip("Beech rise",1,21,57);
        Road(65); Road(73); Exit(Valley.Road(84),84);
        Road(96); Road(106); Clip("Rock cutting",-1,-21,113);
        Road(121); Road(133); Exit(Valley.Road(143),143);
        Road(152); To(24,161); To(31,167); Clip("Timber landing",1,32,172);
        To(28,177); To(20,176); To(17,168); Exit(16,161);
        Road(153); Road(142); Road(131); Road(123); Clip("Stone wall",1,-21,116);
        Road(106); Road(97); Exit(Valley.Road(87),87);
        Road(76); Road(67); Clip("Last bend",-1,21,60);
        Road(50); Road(40); Exit(0,30);
    }
}
