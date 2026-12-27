using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// West siding. Both ends are perpendicular to the old apron edge at x=-81.
// One set of sampled edges drives paving, drain channels and the three-disc solver.
public static class Freight
{
    public const float Width=7;
    public const int Id=12;
    public static readonly List<V> axis=new(),left=new(),right=new();
    public static readonly int[] apex=new int[5],exit=new int[5];
    public static readonly string[] labels={"Signal cabin","Sorting fan","Water crane","Long shed","Home signal"};
    static readonly List<int>[] bins=new List<int>[49];
    static int Bin(float x)=>Clamp((int)((-x-70)/4),0,bins.Length-1);
    static Freight()
    {
        axis.Add(new V(-81,0,10));
        void Ease(float x,float z,int steps)
        {
            V a=axis[axis.Count-1];
            for(int i=1;i<=steps;i++){
                float t=i/(float)steps;
                axis.Add(new V(Lerp(a.x,x,t),0,Lerp(a.z,z,.5f-.5f*Cos(PI*t))));
            }
        }
        Ease(-94,10,13);
        Ease(-130,18,36);apex[0]=axis.Count-1;
        Ease(-171,5,44);apex[1]=axis.Count-1;
        Ease(-215,16,46);
        for(int i=1;i<=60;i++){
            float a=PI*i/60;
            axis.Add(new V(-215-18*Sin(a),0,-2+18*Cos(a)));
        }
        apex[2]=axis.Count-31;
        Ease(-185,-22,30);
        Ease(-146,-11,42);apex[3]=axis.Count-1;
        Ease(-108,-19,40);apex[4]=axis.Count-1;
        Ease(-86,-14,24);Ease(-81,-14,5);
        for(int i=0;i<5;i++)exit[i]=apex[i]+(i==2?35:18);
        for(int i=0;i<bins.Length;i++)bins[i]=new List<int>();
        for(int i=0;i<axis.Count;i++){
            V side=Side(i);
            left.Add(axis[i]-side*Width);
            right.Add(axis[i]+side*Width);
            if(i==0)continue;
            for(int j=Bin(axis[i].x+13);j<=Bin(axis[i].x-13);j++)bins[j].Add(i);
        }
    }
    public static V Side(int i)=>V.Cross(V.up,axis[Min(axis.Count-1,i+1)]-axis[Max(0,i-1)]).normalized;
    public static V At(int i,float across,float height=0)=>axis[i]+Side(i)*across+V.up*height;
    static V From(V p,V a,V b)
    {
        V line=b-a;
        return p-a-line*Clamp01(V.Dot(p-a,line)/line.sqrMagnitude);
    }
    public static bool Paved(V p)
    {
        p.y=0;
        foreach(int i in bins[Bin(p.x)])
        {
            // Allow roundoff on shared cross sections (signed area in square metres).
            if(Abs(axis[i].z-p.z)>9)continue;
            if(V.Cross(right[i-1]-left[i-1],p-left[i-1]).y<=.0001f &&
               V.Cross(right[i]-right[i-1],p-right[i-1]).y<=.0001f &&
               V.Cross(left[i]-right[i],p-right[i]).y<=.0001f &&
               V.Cross(left[i-1]-left[i],p-left[i]).y<=.0001f)return true;
        }
        return false;
    }
    public static V Barrier(V p)
    {
        // Keep all solid parts of the old west edge including the gate ends.
        float z=Clamp(p.z,-38,30);
        if(Abs(z-10)<Width)z=z<10?3:17;
        if(Abs(z+14)<Width)z=z< -14?-21:-7;
        V best=p-new V(-81,0,z);
        float sq=best.sqrMagnitude;
        foreach(int i in bins[Bin(p.x)]){
            if(Abs(p.z-axis[i].z)>12)continue;
            V d=From(p,left[i-1],left[i]);
            if(d.sqrMagnitude<sq){best=d;sq=d.sqrMagnitude;}
            d=From(p,right[i-1],right[i]);
            if(d.sqrMagnitude<sq){best=d;sq=d.sqrMagnitude;}
        }
        return best;
    }
}
