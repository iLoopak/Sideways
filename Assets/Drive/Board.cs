using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    enum Page { Drive, Home, Routes, Grid, Cars, Records, Settings, Guide, Pause, Result, Confirm, Opening, Shift, Map }
    Page page,owner,origin;
    bool quickPause;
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
        new(4,"Central yard","Open","Stop at a start and confirm. Events use dry day."),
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
        new(Quays.Arcade,"South warehouses","Hard","Take Lock Bridge and the outer fork. Straighten under rail."),
        new(Chain.Id,"Radio ridge","Arcade","Drift to charge. Open the gallery or call a rockfall. Finish first.")
    };
    static int Index(int id)=>System.Array.FindIndex(entries,e=>e.id==id);
    Entry Choice=>entries[selected];
    readonly int[] scores=new int[entries.Length];
    void ReadScores(Vehicle v)
    {
        for(int i=0;i<entries.Length;i++)
        {
            int id=entries[i].id;
            scores[i]=id==Chain.Id?0:Ridge.Rival(id)?PlayerPrefs.GetInt(Duel.Key(v,trial.difficulty,id==Ridge.Race)):id==10?PlayerPrefs.GetInt(trial.street.Key(v)):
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
        if(liveSky||trial.mode==Chain.Id){if(pause)mist.Pause();else mist.Play();}
        targets.Clear();
        bool story=next==Page.Opening || next==Page.Shift;
        if(next==Page.Home||next==Page.Routes)gridOverlay=false;
        if(next==Page.Grid&&gridOverlay||quickPause&&(next==Page.Grid||next==Page.Routes))return;
        if(story || next==Page.Home || next==Page.Routes || next==Page.Grid || next==Page.Records)
        {
            trial.shift=default;
            if(panels!=null){panels.Restore();panels=null;}
            LightValley(false);
            if(raceRoot)raceRoot.gameObject.SetActive(false);
            if(trial.mode==Chain.Id)CloseStage();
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
            Ridge.Pass or Ridge.Race or Chain.Id=>new V(Ridge.X(1,829),0,829),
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
        if(quickPause){SaveStop();quickPause=false;}
        if(e.id!=4 && trial.mode==4 && (gridOverlay||page==Page.Drive||page==Page.Pause))SaveStop();
        if(e.id==4&&roam>=0&&page==Page.Grid){
            if(remember&&e.id!=Chain.Id){PlayerPrefs.SetString(LastRoute,e.Key);PlayerPrefs.Save();}
            ReturnToRoad(index);
            return;
        }
        if(e.id==4)roam=-1;
        gridOverlay=false;near=-1;
        if(waypoint==index)waypoint=-1;
        selected=index;
        trial.continuous=index==1;
        trial.openRoad=index==2;
        if(remember&&e.id!=Chain.Id){PlayerPrefs.SetString(LastRoute,e.Key);PlayerPrefs.Save();}
        cam.transform.rotation=Quaternion.Euler(53,-22,0);
        Restart(e.id);
        if(e.id==4)RefreshLocks();
        Pose(0);

        targets.Clear();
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
            if(gridOverlay||quickPause){
                int gridSelection=selected;
                bool fromMap=gridFromMap;
                SaveStop();
                ReturnToRoad();
                gridOverlay=!quickPause;gridFromMap=fromMap;
                selected=gridSelection;
                ReadScores(car.spec);
            }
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
        if(Choice.id==Chain.Id){trial.arcade.field=1-trial.arcade.field;return;}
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
            case 4:editPad=pad;Show(Page.Guide);break;
            case 5:ChangeSky(direction);break;
            case 6:coaching=!coaching;PlayerPrefs.SetInt(Atmosphere.GuideKey,coaching?1:0);break;
        }
        PlayerPrefs.Save();
    }
    const int HomeAction=-1, QuitAction=-3, ShiftAction=-4, RestartShift=-5;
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
        if(action==FreeAction){ReturnToRoad();return;}
        if(action==QuitAction){PlayerPrefs.Save();Application.Quit();}
        else if(action==ShiftAction)Show(Page.Shift);
        else if(action==RestartShift)StartShift(trial.mode,true);
        else if(action==HomeAction){if(trial.mode==4)SaveStop();Show(Page.Home);}
        else Launch(action);
    }
    void Back()
    {
        switch(page)
        {
            case Page.Opening:case Page.Shift:Show(Page.Home,5);break;
            case Page.Result:if(trial.shift.Active)Show(Page.Shift);else ReturnToRoad();break;
            case Page.Home:Request(QuitAction);break;
            case Page.Cars:if(working)CloseWorkshop();else LeaveCars(false);break;
            case Page.Guide:Show(Page.Settings,4);break;
            case Page.Settings:Show(origin,backFocus);break;
            case Page.Map:dragging=false;Show(mapFromPause?Page.Pause:Page.Drive);break;
            case Page.Grid:
                if(gridOverlay){
                    gridOverlay=false;
                    Show(gridFromMap?Page.Map:Page.Drive);
                }else Show(Page.Routes,selected);
                break;
            case Page.Routes:
                if(quickPause){
                    quickPause=false;
                    selected=CurrentEntry();
                    Show(Page.Pause,5);
                }else Show(Page.Home);
                break;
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
                if(focus==0)ReturnToRoad();
                else if(focus==6)Show(Page.Routes,selected);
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
            case Page.Guide:EditControl();break;
            case Page.Cars:if(working)ApplyPart();else LeaveCars(true);break;
            case Page.Records:ChangeRecord(1);break;
            case Page.Pause:
                if(focus==0)Back();
                else if(focus==3)Settings();
                else if(focus==2&&trial.mode==4)OpenMap();
                else if(focus==5){quickPause=true;selected=CurrentEntry();Show(Page.Routes,selected);}
                else if(trial.shift.Active)Request(focus==1?RestartShift:focus==2?ShiftAction:HomeAction);
                else Request(focus==1?CurrentEntry():focus==2?FreeAction:HomeAction);
                break;
            case Page.Confirm:if(focus==0)Back();else Execute(pendingAction);break;
            case Page.Result:
                if(trial.shift.Active){ShiftChoice();return;}
                if(focus==0)Launch(selected);
                else if(focus==1){int n=NextEntry();if(n>=0){selected=n;Show(Page.Grid);}else Show(Page.Routes,selected);}
                else if(focus==2)Cars();
                else ReturnToRoad();
                break;
        }
    }
    void ChangeRecord(int dir)
    {
        recordCar=(recordCar+dir+Vehicle.All.Length)%Vehicle.All.Length;ReadScores(Vehicle.All[recordCar]);
    }
    int Count=>page switch{Page.Opening=>1,Page.Home=>7,Page.Shift=>ShiftCount,Page.Routes=>entries.Length,Page.Result=>4,Page.Cars=>Vehicle.All.Length,
        Page.Confirm=>2,Page.Settings=>7,Page.Grid=>Ridge.Rival(Choice.id)||Choice.id==4?3:2,Page.Guide=>actions.Length+1,Page.Records=>1,Page.Pause when trial.mode==4=>6,_=>5};
    void Focus(int n)
    {
        focus=(n+Count)%Count;
        if(page==Page.Routes)selected=focus;
        if(page==Page.Cars)Preview(focus-slot);
        if(page==Page.Shift)Backdrop();
    }
    void ChooseRetry(){
        if(trial.shift.Active)StartShift(trial.mode,true);else Launch(CurrentEntry(),false);
    }
    void Flip(int dir){
        int pages=(entries.Length+5)/6;
        int first=((focus/6+dir+pages)%pages)*6;
        Focus(Min(entries.Length-1,first+focus%6));
    }
    void Move(int dir)
    {
        if(working)SelectPart(category+dir,1);else if(page==Page.Records)ChangeRecord(dir);else Focus(focus+dir);
    }
    void TogglePractice(){
        trial.continuous=!trial.continuous;
        if(trial.continuous)waypoint=-1;
        trial.Tell(trial.continuous?"Continuous practice":"Event discovery on");
        PlayerPrefs.SetString(LastRoute,entries[CurrentEntry()].Key);
        near=Nearby();
    }
    bool Navigate(Keyboard k,Gamepad g,Mouse mouse)
    {
        bool KeyDown(Key key)=>k!=null && k[key].wasPressedThisFrame;
        if(editing){BindInput(k,g,mouse);return true;}
        bool cancel=KeyDown(Key.Escape)||g?.startButton.wasPressedThisFrame==true;
        bool ok=KeyDown(Key.Enter)||KeyDown(Key.NumpadEnter)||g?.buttonSouth.wasPressedThisFrame==true;
        bool hub=Press(Act.Return,k,g);
        if(page==Page.Map){MapInput(k,g,mouse,ok,cancel);return true;}
        if(page==Page.Home && (KeyDown(Key.Q)||g?.buttonWest.wasPressedThisFrame==true)){Show(Page.Routes,selected);return true;}
        if(page==Page.Pause&&trial.mode==4&&Press(Act.Map,k,g)){OpenMap();return true;}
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
        if(page==Page.Result){
            if(cancel){Back();return true;}
            if(KeyDown(Key.R)||g?.buttonNorth.wasPressedThisFrame==true){ChooseRetry();return true;}
            if(KeyDown(Key.F)||g?.buttonEast.wasPressedThisFrame==true){ReturnToRoad();return true;}
        }
        if(page==Page.Drive)
        {
            if(Press(Act.Retry,k,g)){ChooseRetry();return true;}
            if(hub&&trial.mode!=4){Request(FreeAction);return true;}
            if(mouse!=null&&mouse.leftButton.wasPressedThisFrame&&Pointer(mouse))return true;
            if(cancel || (mouse!=null && mouse.leftButton.wasPressedThisFrame &&
                new Rect(28,27,246,61).Contains(PointerPosition(mouse)))){Show(Page.Pause);return true;}
            if(trial.mode==4){
                if(Press(Act.Map,k,g)){OpenMap();return true;}
                if(Press(Act.Enter,k,g)&&near>=0&&car.speed<=.6f){AtStart();return true;}
                if(Press(Act.Sky,k,g))ChangeSky(1);
                if(Press(Act.Traffic,k,g)){SaveStop();ReturnToRoad(trial.openRoad?0:2);return true;}
                if(!trial.openRoad&&Press(Act.Practice,k,g))TogglePractice();
            }
            if(trial.mode==9&&trial.lesson==4&&ok){Launch(Index(5));return true;}
            if(trial.mode==Chain.Id){if(Press(Act.Traffic,k,g))trial.arcade.Fire();}
            else if(!trial.shift.Private&&Press(Act.Ghost,k,g))ToggleGhost();

            return false;
        }
        if(page==Page.Home||page==Page.Grid&&!gridOverlay&&!quickPause||page==Page.Routes&&!quickPause||page==Page.Records||page==Page.Opening||page==Page.Shift)Backdrop();
        if(page==Page.Cars)Preview(0);
        if(cancel||g?.buttonEast.wasPressedThisFrame==true){Back();return true;}
        if(Pointer(mouse))return true;
        if(page==Page.Routes){
            if(KeyDown(Key.PageUp)||g?.leftShoulder.wasPressedThisFrame==true){Flip(-1);return true;}
            if(KeyDown(Key.PageDown)||g?.rightShoulder.wasPressedThisFrame==true){Flip(1);return true;}
        }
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
        if(page==Page.Guide&&dx!=0){editPad=dx>0;return true;}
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
