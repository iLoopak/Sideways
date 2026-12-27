using UnityEngine;
using static UnityEngine.Mathf;

// Distances from the centre of mass, metres. Lateral forces and yaw
// inertia are per kg. Engine and brake forces below are in newtons.
public sealed class Vehicle
{
    public readonly string id,name,body,style;
    public readonly float front,rear,mass,inertia,track,radius,width,reach;
    public readonly float gripF,gripR,spin,force,top,rack,steering,brake,hand,spring,gear,pitch;
    public readonly bool legacy;
    public string rim => legacy ? "Alloy" : body+"Rim";
    public float wheelbase => front+rear;
    public float thrust => force/mass;
    // A broad torque crest per ratio. Legacy tunes keep the original
    // continuous torque curve. Blend through each upshift without a step.
    public float Pull(float speed)
    {
        if(legacy)return thrust;
        float phase=Repeat(Max(0,speed)/gear,1);
        return thrust*(1-.055f*Cos(phase*2*PI));
    }
    public float CornerGrip => gripF+gripR;
    public float Agility => rack*steering*front*gripF/inertia;
    public float Stability => inertia*gripR*(1-spin)/rack;
    public float Difficulty => thrust*Agility*spin/gripR;
    public Vector3 Wheel(int n) => new((n%2==0?-1:1)*track,radius,legacy?(n<2?1.34f:-1.34f):(n<2?front:-rear));
    Vehicle(string key,string title,string model,string description,float kg,float yaw,float a,float b,float halfTrack,float tyre,float halfWidth,float end,
        float frontGrip,float rearGrip,float breakaway,float motor,float terminal,float response,float steer,float stopping,float parking,float suspension,float shift,float audio)
    {
        id=key;name=title;body=model;style=description;legacy=model=="Vela";
        mass=kg;inertia=yaw;front=a;rear=b;track=halfTrack;radius=tyre;width=halfWidth;reach=end;
        gripF=frontGrip;gripR=rearGrip;spin=breakaway;force=motor;top=terminal;rack=response;steering=steer;
        brake=stopping/kg;hand=parking/kg;spring=suspension;gear=shift;pitch=audio;
    }
    public static readonly Vehicle Standard=new("240","Vela 240","Vela","Balanced   /   Predictable catch",
        1200,1.62f,1.24f,1.44f,.878f,.35f,.93f,1.22f,6.6f,6,.715f,10320,39,1,1,14400,5400,8,10,1);
    public static readonly Vehicle RS=new("RS","Vela RS","Vela","Responsive   /   Loose under power",
        1200,1.62f,1.24f,1.44f,.878f,.35f,.93f,1.22f,6.6f,6,.78f,12000,39,1,1,14400,5400,8,10,1);
    public static readonly Vehicle Pico=new("pico","Pico 13","Pico","Agile   /   Catch it early",
        875,1.14f,1.08f,1.19f,.756f,.302f,.825f,1.01f,6.55f,5.92f,.733f,7350,35,1.34f,1.065f,11000,4200,10,8.3f,1.22f);
    public static readonly Vehicle Regent=new("regent","Regent 30","Regent","Stable   /   Set up the turn early",
        1610,2.01f,1.4f,1.56f,.868f,.352f,.946f,1.49f,6.76f,6.27f,.685f,12720,41,.85f,1,17800,6850,6.1f,11.1f,.77f);
    public static readonly Vehicle Strix=new("strix","Strix GT","Strix","Demanding   /   Meter the throttle",
        1340,1.77f,1.34f,1.38f,.932f,.366f,1,1.29f,7.05f,6.65f,.807f,15200,45,1.04f,.975f,17200,6240,11,12.4f,1.13f);
    public static readonly Vehicle Nami=new("nami","Nami S","Nami","Quick rotation   /   Catch on throttle",
        1135,1.51f,1.29f,1.20f,.851f,.349f,.957f,1.33f,6.83f,6.13f,.761f,10880,41,1.12f,1.035f,14000,4920,9.3f,9.4f,1.09f);
    public static readonly Vehicle Runa=new("runa","Runa 16","Runa","Short gears   /   Sharp turn-in",
        955,1.25f,1.25f,1.11f,.724f,.345f,.84f,1.075f,6.86f,6.29f,.753f,8270,34,1.19f,1.04f,12150,4780,8.9f,7.8f,1.26f);
    public static readonly Vehicle Flint=new("flint","Flint 8","Flint","Big torque   /   Ease off early",
        1510,1.96f,1.406f,1.332f,.87f,.366f,.986f,1.406f,6.42f,5.91f,.784f,15160,42,.91f,.975f,16400,6630,6.85f,12.5f,.69f);
    public static readonly Vehicle Dvor=new("dvor","Dvor 32","Dvor","Long slides   /   Gentle catch",
        1485,1.91f,1.46f,1.265f,.833f,.355f,.939f,1.376f,6.54f,6.43f,.701f,12360,39,.915f,1.018f,17200,6840,7.12f,10.8f,.86f);
    public static readonly Vehicle Vesper=new("vesper","Vesper R","Vesper","High grip   /   Commit at entry",
        1280,1.57f,1.21f,1.38f,.898f,.36f,1.006f,1.354f,7.12f,6.85f,.79f,13800,46,1.09f,.995f,16600,6370,11.4f,11.9f,1.17f);
    public static readonly Vehicle[] All={Standard,Pico,Regent,Strix,RS,Nami,Runa,Flint,Dvor,Vesper};
    public bool textured=>this==Nami||this==Runa||this==Flint||this==Dvor||this==Vesper;
    public static Vehicle Find(string key,bool unlocked=true)
    {
        foreach(var v in All) if(v.id==key && (v!=RS || unlocked))return v;
        return Standard;
    }
}
