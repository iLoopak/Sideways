using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    const string CarKey="svit.vehicle";
    bool garage,lineup;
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
    static MeshBatch Model(Vehicle v,bool tyres)
    {
        var b=new MeshBatch{surface=215};
        b.Load(v.body,V.zero,v==Vehicle.RS);
        if(tyres)for(int i=0;i<4;i++) b.Load(v.rim,v.Wheel(i));
        return b;
    }
    void Body()
    {
        var v=car.spec;
        Release(shell);
        root.name=v.name;
        shell=Model(v,false).Bake(v.name,valley.solid);
        shell.SetParent(root,false);
        for(int i=0;i<4;i++)
        {
            Release(wheels[i]);
            var rim=new MeshBatch{surface=215};
            rim.Load(v.rim,V.zero);
            wheels[i]=rim.Bake(v.rim,valley.solid);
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
            exhibits[i]=Model(v,true).Bake(v.name,valley.solid);
            exhibits[i].SetParent(studio,false);
        }
    }
    void OpenGarage(int change)
    {
        Showroom();
        savedEye=cam.transform.position;
        savedRotation=cam.transform.rotation;
        garage=true;lineup=false;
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
            t.localPosition=new V(lineup?(i-(n-1)*.5f)*3.42f:0,.009f,0);
            t.localRotation=Quaternion.Euler(0,lineup?151:139+turntable,0);
        }
        cam.transform.rotation=Quaternion.Euler(lineup?43:25,0,0);
        float distance=(lineup?19.5f:9.65f)*Max(1,1.6f/cam.aspect);
        cam.transform.position=studio.position+new V(lineup?0:1.71f,.52f,0)-cam.transform.forward*distance;
    }
    void GarageKeys(Keyboard k,Gamepad g)
    {
        bool KeyDown(Key key)=>k!=null && k[key].wasPressedThisFrame;
        bool cancel=KeyDown(Key.Escape)||g?.buttonEast.wasPressedThisFrame==true||g?.startButton.wasPressedThisFrame==true;
        bool ok=KeyDown(Key.Enter)||g?.buttonSouth.wasPressedThisFrame==true;
        if(KeyDown(Key.UpArrow)||KeyDown(Key.DownArrow)||g?.dpad.up.wasPressedThisFrame==true||g?.dpad.down.wasPressedThisFrame==true)lineup=!lineup;
        Preview(KeyDown(Key.LeftArrow)||g?.dpad.left.wasPressedThisFrame==true?-1:KeyDown(Key.RightArrow)||g?.dpad.right.wasPressedThisFrame==true?1:0);
        var chosen=Vehicle.All[slot];
        if(!cancel && (!ok || (chosen==Vehicle.RS&&!trial.Open(3))))return;
        garage=false;
        studio.gameObject.SetActive(false);
        cam.transform.SetPositionAndRotation(savedEye,savedRotation);
        if(cancel)return;
        if(chosen!=car.spec)
        {
            car.spec=chosen;
            Body();
            PlayerPrefs.SetString(CarKey,chosen.id);
            PlayerPrefs.Save();
            Restart(trial.mode);
            Pose(0);
        }
        else pause=false;
        AudioListener.pause=trial.results;
    }
    void GarageHud()
    {
        var v=Vehicle.All[slot];
        bool locked=v==Vehicle.RS&&!trial.Open(3);
        RectFill(0,0,1280,92,dark);
        Text(50,22,"/ / /    S I D E W A Y S     +     SVIT WORKS",16,mint);
        Text(50,50,lineup?"FLEET    /    ALL MODELS":"PIT LANE    /    VEHICLE SELECTION",14,paper);
        Text(808,32,pad?"D-pad up    /    Switch view":"Up arrow    /    Switch view",16,paper,414,TextAnchor.MiddleRight);
        if(!lineup)
        {
            float y=H*.5f-210;
            RectFill(827,y,398,417,dark);
            RectFill(827,y,398,4,mint);
            Text(853,y+22,$"{slot+1:00}   /   05      "+(locked?"LOCKED":v==car.spec?"CURRENT":"AVAILABLE"),14,amber);
            Text(853,y+46,v.name.ToUpper(),34,paper);
            Text(853,y+105,v.style,16,mint);
            Text(853,y+139,$"{v.mass:0} kg     /     {v.wheelbase:F2} m wheelbase",15,paper);
            void Stat(int n,string label,float raw)
            {
                float sy=y+190+n*40;
                Text(853,sy,label,15,paper);
                for(int i=0;i<10;i++)RectFill(993+i*20,sy+6,16,10,i<Clamp(RoundToInt(raw),1,10)?(n==4?amber:mint):new Color(.25f,.31f,.37f));
            }
            Stat(0,"Acceleration",(v.thrust-5)*1.5f);
            Stat(1,"Grip",(v.CornerGrip-11)*3.5f);
            Stat(2,"Agility",v.Agility*1.35f);
            Stat(3,"Slide stability",v.Stability*2);
            Stat(4,"Difficulty",v.Difficulty*1.25f);
        }
        for(int i=0;i<exhibits.Length;i++)
        {
            float x=47+238*i;
            RectFill(x,H-126,232,51,i==slot?mint:dark);
            Text(x,H-115,Vehicle.All[i].name,18,i==slot?dark:paper,232,TextAnchor.MiddleCenter);
        }
        Center(H-55,locked?"Earn bronze in Orbit, Switchback or Clipping point to unlock RS":pad?
            "D-pad   Browse      A   Confirm      B   Back":"Left / Right   Browse      Enter   Confirm      Esc   Back",16,locked?amber:paper);
    }
}
