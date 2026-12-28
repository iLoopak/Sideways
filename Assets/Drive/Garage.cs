using UnityEngine;

using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    const string CarKey="svit.vehicle";
    bool lineup;
    int slot;
    Transform studio,dial;
    readonly Transform[] exhibits=new Transform[Vehicle.All.Length];
    V savedEye;
    Quaternion savedRotation;
    float turntable;
    static Vehicle Restore(bool unlocked) => Vehicle.Find(PlayerPrefs.GetString(CarKey,"240"),unlocked);
    static void Release(Transform part)
    {
        if(!part)return;
        Destroy(part.GetComponent<MeshFilter>().sharedMesh);
        Destroy(part.gameObject);
    }
    static string RimAsset(Vehicle v,int[] kit=null)=>kit!=null&&kit[3]!=0?"Works"+v.id:v==Vehicle.RS?"VelaRSRim":v.rim;
    MeshBatch Model(Vehicle v,bool tyres,int[] build=null)
    {
        var b=new MeshBatch{surface=215};
        build??=LoadBuild(v);
        b.Load(v==Vehicle.RS?"VelaRS":v.body,V.zero,plain:build[5]!=0,dye:colors[build[4]]);
        b.Fittings(v,build);
        if(tyres)for(int i=0;i<4;i++) b.Load(RimAsset(v,build),v.Wheel(i));
        return b;
    }
    readonly System.Collections.Generic.Dictionary<Vehicle,Material> coats=new();
    Material Paint(Vehicle v)
    {
        if(!v.textured)return valley.solid;
        if(!coats.TryGetValue(v,out var mat)){
            mat=new Material(valley.solid){name=v.name+" / mapped paint"};
            mat.EnableKeyword("FLEET_PBR");
            mat.SetTexture("_Coat",Resources.Load<Texture2D>(v.body+"Coat"));
            mat.SetTexture("_Finish",Resources.Load<Texture2D>(v.body+"Finish"));
            mat.SetVector("_TintCoat",v==Vehicle.Nami?new Vector4(.34f,.85f,.85f,1):
                v==Vehicle.Dvor?new Vector4(1.38f,.57f,.69f,1):Vector4.one);
            coats.Add(v,mat);
        }
        return mat;
    }
    static readonly int[] colors={0,0xeee7d4,0x00bca3,0xffa525};
    static void FinishPaint(Transform model,Vehicle v,int[] build)
    {
        if(build[4]==0&&build[5]==0)return;
        var props=new MaterialPropertyBlock();
        int rgb=colors[build[4]];
        if(rgb!=0)props.SetColor("_TeamColor",new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f).linear);
        var fit=Mount.For(v);
        props.SetVector("_Vinyl",new Vector4(build[5],v.width,fit.start,fit.end));
        model.GetComponent<Renderer>().SetPropertyBlock(props);
    }
    void Body()
    {
        var v=car.spec;
        Release(shell);
        root.name=v.name;
        var kit=LoadBuild(v);
        shell=Model(v,false,kit).Bake(v.name,Paint(v));
        FinishPaint(shell,v,kit);
        shell.SetParent(root,false);
        for(int i=0;i<4;i++)
        {
            Release(wheels[i]);
            var rim=new MeshBatch{surface=215};
            rim.Load(RimAsset(v,kit),V.zero);
            wheels[i]=rim.Bake(RimAsset(v,kit),valley.solid);
            wheels[i].SetParent(root,false);
            wheels[i].localPosition=v.Wheel(i);
        }
        Release(ghost);
        ghost=null;
        wheel=0;
    }
    // The preview is isolated from world physics and restores the gameplay camera on exit.
    void Showroom()
    {
        if(studio)return;
        var b=new MeshBatch();
        b.Box(0x263645,new V(0,-.32f,0),92,.32f,92);
        for(int i=-12;i<=12;i++){
            b.Box(0x192832,new V(2*i,-.005f,0),.014f,.01f,42);
            b.Box(0x192832,new V(0,-.005f,2*i),50,.01f,.014f);
        }
        studio=b.Bake("Inspection floor",valley.solid,false);
        studio.position=new V(500,0,0);
        b=new MeshBatch();
        for(int i=0;i<100;i++)
        {
            V Point(int j,float r) => new(r*Cos(j*PI/50),.013f,r*Sin(j*PI/50));
            b.Segment(i%25<3?0x61eacd:0x516575,Point(i,3.04f),Point(i+1,3.04f),.034f);
            b.Segment(0x89a1aa,Point(i,3.16f),Point(i,i%5==0?3.31f:3.22f),.016f);
        }
        dial=b.Bake("Turntable index",valley.solid,false);
        dial.SetParent(studio,false);
        for(int i=0;i<exhibits.Length;i++)
        {
            var v=Vehicle.All[i];
            var kit=LoadBuild(v);
            exhibits[i]=Model(v,true,kit).Bake(v.name,Paint(v));
            FinishPaint(exhibits[i],v,kit);
            exhibits[i].SetParent(studio,false);
        }
    }
    void OpenGarage(int change)
    {
        Showroom();
        savedEye=cam.transform.position;
        savedRotation=cam.transform.rotation;
        lineup=false;turntable=0;
        slot=System.Array.IndexOf(Vehicle.All,car.spec);
        studio.gameObject.SetActive(true);
        Preview(change);
    }
    void Preview(int change)
    {
        dial.gameObject.SetActive(!lineup);
        int n=exhibits.Length;
        slot=(slot+change+n)%n;
        if(change!=0)turntable=0;
        turntable+=Time.unscaledDeltaTime*10;
        for(int i=0;i<n;i++)
        {
            var t=exhibits[i];
            t.gameObject.SetActive(lineup||i==slot);
            t.localPosition=new V(lineup?(i%5-2)*3.42f:0,.009f,lineup?(i<5?2.91f:-2.91f):0);
            t.localRotation=Quaternion.Euler(0,lineup?151:139+turntable,0);
        }
        cam.transform.rotation=Quaternion.Euler(lineup?48:working&&turntable>75?58:25,0,0);
        float distance=(lineup?25.9f:working?10.3f:9.35f)*Max(1,1.6f/cam.aspect);
        cam.transform.position=studio.position+new V(lineup?0:working?1.86f:2.08f,lineup?-.54f:.36f,0)-cam.transform.forward*distance;
    }
}
