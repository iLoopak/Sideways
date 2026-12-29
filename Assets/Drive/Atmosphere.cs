using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Version 1. One simulated second per minute of the valley day.
// This independent clock is suspended for every classic launch and drive-in.
public static class Atmosphere
{
    public const int Version=1,Day=1440*180;
    public const string Key="svit.sky.1",GuideKey="svit.coach.1";
    public static readonly string[] Names={"Living valley","Dry day","Amber river","After rain","Blue summit","Night rain","Morning mist"};
    public readonly struct State
    {
        public readonly float hour,night,gold,cloud,rain,wet,fog;
        public State(float h,float overcast=0,float shower=0,float surface=0,float mist=0){
            hour=h;cloud=overcast;rain=shower;wet=surface;fog=mist;
            float sun=Cos((h-12.5f)*PI/12);
            night=SmoothStep(0,1,InverseLerp(.16f,-.28f,sun));
            gold=(1-overcast*.82f)*(1-SmoothStep(0,1,Abs(sun-.12f)/.38f));
        }
        public string Weather=>rain>.16f?"RAIN":fog>.36f?"MIST":cloud>.44f?"OVERCAST":"CLEAR";
    }
    public static State Sample(int preset,long ticks,int seed=41){
        switch(preset){
            case 1:return new(14);
            case 2:return new(18);
            case 3:return new(15,.98f,0,.91f,.16f);
            case 4:return new(19.25f,.2f,0,.14f,.22f);
            case 5:return new(23,1,1,1,.29f);
            case 6:return new(7,.47f,0,.25f,1);
        }
        float h=Repeat(16+(ticks%Day)/10800f,24);
        float w=Repeat(h+(seed%17-7)*.25f,12);
        float Band(float start,float end,float fade)=>SmoothStep(0,1,Min((w-start)/fade,(end-w)/fade));
        return new(h,Band(6,11.87f,1.3f),Band(7.7f,10.26f,.76f),Band(7.7f,11.95f,1.26f),
            Max(Band(.12f,3.8f,1.4f),.31f*Band(7,11.2f,1.5f)));
    }
}

public partial class Drive
{
    int preset;
    long skyTicks,weatherTicks;
    bool coaching;
    volatile float rainVolume;
    Atmosphere.State sky;
    bool liveSky;
    MeshRenderer drops;
    static readonly Color legacySky=new(.79f,.89f,.91f);
    void ReadSky(){
        preset=PlayerPrefs.GetInt(Atmosphere.Key,0);
        if((uint)preset>=Atmosphere.Names.Length)preset=0;
        coaching=PlayerPrefs.GetInt(Atmosphere.GuideKey)==1;
        InitRain();
    }
    void ChangeSky(int step){
        int n=Atmosphere.Names.Length;
        preset=(preset+step+n)%n;
        if(preset!=0)weatherTicks=0;
        PlayerPrefs.SetInt(Atmosphere.Key,preset);PlayerPrefs.Save();
        if(page==Page.Drive || page==Page.Settings&&origin==Page.Pause)RunLight();
    }
    void RunLight(float brake=0){
        LightValley(trial.mode==4 || trial.shift.Private,brake,trial.shift.Private?trial.shift.Light:preset);
    }
    void LightValley(bool free,float brake=0,int lighting=-1){
        if(lighting<0)lighting=preset;
        bool active=free&&lighting!=1;
        if(!active&&!liveSky)return;
        liveSky=active;
        var sun=RenderSettings.sun;
        if(!active){
            sun.transform.rotation=Quaternion.Euler(32,-51,0);
            cam.backgroundColor=legacySky;
            Shader.SetGlobalVector("_SkyMix",Vector4.zero);
            Shader.SetGlobalVector("_Weather",Vector4.zero);
            drops.enabled=false;rainVolume=0;sky=default;
            return;
        }
        sky=Atmosphere.Sample(lighting,skyTicks);
        float azimuth=(sky.hour-14)*15;
        float elevation=Max(9,43*Cos((sky.hour-12.5f)*PI/12));
        sun.transform.rotation=Quaternion.Euler(elevation,-51+azimuth,0);
        var horizon=Color.Lerp(legacySky,new Color(.97f,.72f,.55f),sky.gold);
        horizon=Color.Lerp(horizon,new Color(.63f,.7f,.76f),sky.cloud*.85f);
        horizon=Color.Lerp(horizon,new Color(.12f,.20f,.34f),sky.night);
        cam.backgroundColor=Color.Lerp(horizon,new Color(.8f,.84f,.84f),sky.fog*(1-sky.night)*.65f);
        Shader.SetGlobalColor("_Horizon",cam.backgroundColor.linear);
        Shader.SetGlobalVector("_SkyMix",new Vector4(sky.night,sky.gold,sky.cloud,sky.fog));
        Shader.SetGlobalVector("_Weather",new Vector4(sky.wet,sky.rain,brake,1));
        Shader.SetGlobalFloat("_RainClock",((preset==0?skyTicks:weatherTicks)%Atmosphere.Day)/180f);
        rainVolume=sky.rain;
        drops.enabled=sky.rain>.01f;
        if(drops.enabled)drops.transform.position=root.position;
    }
    void InitRain(){
        var obj=new GameObject("Drizzle");
        drops=obj.AddComponent<MeshRenderer>();
        drops.sharedMaterial=new Material(Resources.Load<Shader>("Drizzle"));
        drops.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        drops.enabled=false;
        const int n=1800;
        var points=new V[n*4];var tris=new int[n*6];
        var random=new System.Random(1941);
        for(int i=0;i<n;i++){
            int a=4*i,t=6*i;
            V p=new((float)random.NextDouble()*52-26,(float)random.NextDouble()*18,(float)random.NextDouble()*48-24);
            for(int j=0;j<4;j++)points[a+j]=p;
            tris[t]=a;tris[t+1]=a+1;tris[t+2]=a+2;tris[t+3]=a;tris[t+4]=a+2;tris[t+5]=a+3;
        }
        var mesh=new Mesh{name="Rain field",vertices=points,triangles=tris};
        mesh.bounds=new Bounds(V.zero,V.one*70);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        mesh.UploadMeshData(true);
    }
}
