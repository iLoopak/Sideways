using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    Texture2D chart;
    RoadGuide guide;
    readonly V[] locations=new V[entries.Length];
    readonly bool[] accessible=new bool[entries.Length];
    readonly Vector2[] symbols=new Vector2[entries.Length];
    readonly bool[] visiblePin=new bool[entries.Length];
    static readonly string[] filters={"All events","Mastery","Timed","Rivals","School","Traffic","Career"};
    int filter,waypoint=-1,marker,near=-1;
    float atlasZoom=2.15f;
    Vector2 center;
    bool dragging,gridOverlay,gridFromMap,mapFromPause;
    Rect chartBox=>new(42,160,793,H-281);
    V lastStop;
    float lastYaw;
    long savedClock;
    int savedSky,roam=-1;
    const int FreeAction=-6;
    static int Kind(int id)=>id switch{9=>4,10=>5,11 or Ridge.Race or Chain.Id=>3,<4=>2,_=>1};
    readonly string[] badges=new string[entries.Length];
    readonly string[] lockedBadges=new string[entries.Length];
    static readonly string[] prefix={"","M","T","R","S","X"};
    int localCount;
    bool Contact(int id)=>!chapter.Won && chapter.Stage switch {
        1=>id==FirstShift.Factory,2=>id==Freight.Id||id==Quays.Loop,_=>id==FirstShift.Summit};
    bool Matches(int i)=>entries[i].id!=4&&(filter==0||filter==Kind(entries[i].id)||filter==6&&Contact(entries[i].id));
    void InitRoads(){
        LoadControls();
        chart=valley.Chart(out guide);
        int[] sequence=new int[prefix.Length];
        for(int i=0;i<entries.Length;i++){
            int id=entries[i].id;
            if(id==4)continue;
            int kind=Kind(id);
            badges[i]=prefix[kind]+(++sequence[kind]);
            lockedBadges[i]="×"+badges[i];
            if(kind==1){
                var path=diagrams[Lines.Slot(id)]??=new Lines(id);
                locations[i]=path.points[0];
            }else if(Ridge.Rival(id))locations[i]=Duel.PlayerGrid(id!=11);
            else locations[i]=Trials.StartPoint(id);
        }
        RefreshLocks();
    }
    void RefreshLocks(){
        for(int i=0;i<entries.Length;i++)accessible[i]=trial.Open(entries[i].id);
    }
    void SaveStop(){
        if(trial.mode!=4)return;
        roam=CurrentEntry();lastStop=car.pos;lastYaw=car.heading*Rad2Deg;
        savedSky=preset;savedClock=weatherTicks;
    }
    void ReturnToRoad(int variant=-1){
        bool resume=roam>=0;
        if(trial.shift.Active)ReadScores(car.spec);
        int choice=variant>=0?variant:resume?roam:0;
        gridOverlay=false;
        selected=choice;
        trial.continuous=choice==1;trial.openRoad=choice==2;
        cam.transform.rotation=Quaternion.Euler(53,-22,0);
        Restart(4);
        if(resume){
            car.Reset(lastStop,lastYaw);
            if(savedSky==preset)weatherTicks=savedClock;
            // Traffic is seeded only after restoring position. Begin excludes
            // cars within 38 metres and reintroduces them beyond view.
            if(trial.openRoad){trial.street.Begin(car,false);StreetFrame();}
        }
        roam=-1;
        RefreshLocks();near=Nearby();Pose(0);RunLight();targets.Clear();
    }
    int Nearby(){
        localCount=0;
        if(trial.mode!=4||trial.continuous)return -1;
        float best=8*8;
        int nearest=-1;
        for(int i=0;i<entries.Length;i++){
            if(entries[i].id==4)continue;
            float sq=(locations[i]-car.pos).sqrMagnitude;
            if(sq>64)continue;
            localCount++;
            if(i==waypoint){nearest=i;best=-1;continue;}
            if(sq<best || sq==best && nearest>=0 && !accessible[nearest] && accessible[i]){
                best=sq;nearest=i;
            }
        }
        return nearest;
    }
    void AtStart(){
        int i=Nearby();
        if(i<0||car.speed>.6f)return;
        if(!trial.Open(entries[i].id)||localCount>1&&i!=waypoint){OpenMap(i);return;}
        marker=i;OpenGrid(false);
    }
    void OpenGrid(bool map){
        if(!trial.Open(entries[marker].id))return;
        if(!map&&(Nearby()!=marker||car.speed>.6f))return;
        selected=marker;gridOverlay=true;gridFromMap=map;
        Show(Page.Grid);
    }
    void OpenMap(int at=-1){
        if(trial.mode!=4)return;
        mapFromPause=page==Page.Pause;
        filter=0;
        marker=at>=0?at:waypoint>=0?waypoint:NearSelection();
        RefreshLocks();
        center=RoadChart.Point(car.pos);
        if(waypoint>=0&&at<0)FrameSelection();else ClampMap();
        Show(Page.Map);
    }
    int NearSelection(){
        float best=float.MaxValue;int choice=0;
        for(int i=0;i<entries.Length;i++){
            if(!Matches(i))continue;
            float d=(locations[i]-car.pos).sqrMagnitude;
            if(d<best){best=d;choice=i;}
        }
        return choice;
    }
    void FrameSelection(){
        Vector2 p=RoadChart.Point(locations[marker]);
        var delta=(p-center)*atlasZoom;
        if(Abs(delta.x)>chartBox.width*.39f||Abs(delta.y)>chartBox.height*.37f)center=p;
        ClampMap();
    }
    void ClampMap(){
        float halfW=chartBox.width/(atlasZoom*2),halfH=chartBox.height/(atlasZoom*2);
        // Keep some land in view even with the card at either extreme.
        center.x=Clamp(center.x,Min(140,-241+halfW*.60f),Max(140,550-halfW*.60f));
        center.y=Clamp(center.y,Min(385,-156+halfH*.55f),Max(385,936-halfH*.55f));
    }
    void Browse(int direction){
        for(int j=0;j<entries.Length;j++){
            marker=(marker+direction+entries.Length)%entries.Length;
            if(Matches(marker))break;
        }
        FrameSelection();
    }
    void Filter(int n){
        filter=n;
        if(!Matches(marker))marker=NearSelection();
        FrameSelection();
    }
    void ChangeScale(float multiplier,Vector2 pivot){
        float next=Clamp(atlasZoom,(chartBox.height-16)/1100f,9);
        if(multiplier==0){center=new Vector2(151,389);atlasZoom=(chartBox.height-16)/1100f;return;}
        atlasZoom=Clamp(next*multiplier,(chartBox.height-16)/1100f,9);
        var delta=pivot-chartBox.center;
        center+=new Vector2(delta.x,-delta.y)*(1/next-1/atlasZoom);ClampMap();
    }
    void SetDestination(){
        if(!trial.Open(entries[marker].id))return;
        waypoint=waypoint==marker?-1:marker;
        if(waypoint>=0)guide.Pin(locations[waypoint]);
        if(waypoint>=0&&trial.continuous)TogglePractice();
        near=Nearby();
        Show(Page.Drive);dragging=false;
    }
    void CareerFromMap(){
        if(!Contact(entries[marker].id))return;
        SaveStop();gridOverlay=false;
        Show(chapter.introduced?Page.Shift:Page.Opening,entries[marker].id==Quays.Loop?1:0);
    }
    void MapInput(Keyboard k,Gamepad g,Mouse mouse,bool ok,bool back){
        bool Hit(Key key)=>k?[key].wasPressedThisFrame==true;
        if(back||g?.buttonEast.wasPressedThisFrame==true){Back();return;}
        if(ok){SetDestination();return;}
        if(Hit(Key.Q)||g?.buttonNorth.wasPressedThisFrame==true){OpenGrid(true);return;}
        if(Hit(Key.V)||g?.rightStickButton.wasPressedThisFrame==true){CareerFromMap();return;}
        if(Hit(Key.C)||g?.leftStickButton.wasPressedThisFrame==true){Recenter();return;}
        if(Hit(Key.O)||g?.selectButton.wasPressedThisFrame==true){ChangeScale(0,default);return;}
        if(Hit(Key.F)||g?.buttonWest.wasPressedThisFrame==true)Filter((filter+1)%(chapter.Won?6:7));
        if(Hit(Key.LeftArrow)||Hit(Key.UpArrow)||g?.dpad.left.wasPressedThisFrame==true||g?.dpad.up.wasPressedThisFrame==true)Browse(-1);
        if(Hit(Key.RightArrow)||Hit(Key.DownArrow)||Hit(Key.Tab)||g?.dpad.right.wasPressedThisFrame==true||g?.dpad.down.wasPressedThisFrame==true)Browse(1);
        if(Hit(Key.Equals)||Hit(Key.NumpadPlus)||g?.rightShoulder.wasPressedThisFrame==true)ChangeScale(1.45f,chartBox.center);
        if(Hit(Key.Minus)||Hit(Key.NumpadMinus)||g?.leftShoulder.wasPressedThisFrame==true)ChangeScale(1/1.45f,chartBox.center);
        var pan=g?.leftStick.ReadValue()??Vector2.zero;
        if(k!=null)pan+=new Vector2(k.dKey.ReadValue()-k.aKey.ReadValue(),k.wKey.ReadValue()-k.sKey.ReadValue());
        if(pan.sqrMagnitude>.04f){center+=pan*(Min(Time.unscaledDeltaTime,.05f)*510/atlasZoom);ClampMap();}
        if(mouse==null)return;
        Vector2 ptr=PointerPosition(mouse);
        float wheel=mouse.scroll.ReadValue().y;
        if(Abs(wheel)>.1f&&chartBox.Contains(ptr)){pad=false;ChangeScale(wheel>0?1.26f:1/1.26f,ptr);}
        if(mouse.leftButton.wasPressedThisFrame){
            pad=false;
            dragging=false;
            if(Pointer(mouse))return;
            dragging=chartBox.Contains(ptr);
        }
        if(!mouse.leftButton.isPressed)dragging=false;
        if(dragging){
            var v=mouse.delta.ReadValue();
            center-=v/(atlasZoom*Min(Screen.width/1280f,Screen.height/720f));ClampMap();
        }
    }
    void Recenter(){center=RoadChart.Point(car.pos);atlasZoom=2.15f;ClampMap();}
}
