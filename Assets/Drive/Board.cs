using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    enum Page { Drive, Home, Routes, Grid, Cars, Records, Settings, Guide, Pause, Result, Confirm, Opening, Shift }
    Page page,owner,origin;
    int focus,selected,backFocus,pendingAction,recordCar;
    float entered,axisReady;
    const string LastRoute="svit.board.route";
    readonly struct Entry
    {
        public readonly int id;
        public readonly string variant,place,difficulty,brief;
        public string Name=>variant??Trials.titles[id];
        public string Key=>variant??("route."+id);
        public Entry(int id,string location,string level,string objective,string name=null)
        {this.id=id;place=location;difficulty=level;brief=objective;variant=name;}
    }
    static readonly Entry[] entries={
        new(4,"Central yard","Open","Nearby events start within 3.7 m. Events use dry day."),
        new(4,"Entire valley","Open","Keep driving without event gates. Track time and distance.","Continuous"),
        new(4,"Quays + forest","Variable","Drive around traffic. Damage lasts until repair or restart.","Traffic practice"),
        new(9,"East apron","Beginner","Learn to initiate, hold, catch and link a slide."),
        new(0,"East cylinder","Easy",Trials.tips[0]),
        new(1,"West apron","Medium",Trials.tips[1]),
        new(2,"Mill yard","Medium",Trials.tips[2]),
        new(3,"Mountain pass","Hard",Trials.tips[3]),
        new(Freight.Id,"West sidings","Medium","Cross the tracks, clip the tower and return via Gate 2."),
        new(11,"Timber descent","Rivals","Finish all 10 gates. Most style wins. Time breaks ties."),
        new(5,"Mill district","Medium","Clip five apexes. Bank your slides through the exits."),
        new(6,"South quay","Medium","Carry speed between the quays and link five sectors."),
        new(7,"Timber road","Hard","Link five downhill sectors and finish in the valley."),
        new(8,"Entire valley","Expert","Finish fifteen sectors in one uninterrupted run."),
        new(10,"East to west quay","Hard","Pass cleanly and cross all six marks within 31 seconds."),
        new(Estate.Id,"Hillside estate","Medium","Take the right fork. Link five bends past the hall."),
        new(Ridge.Works,"West terrace to quarry","Hard","Stay uphill at the hall. Straighten for the 3.7 m scales."),
        new(Ridge.Pass,"Radio ridge","Hard","Descend the east side. Brake before the rock cut."),
        new(Ridge.Race,"Radio ridge","Rivals","Clear 10 gates in 60 s and within 7 s of first. Style wins."),
        new(Quays.Loop,"Market quay","Medium","Cross East Arch. Stay by the river. Return over Lock Bridge."),
        new(Quays.Arcade,"South warehouses","Hard","Take Lock Bridge and the outer fork. Straighten under rail.")
    };
    static int Index(int id)=>System.Array.FindIndex(entries,e=>e.id==id);
    Entry Choice=>entries[selected];
    readonly int[] scores=new int[entries.Length];
    void ReadScores(Vehicle v)
    {
        for(int i=0;i<entries.Length;i++)
        {
            int id=entries[i].id;
            scores[i]=Ridge.Rival(id)?PlayerPrefs.GetInt(Duel.Key(v,trial.difficulty,id==Ridge.Race)):id==10?PlayerPrefs.GetInt(trial.street.Key(v)):
                id==9 || i==2?0:id>=5?Mastery.Read(id,v)?.score??0:Trials.Best(id,v);
        }
    }
    void BootBoard()
    {
        trial.difficulty=Clamp(PlayerPrefs.GetInt("svit.duel.level"),0,2);
        chapter=FirstShift.Load();
        LoadType();
        string key=PlayerPrefs.GetString(LastRoute);
        selected=Max(0,System.Array.FindIndex(entries,e=>e.Key==key && trial.Open(e.id)));
        Show(Page.Home);
    }
    void Show(Page next,int at=0)
    {
        page=next;focus=at;entered=Time.unscaledTime;
        pause=next!=Page.Drive;
        AudioListener.pause=pause;
        if(liveSky){if(pause)mist.Pause();else mist.Play();}
        targets.Clear();
        bool story=next==Page.Opening || next==Page.Shift;
        if(story || next==Page.Home || next==Page.Routes || next==Page.Grid || next==Page.Records)
        {
            trial.shift=default;
            if(panels!=null){panels.Restore();panels=null;}
            LightValley(false);
            if(raceRoot)raceRoot.gameObject.SetActive(false);
            if(trafficRoot)trafficRoot.gameObject.SetActive(false);

            if(ghost)ghost.gameObject.SetActive(false);
            mist.Clear();
            recordCar=System.Array.IndexOf(Vehicle.All,car.spec);
            if(!story)ReadScores(car.spec);
            Backdrop();
        }
        if(next==Page.Result)
        {
            if(trial.shift.Active){
                advanced=chapter.Settle(trial);
                WorkshopResult();
                return;
            }
            WorkshopResult();
            selected=Index(trial.mode);
            ReadScores(car.spec);
        }
    }
    void Backdrop()
    {
        bool story=page==Page.Shift || page==Page.Opening;
        int id=story?PreviewRace:page==Page.Routes || page==Page.Grid?Choice.id:-1;
        if(story)LightValley(true,0,page==Page.Opening?2:new ShiftRun(id).Light);
        V anchor=id switch{
            0=>new V(52,0,3),1=>new V(-49,0,5),2=>new V(12,0,-12),
            3 or 7 or 11=>new V(Valley.Road(123),0,123),
            Quays.Loop=>new V(285,0,Quays.North(285)),
            Quays.Arcade=>new V(351,0,Quays.Lane(351)),
            Ridge.Works=>new V(-52,0,616),
            Ridge.Pass or Ridge.Race=>new V(Ridge.X(1,829),0,829),
            Estate.Id=>new V(14,0,348),
            Freight.Id=>new V(-206,0,-17.3f),
            6 or 10=>new V(24,0,-32),
            9=>new V(43,0,-10),5 or 8=>new V(40,0,2),
            _=>new V(-32,0,-34)};
        bool title=id<0 || story;
        float phase=Sin(Time.unscaledTime*.19f);
        V p=Valley.P(anchor.x,anchor.z,.037f);
        root.SetPositionAndRotation(p,Quaternion.Euler(-Atan(Valley.Slope(p.z))*Rad2Deg,story?118:title?104:115,0));
        shell.localRotation=Quaternion.identity;
        for(int i=0;i<4;i++)wheels[i].localRotation=Quaternion.identity;
        Shader.SetGlobalVector("_Driver",p);
        Shader.SetGlobalVector("_Nose",root.forward);
        cam.transform.rotation=Quaternion.Euler(story?11+phase*1.25f:title?14+phase*1.6f:39,title?-32+phase*4:12,0);
        float dist=story?10.3f:title?10.4f:22;
        cam.transform.position=p+V.up*(story?.76f:title?1.04f:-.48f)-cam.transform.right*(story?2.05f:title?2.15f:4.7f)-cam.transform.forward*dist;
    }
    void Launch(int index,bool remember=true)
    {
        var e=entries[index];
        if(!trial.Open(e.id))return;
        selected=index;
        trial.continuous=index==1;
        trial.openRoad=index==2;
        if(remember){PlayerPrefs.SetString(LastRoute,e.Key);PlayerPrefs.Save();}
        cam.transform.rotation=Quaternion.Euler(53,-22,0);
        Restart(e.id);
        Pose(0);

        targets.Clear();
    }
    int RidgeEntry(){
        if(trial.mode!=4||trial.continuous||trial.openRoad)return -1;
        V p=car.pos;
        if(p.x>80){
            if(V.Distance(p,Quays.circuit.axis[0])<21)return Quays.Loop;
            if(V.Distance(p,Quays.arcade.axis[0])<19)return Quays.Arcade;
        }
        if(V.Distance(p,new V(Estate.Centre(-1,332),0,332))<16)return Ridge.Works;
        if(V.Distance(p,new V(Ridge.X(1,Ridge.Grid),0,Ridge.Grid))<22)return Ridge.Pass;
        return -1;
    }
    int CurrentEntry()=>trial.mode==4?(trial.openRoad?2:trial.continuous?1:0):Index(trial.mode);
    void Cars()
    {
        owner=page;backFocus=focus;
        if(page==Page.Shift)LightValley(false);
        OpenGarage(0);
        Show(Page.Cars,slot);
    }
    void LeaveCars(bool save)
    {
        var v=Vehicle.All[slot];
        if(save && v==Vehicle.RS && !trial.Open(3))return;
        studio.gameObject.SetActive(false);
        cam.transform.SetPositionAndRotation(savedEye,savedRotation);
        if(save)
        {
            if(car.spec!=v){car.spec=v;Body();}
            PlayerPrefs.SetString(CarKey,v.id);PlayerPrefs.Save();
            if(owner==Page.Result){Show(Page.Grid);return;}
        }
        Show(owner,backFocus);
    }
    void Settings()
    {
        origin=page;backFocus=focus;Show(Page.Settings);
    }
    void ToggleGhost()
    {
        trial.mastery.showGhost=!trial.mastery.showGhost;
        PlayerPrefs.SetInt("svit.ghost",trial.mastery.showGhost?1:0);
        PlayerPrefs.Save();
    }
    void Level(int delta)
    {
        trial.difficulty=(trial.difficulty+delta+3)%3;
        PlayerPrefs.SetInt("svit.duel.level",trial.difficulty);
        PlayerPrefs.Save();
        ReadScores(car.spec);
    }
    void Adjust(int direction)
    {
        switch(focus)
        {
            case 0:car.assist=Clamp01(car.assist+direction*.1f);PlayerPrefs.SetFloat("assist",car.assist);break;
            case 1:volume=Clamp01(volume+direction*.1f);PlayerPrefs.SetFloat("audio",volume);Setup();break;
            case 2:PlayerPrefs.SetInt("eco",1-PlayerPrefs.GetInt("eco"));Setup();break;
            case 3:ToggleGhost();break;
            case 4:Show(Page.Guide);break;
            case 5:ChangeSky(direction);break;
            case 6:coaching=!coaching;PlayerPrefs.SetInt(Atmosphere.GuideKey,coaching?1:0);break;
        }
        PlayerPrefs.Save();
    }
    const int HomeAction=-1, RoutesAction=-2, QuitAction=-3, ShiftAction=-4, RestartShift=-5;
    void Request(int action)
    {
        if(action>=0&&!trial.Open(entries[action].id)){trial.Tell("Route locked");return;}
        if(action==QuitAction || (!trial.results && trial.mode!=4 && trial.FreeTime>0))
        {
            pendingAction=action;owner=page;backFocus=focus;Show(Page.Confirm);return;
        }
        Execute(action);
    }
    void Execute(int action)
    {
        if(action==QuitAction){PlayerPrefs.Save();Application.Quit();}
        else if(action==ShiftAction)Show(Page.Shift);
        else if(action==RestartShift)StartShift(trial.mode,true);
        else if(action==HomeAction)Show(Page.Home);
        else if(action==RoutesAction){selected=CurrentEntry();Show(Page.Routes,selected);}
        else Launch(action);
    }
    void Back()
    {
        switch(page)
        {
            case Page.Opening:case Page.Shift:Show(Page.Home,5);break;
            case Page.Result:if(trial.shift.Active)Show(Page.Shift);else Show(Page.Home);break;
            case Page.Home:Request(QuitAction);break;
            case Page.Cars:if(working)CloseWorkshop();else LeaveCars(false);break;
            case Page.Guide:Show(Page.Settings,4);break;
            case Page.Settings:Show(origin,backFocus);break;
            case Page.Grid:Show(Page.Routes,selected);break;
            case Page.Pause:Show(Page.Drive);break;
            case Page.Confirm:Show(owner,backFocus);break;
            case Page.Records:Show(Page.Home,2);break;
            default:Show(Page.Home);break;
        }
    }
    int NextEntry()
    {
        for(int i=selected+1;i<entries.Length;i++)if(trial.Open(entries[i].id))return i;
        return -1;
    }
    void Choose()
    {
        switch(page)
        {
            case Page.Home:
                if(focus==0)Show(Page.Routes,selected);
                else if(focus==1)Cars();
                else if(focus==2)Show(Page.Records);
                else if(focus==3)Settings();
                else if(focus==5)Show(chapter.introduced?Page.Shift:Page.Opening);
                else Request(QuitAction);
                break;
            case Page.Opening:chapter.Introduce();Show(Page.Shift);break;
            case Page.Shift:if(focus==ShiftCount-1)Cars();else StartShift(PreviewRace);break;
            case Page.Routes:if(trial.Open(Choice.id))Show(Page.Grid);break;
            case Page.Grid:if(focus==0)Launch(selected);else if(focus==2){if(Choice.id==4)ChangeSky(1);else Level(1);}else Cars();break;
            case Page.Settings:Adjust(1);break;
            case Page.Guide:Back();break;
            case Page.Cars:if(working)ApplyPart();else LeaveCars(true);break;
            case Page.Records:ChangeRecord(1);break;
            case Page.Pause:
                if(focus==0)Back();
                else if(focus==3)Settings();
                else if(trial.shift.Active)Request(focus==1?RestartShift:focus==2?ShiftAction:HomeAction);
                else Request(focus==1?CurrentEntry():focus==2?RoutesAction:HomeAction);
                break;
            case Page.Confirm:if(focus==0)Back();else Execute(pendingAction);break;
            case Page.Result:
                if(trial.shift.Active){ShiftChoice();return;}
                if(focus==0)Launch(selected);
                else if(focus==1){int n=NextEntry();if(n>=0){selected=n;Show(Page.Grid);}else Show(Page.Routes,selected);}
                else if(focus==2)Cars();
                else Show(Page.Home);
                break;
        }
    }
    void ChangeRecord(int dir)
    {
        recordCar=(recordCar+dir+Vehicle.All.Length)%Vehicle.All.Length;ReadScores(Vehicle.All[recordCar]);
    }
    int Count=>page switch{Page.Opening=>1,Page.Home=>6,Page.Shift=>ShiftCount,Page.Routes=>entries.Length,Page.Result=>4,Page.Cars=>Vehicle.All.Length,
        Page.Confirm=>2,Page.Settings=>7,Page.Grid=>Ridge.Rival(Choice.id)||Choice.id==4?3:2,Page.Guide or Page.Records=>1,_=>5};
    void Focus(int n)
    {
        focus=(n+Count)%Count;
        if(page==Page.Routes)selected=focus;
        if(page==Page.Cars)Preview(focus-slot);
        if(page==Page.Shift)Backdrop();
    }
    void Move(int dir)
    {
        if(working)SelectPart(category+dir,1);else if(page==Page.Records)ChangeRecord(dir);else Focus(focus+dir);
    }
    bool Navigate(Keyboard k,Gamepad g,Mouse mouse)
    {
        bool KeyDown(Key key)=>k!=null && k[key].wasPressedThisFrame;
        bool cancel=KeyDown(Key.Escape)||g?.startButton.wasPressedThisFrame==true;
        bool ok=KeyDown(Key.Enter)||KeyDown(Key.NumpadEnter)||g?.buttonSouth.wasPressedThisFrame==true;
        bool hub=KeyDown(Key.F)||g?.buttonEast.wasPressedThisFrame==true;
        if(page==Page.Drive||page==Page.Home||page==Page.Result)
        {
            int shortcut=KeyDown(Key.Digit0)?10:-1;
            for(int i=1;i<=9;i++)if(KeyDown((Key)((int)Key.Digit1+i-1)))shortcut=i<=4?i-1:i;
            if(shortcut>=0){
                int n=Index(shortcut);
                if(page==Page.Drive)Request(n);
                else if(trial.Open(shortcut))Launch(n);
                else {selected=n;Show(Page.Routes,n);}
                return true;
            }
        }
        if(page==Page.Drive||page==Page.Result)
        {
            if(KeyDown(Key.R)||g?.buttonNorth.wasPressedThisFrame==true){if(trial.shift.Active)StartShift(trial.mode,true);else Launch(CurrentEntry(),false);return true;}
            if(hub){Request(0);return true;}
        }
        if(page==Page.Drive)
        {
            if(cancel || (mouse!=null && mouse.leftButton.wasPressedThisFrame &&
                new Rect(28,27,246,61).Contains(PointerPosition(mouse)))){Show(Page.Pause);return true;}
            int nearby=RidgeEntry();
            if(nearby>=0&&(KeyDown(Key.E)||g?.dpad.up.wasPressedThisFrame==true)){
                selected=Index(nearby);Show(Page.Routes,selected);return true;
            }
            if(trial.mode==4 && (KeyDown(Key.C)||g?.dpad.right.wasPressedThisFrame==true))ChangeSky(1);
            if(trial.mode==4 && (KeyDown(Key.T)||g?.buttonWest.wasPressedThisFrame==true)){Launch(trial.openRoad?0:2);return true;}
            if(trial.mode==4 && !trial.openRoad && (KeyDown(Key.G)||g?.leftShoulder.wasPressedThisFrame==true)){
                trial.continuous=!trial.continuous;trial.armed=false;
                trial.Tell(trial.continuous?"Continuous practice":"Drive-in events enabled");
                PlayerPrefs.SetString(LastRoute,entries[CurrentEntry()].Key);
            }
            if(!trial.shift.Private && (KeyDown(Key.H)||g?.rightShoulder.wasPressedThisFrame==true))ToggleGhost();
            if(trial.mode==9 && trial.lesson==4 && ok){Launch(Index(5));return true;}
            return false;
        }
        if(page==Page.Home||page==Page.Grid||page==Page.Routes||page==Page.Records||page==Page.Opening||page==Page.Shift)Backdrop();
        if(page==Page.Cars)Preview(0);
        if(cancel||g?.buttonEast.wasPressedThisFrame==true){Back();return true;}
        if(Pointer(mouse))return true;
        int dx=KeyDown(Key.LeftArrow)||g?.dpad.left.wasPressedThisFrame==true?-1:KeyDown(Key.RightArrow)||g?.dpad.right.wasPressedThisFrame==true?1:0;
        int dy=KeyDown(Key.UpArrow)||g?.dpad.up.wasPressedThisFrame==true?-1:KeyDown(Key.DownArrow)||g?.dpad.down.wasPressedThisFrame==true?1:0;
        if(KeyDown(Key.Tab))dy=k.shiftKey.isPressed?-1:1;
        Vector2 stick=g?.leftStick.ReadValue()??Vector2.zero;
        if(stick.magnitude<.38f)axisReady=0;
        else if(stick.magnitude>.62f && Time.unscaledTime>=axisReady)
        {
            if(Abs(stick.x)>Abs(stick.y))dx=(int)Sign(stick.x);else dy=-(int)Sign(stick.y);
            axisReady=Time.unscaledTime+(axisReady==0?.36f:.16f);
        }
        if(working){
            if(KeyDown(Key.V)||g?.buttonNorth.wasPressedThisFrame==true)CycleView();
            if(dy!=0)Move(dy);
            else if(dx!=0)SelectPart(category,variant+dx);
            if(ok)ApplyPart();
            return true;
        }
        if(page==Page.Cars&&(KeyDown(Key.W)||g?.buttonWest.wasPressedThisFrame==true)){Workshop();return true;}
        if(dy!=0 && page==Page.Cars && !KeyDown(Key.Tab))lineup=!lineup;
        else if(dy!=0)Move(dy);
        else if(dx!=0 && page==Page.Home)Focus(focus==5?0:5);
        else if(dx!=0 && page==Page.Grid && Ridge.Rival(Choice.id))Level(dx);
        else if(dx!=0 && page==Page.Grid && Choice.id==4)ChangeSky(dx);
        else if(dx!=0 && page==Page.Settings && focus!=4)Adjust(dx);
        else if(dx!=0)Move(dx);
        if(ok)Choose();
        return true;
    }
}
