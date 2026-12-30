using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public partial class Drive
{
    Font ui,display,mono;
    Texture2D wordmark,shade,cut;
    static readonly Color ink=new(.035f,.079f,.102f),red=new(1,.246f,.145f),soft=new(.72f,.796f,.795f),line=new(.82f,.9f,.93f,.21f);
    readonly System.Collections.Generic.List<(Rect bounds,int value,int op)> targets=new(24);
    void LoadType()
    {
        ui=Resources.Load<Font>("Type/Barlow-SemiBold");
        display=Resources.Load<Font>("Type/BarlowCondensed-ExtraBold");
        mono=Resources.Load<Font>("Type/IBMPlexMono-Medium");
        wordmark=Resources.Load<Texture2D>("Type/Sideways");
        shade=new Texture2D(256,1){wrapMode=TextureWrapMode.Clamp};
        for(int i=0;i<256;i++)shade.SetPixel(i,0,new Color(1,1,1,1-SmoothStep(0,1,Clamp01((i-60)/195f))));
        shade.Apply();
        cut=new Texture2D(64,64){wrapMode=TextureWrapMode.Clamp};
        for(int x=0;x<64;x++)for(int y=0;y<64;y++)cut.SetPixel(x,y,new Color(1,1,1,x<=y?1:0));
        cut.Apply();
    }
    readonly GUIContent measureLabel=new();
    void Type(float x,float y,string text,int size,Color color,float width,Font font,TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        label.font=font;label.fontSize=size;label.fontStyle=FontStyle.Normal;
        label.alignment=anchor;label.normal.textColor=color;
        float h=size*1.35f;
        measureLabel.text=text;
        float natural=label.CalcSize(measureLabel).x;
        if(natural>width)label.fontSize=Max(11,FloorToInt(size*width/natural));
        GUI.Label(new Rect(x,y,width,h),text,label);
    }
    void Image(Texture2D t,float x,float y,float w,float h,Color c)
    {
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),t);GUI.color=Color.white;
    }
    void Logo(float x,float y,float w)=>Image(wordmark,x,y,w,w*wordmark.height/wordmark.width,paper);
    void Stripe(float x,float y,float w,float h,Color c)
    {
        float d=h*.246f;
        RectFill(x+d,y,w,h,c);
        Image(cut,x+d,y+h,-d,-h,c);Image(cut,x+d+w,y,d,h,c);
    }
    void Plate(float x,float y,float w,float h,Color c)
    {
        float d=h*.246f;
        RectFill(x,y,w-d,h,c);Image(cut,x+w-d,y,d,h,c);
    }
    void Field(float x,float y,float w,float h,int n,int op=0)=>targets.Add((new Rect(x,y,w,h),n,op));
    static Vector2 PointerPosition(Mouse mouse)
    {
        float scale=Min(Screen.width/1280f,Screen.height/720f);
        Vector2 p=mouse.position.ReadValue();
        return new Vector2((p.x-Screen.width*.5f)/scale+640,(Screen.height-p.y)/scale);
    }
    bool Pointer(Mouse mouse)
    {
        if(mouse==null)return false;
        Vector2 p=PointerPosition(mouse);
        bool click=mouse.leftButton.wasPressedThisFrame;
        float scroll=mouse.scroll.ReadValue().y;
        if(page!=Page.Map&&Abs(scroll)>.1f){pad=false;Move(scroll>0?-1:1);return true;}
        if(!click&&mouse.delta.ReadValue().sqrMagnitude<.25f)return false;
        for(int i=targets.Count-1;i>=0;i--)
        {
            var t=targets[i];if(!t.bounds.Contains(p))continue;
            pad=false;
            if((t.op==0||t.op==2||t.op==3)&&focus!=t.value)Focus(t.value);
            if(!click)return false;
            switch(t.op)
            {
                case 0:Choose();break;
                case 1:Back();break;
                case 2:Adjust(-1);break;
                case 3:Adjust(1);break;
                case 4:Move(t.value);break;
                case 5:lineup=!lineup;break;
                case 6:Focus(t.value);break;
                case 7:Choose();break;
                case 8:Workshop();break;
                case 9:SelectPart(t.value,t.value==category?variant+(p.x<1145?-1:1):1);break;
                case 10:ApplyPart();break;
                case 11:CycleView();break;
                case 20:marker=t.value;break;
                case 21:Filter(t.value);break;
                case 22:SetDestination();break;
                case 23:OpenGrid(true);break;
                case 24:case 25:ChangeScale(t.op==24?1.45f:1/1.45f,chartBox.center);break;
                case 26:Filter((filter+1)%(chapter.Won?6:7));break;
                case 27:Recenter();break;
                case 28:CareerFromMap();break;
                case 29:ChangeScale(0,default);break;
                case 49:trial.arcade.Fire();break;
                case 30:OpenMap();break;
                case 31:AtStart();break;
                case 32:ChooseRetry();break;
                case 33:Request(FreeAction);break;
                case 34:Show(Page.Pause);break;
                case 35:Focus(focus==5?0:5);break;
                case 36:Show(Page.Routes,selected);break;
                case 37:if(Choice.id==4)ChangeSky(1);else Level(1);break;
                case 38:editPad=!editPad;break;
                case 39:Flip(t.value);break;
                case 40:case 41:Focus(t.value);editPad=t.op==41;EditControl();break;
                case 42:Launch(Index(5));break;
                case 43:SaveStop();ReturnToRoad(trial.openRoad?0:2);break;
                case 44:ChangeSky(1);break;
                case 45:ToggleGhost();break;
                case 46:TogglePractice();break;
                case 47:Browse(1);break;
                case 48:
                    center=t.value==1?new Vector2(0,673):t.value==2?new Vector2(0,321):new Vector2(124,-45);
                    atlasZoom=t.value==3?.94f:1.13f;ClampMap();break;
            }
            return true;
        }
        return false;
    }
    void Actions(float x,float y,float width,string[] items,float step=57)
    {
        for(int i=0;i<items.Length;i++)
        {
            float top=y+step*i;
            bool on=i==focus;
            if(on){Plate(x,top,width,step-4,paper);Stripe(x+width+1,top,7,step-4,red);}
            else RectFill(x,top+step-4,width-17,1,line);
            Type(x+14,top+(step-25)/2,$"{i+1:00}",15,on?ink:soft,36,mono);
            Type(x+63,top+(step-46)/2,items[i],30,on?ink:paper,width-114,display);
            if(on)Type(x+width-49,top+(step-36)/2,">",23,ink,30,mono);
            Field(x,top,width,step,i);
        }
    }
    void Rail(float x,float y,float w)
    {
        RectFill(x,y,w-47,4,red);
        for(int i=0;i<3;i++)Stripe(x+w-42+14*i,y-4,8,12,i==2?amber:red);
    }
    void Header(string chapter)
    {
        Logo(51,37,190);
        Stripe(264,36,6,30,red);
        Type(295,39,chapter,18,paper,620,mono);
        Type(922,39,"SVIT WORKS     /     CZ",16,mint,306,mono,TextAnchor.MiddleRight);
        RectFill(51,86,1177,1,line);
    }
    void HomeBoard()
    {
        float y=H*.21f;
        Type(55,y-65,"SVIT WORKS    /    CZECH REPUBLIC",17,mint,580,mono);
        Logo(47,y-20,673);
        Rail(52,y+96,634);
        Actions(53,y+151,313,new[]{roam>=0?"CONTINUE":"FREE DRIVE","GARAGE","RECORDS","SETTINGS","QUIT"},58);
        CareerTile(y+151);
        Plate(398,y+278,271,60,focus==6?paper:ink);
        RectFill(391,y+278,5,60,focus==6?red:mint);
        Type(416,y+287,"QUICK PLAY",29,focus==6?ink:paper,202,display);
        Field(390,y+278,278,60,6);
        Plate(855,H-146,376,66,ink);
        Stripe(830,H-146,7,66,red);
        Type(887,H-137,"SELECTED CAR",14,mint,181,mono);
        Type(887,H-117,car.spec.name.ToUpper(),24,paper,210,display);
        Type(1085,H-129,$"{car.spec.mass:0} KG",16,soft,109,mono,TextAnchor.MiddleRight);
        Field(830,H-146,401,66,1);
        Footer();
    }
    string Unlock(int id)=>id==8?"Bronze in Factory Flow, Riverside Rhythm and Forest Descent.":"Earn bronze in Orbit, Switchback or Clipping point.";
    string Award(int i)
    {
        int id=entries[i].id;
        if(!trial.Open(id))return "LOCKED";
        if(id==Chain.Id)return Chain.Fields[trial.arcade.field].ToUpper();
        if(Ridge.Rival(id))return Duel.levels[trial.difficulty].ToUpper();
        if(scores[i]<=0 || id>=9 && id<Freight.Id)return "—";
        int level=trial.Medal(id,scores[i]);
        return level==0?"—":medals[level];
    }
    readonly Lines[] diagrams=new Lines[10];
    void Diagram(int id)
    {
        var route=diagrams[Lines.Slot(id)]??=new Lines(id);
        var bounds=new Bounds(route.points[0],Vector3.zero);
        foreach(var p in route.points)bounds.Encapsulate(p);
        float scale=Min(168/Max(1,bounds.size.x),113/Max(1,bounds.size.z));
        Vector2 At(Vector3 p)=>new(1116+(p.x-bounds.center.x)*scale,187-(p.z-bounds.center.z)*scale);
        RectFill(1005,109,223,187,dark);
        for(int i=1;i<route.points.Count;i++){
            Vector2 a=At(route.points[i-1]),v=At(route.points[i])-a;
            Stroke(a,a+v,3.2f,mint);
        }
        foreach(int i in route.exits){
            var q=At(route.points[i]);RectFill(q.x-3,q.y-3,6,6,amber);
        }
        var first=At(route.points[0]);RectFill(first.x-5,first.y-5,10,10,red);
        Type(1014,259,$"{route.exits.Count:00} SECTORS  /  {route.limit:0} S",15,paper,205,mono,TextAnchor.MiddleCenter);
    }
    void Routes()
    {
        Header(page==Page.Grid?"STARTING GRID":"QUICK PLAY    /    "+(focus+1).ToString("00")+" OF "+entries.Length);
        if(page==Page.Routes)
        {
            int first=focus/6*6;
            float step=(H-234)/6;
            Type(52,106,"SELECT AN EVENT",32,paper,470,display);
            for(int i=first;i<Min(entries.Length,first+6);i++){
                var e=entries[i];
                float y=156+(i-first)*step;bool on=i==focus,openRow=trial.Open(e.id);
                Plate(51,y,479,step-5,on?paper:ink);
                if(on)Stripe(528,y,6,step-5,red);
                string tab=e.id==4?"PRACTICE":e.id==Chain.Id?"ARCADE RACE":types[Kind(e.id)].ToUpper();
                Type(66,y+4,tab,17,on?ink:mint,263,ui);
                Type(66,y+25,e.Name.ToUpper(),26,on?ink:paper,386,display);
                Type(383,y+6,openRow?(i+1).ToString("00"):"Locked",18,on?ink:openRow?soft:amber,111,ui,TextAnchor.MiddleRight);
                Field(51,y,470,step-4,i);
            }
        }
        else
        {
            Type(52,127,gridOverlay&&!gridFromMap?"AT THE START":"ON THE GRID",67,paper,510,display);
            Rail(53,232,398);
            Type(53,262,"CAR",16,mint,80,mono);
            Type(52,284,car.spec.name.ToUpper(),42,paper,480,display);
            Type(53,355,car.spec.style,19,soft,435,ui);
            if(Choice.id==4)Actions(53,H-289,430,new[]{"START","CHANGE CAR","SKY   /   "+Atmosphere.Names[preset].ToUpper()});
            else if(Ridge.Rival(Choice.id))Actions(53,H-289,430,new[]{"START","CHANGE CAR","FIELD   /   "+Award(selected)});
            else Actions(53,H-242,374,new[]{"START","CHANGE CAR"});
        }
        int id=Choice.id;
        bool open=trial.Open(id);
        if(id==Chain.Id)ChainCard();
        else if(Ridge.Rival(id))DuelCard();
        else if(id>=5 && id<=8 || id>=Freight.Id)Diagram(id);
        float top=H-306;
        RectFill(580,top-34,648,32,ink);
        Type(610,top-30,id==4?"VALLEY    /    "+Atmosphere.Names[preset].ToUpper()+"    /    VISUAL ONLY":"EVENT    /    DRY DAY    /    FIXED CONDITIONS",16,mint,585,mono);
        RectFill(580,top,648,220,dark);
        RectFill(580,top,6,220,open?mint:amber);
        Type(610,top+15,Choice.place.ToUpper()+"    /    "+Choice.difficulty.ToUpper(),16,mint,574,mono);
        Type(608,top+41,Choice.Name.ToUpper(),44,paper,590,display);
        Type(610,top+107,open?Choice.brief:Unlock(id),19,open?paper:amber,586,ui);
        RectFill(610,top+149,587,1,line);
        Type(610,top+168,car.spec.name.ToUpper(),20,paper,178,display);
        string pb=scores[selected]>0?scores[selected].ToString("N0"):"—";
        Type(785,top+170,id==Chain.Id||id==9||id==4&&(preset!=0||selected!=0)?"UNRANKED":"BEST  "+pb,16,soft,230,mono);
        Type(997,top+170,Award(selected),17,amber,199,mono,TextAnchor.MiddleRight);
        if(page==Page.Routes && open)Field(580,top,648,220,0,7);
        Footer();
    }
    void CarBoard()
    {
        if(working){WorkBoard();return;}
        Header("GARAGE    /    "+(lineup?"FLEET":"VEHICLE SELECTION"));
        var v=Vehicle.All[slot];bool locked=v==Vehicle.RS&&!trial.Open(3);
        if(!lineup)
        {
            float y=Min(H*.5f-238,H-599);
            RectFill(791,y,437,419,dark);Rail(791,y,437);
            Type(817,y+19,$"{slot+1:00} / {Vehicle.All.Length:00}    "+(locked?"LOCKED":v==car.spec?"SELECTED":"AVAILABLE"),16,locked?amber:mint,389,mono);
            Type(815,y+43,v.name.ToUpper(),49,paper,380,display);
            Type(817,y+114,v.style,19,paper,389,ui);
            if(v.textured)Type(817,y+173,"AI-GENERATED BASE   /   TRIPO H2.5",13,soft,388,mono);
            Type(817,y+150,$"{v.mass:0} KG   /   {v.wheelbase:F2} M WHEELBASE",15,soft,388,mono);
            void Stat(int n,string name,float value)
            {
                float sy=y+201+n*39;
                Type(817,sy,name,18,paper,167,ui);
                for(int j=0;j<10;j++)Stripe(985+j*21,sy+6,15,14,j<Clamp(RoundToInt(value),1,10)?(n==4?amber:mint):line);
            }
            Stat(0,"Acceleration",(v.thrust-5)*1.5f);Stat(1,"Grip",(v.CornerGrip-11)*3.5f);
            Stat(2,"Agility",v.Agility*1.35f);Stat(3,"Slide stability",v.Stability*2);Stat(4,"Difficulty",v.Difficulty*1.25f);
        }
        for(int i=0;i<Vehicle.All.Length;i++)
        {
            float x=51+i%5*237, y=H-166+i/5*42;
            Plate(x,y,228,38,i==slot?paper:ink);
            if(i==slot)Stripe(x-9,y,5,38,red);
            Type(x+14,y+7,$"{i+1:00}",15,i==slot?ink:mint,40,mono);
            Type(x+51,y+3,Vehicle.All[i].name.ToUpper(),21,i==slot?ink:paper,164,display);
            Field(x,y,228,38,i,6);
        }
        bool showPass=chapter.Won&&!lineup;
        if(showPass)ShiftPass(52,102);
        float viewX=showPass?425:54;
        Plate(viewX,109,217,46,ink);
        Type(viewX+16,119,lineup?"SINGLE VIEW":"FLEET VIEW",18,mint,193,ui);
        Field(viewX,109,217,46,0,5);
        if(!locked){
            Plate(299,H-227,230,46,mint);
            Type(315,H-218,"WORKSHOP",20,ink,210,display);
            Field(299,H-227,230,46,0,8);
            Plate(51,H-227,228,46,red);
            Type(70,H-223,"SELECT CAR   >",25,ink,185,display);
            Field(51,H-227,228,46,0,7);
        }
        else {RectFill(51,H-224,632,46,ink);Type(65,H-217,Unlock(3),20,amber,603,ui);}
        Footer();
    }
    void Records()
    {
        Header("RECORDS    /    SVIT WORKS");
        Type(51,105,"PERSONAL BESTS",57,paper,620,display);
        Plate(785,117,441,59,ink);
        Type(790,129,"<",23,mint,61,mono,TextAnchor.MiddleCenter);
        Type(854,127,Vehicle.All[recordCar].name.ToUpper(),27,paper,292,display,TextAnchor.MiddleCenter);
        Type(1146,129,">",23,mint,61,mono,TextAnchor.MiddleCenter);
        Field(785,117,105,59,-1,4);Field(1100,117,128,59,1,4);
        string[] titles={"DRIVE","BEST","MEDAL","BRONZE","SILVER","GOLD"};
        float[] x={67,430,611,777,937,1080};
        for(int i=0;i<6;i++)Type(x[i],198,titles[i],16,mint,148,mono);
        int n=0;
        for(int i=0;i<entries.Length;i++)
        {
            if(i==1||i==2||i==3||entries[i].id==Chain.Id)continue;
            int id=entries[i].id;
            float step=(H-333)/(entries.Length-4),top=231+step*n++;
            if(n%2==1)RectFill(51,top,1176,step,new Color(1,1,1,.065f));
            Type(67,top+(step-26)/2,entries[i].Name,19,paper,345,ui);
            Type(430,top+(step-23)/2,scores[i]>0?scores[i].ToString("N0"):"—",17,paper,173,mono);
            Type(611,top+(step-23)/2,Award(i),16,amber,150,mono);
            for(int j=0;j<3;j++)Type(x[3+j],top+(step-23)/2,id==10||Ridge.Rival(id)?"—":trial.Goal(id,j).ToString("N0"),16,soft,140,mono);
        }
        Type(54,H-94,Vehicle.All[recordCar].legacy?"Vela tunes share original event bests. Mastery and traffic scores are per car.":"Fixed skies, continuous and traffic practice are unranked.",16,soft,1140,ui);
        Footer();
    }
    void Options()
    {
        Header("SETTINGS    /    "+(page==Page.Guide?"CONTROLS":"DRIVER OPTIONS"));
        if(page==Page.Guide){BindingBoard();return;}
        Type(53,114,"SETTINGS",66,paper,700,display);
        string[] names={"Steering assist","Audio volume","Graphics","Personal ghost","Controls","Valley sky","Practice coach"};
        string[] values={car.assist.ToString("P0"),volume.ToString("P0"),PlayerPrefs.GetInt("eco")==1?"ECO":"HIGH",trial.mastery.showGhost?"ON":"OFF","VIEW",Atmosphere.Names[preset].ToUpper(),coaching?"ON":"OFF"};
        string[] notes={"Adds countersteer to help catch a slide.","Changes all driving and contact sounds.","Eco reduces render resolution and anti-aliasing.","Show your best compatible drive on mastery lines.","View and change driving controls.","Free drive only. Fixed skies are unranked.","Slip target for free practice and school."};
        for(int i=0;i<7;i++){
            float y=209+i*59;bool on=i==focus;
            Plate(51,y,695,54,on?paper:ink);
            if(on)Stripe(745,y,8,54,red);
            Type(74,y+12,names[i].ToUpper(),26,on?ink:paper,361,display);
            Type(436,y+16,i==4?"VIEW    >":"<   "+values[i]+"   >",20,on?ink:mint,263,mono,TextAnchor.MiddleCenter);
            Field(51,y,695,55,i);
            if(i!=4){Field(414,y,151,55,i,2);Field(565,y,176,55,i,3);}
        }
        Type(805,252,"DRIVER NOTES",19,mint,382,mono);
        Paragraph(805,296,410,notes[focus],paper);
        Type(805,398,"FREE DRIVE",19,amber,382,mono);
        Type(805,434,"Traffic adds moving cars and damage.",19,paper,420,ui);
        Type(805,469,Binding(Act.Traffic)+"   Switch traffic on or off",19,paper,423,ui);
        Type(805,506,Binding(Act.Sky)+"   Change the sky",19,paper,423,ui);
        Type(805,543,Binding(Act.Map)+"   Open the map",19,paper,423,ui);
        Footer();
    }
    void Results()
    {
        if(trial.shift.Active){ShiftResult();return;}
        Header("FINISH    /    "+car.spec.name.ToUpper());
        int id=trial.mode;var m=trial.mastery;var road=trial.street;
        if(id==Chain.Id){ChainResult();return;}
        if(Ridge.Rival(id)){DuelResult();return;}
        bool failed=id==10?!road.finished:trial.Ranked?m.failed:id==3&&trial.time<=0;
        Type(51,111,Trials.titles[id].ToUpper(),51,paper,580,display);
        Type(49,184,$"{(int)trial.score:N0}",67,mint,543,mono);
        Type(55,289,failed?"TIME UP   /   NO RECORD":id==10?"WEST QUAY   /   FINISHED":medals[trial.Medal(trial.score)],23,amber,540,display);
        Type(55,335,$"BEST   {scores[selected]:N0}     /     "+(trial.Ranked&&m.newBest?"NEW BEST":$"{(trial.Ranked?m.links:trial.links)} LINKS"),17,soft,552,mono);
        if(award!=null)
            Type(55,369,award,16,mint,535,mono);
        Actions(53,H-313,380,new[]{"RETRY",NextEntry()>=0?"NEXT ROUTE":"ROUTE BOARD","GARAGE","FREE DRIVE"},54);
        if(trial.Ranked)
        {
            Type(635,123,$"SECTORS     /     {m.elapsed:0.00} S",18,mint,570,mono);
            Type(1060,123,"PTS    VS PB",17,soft,160,mono);
            for(int i=0;i<m.splits.Length;i++){
                float y=170+i*30;
                if(i%2==0)RectFill(629,y,599,30,new Color(1,1,1,.06f));
                Type(636,y+2,$"{i+1:00}   {m.line.names[i]}",17,paper,245,ui);
                Type(885,y+2,m.notes[i]??"—",16,mint,143,ui);
                Type(1024,y+3,m.splits[i].ToString(),16,paper,77,mono,TextAnchor.MiddleRight);
                int diff=m.splits[i]-(m.best?.splits[i]??0);
                Type(1110,y+3,m.best==null||i>=m.sector?"—":diff.ToString("+0;-0;0"),16,diff>=0?mint:amber,92,mono,TextAnchor.MiddleRight);
            }
        }
        else{
            Rail(674,173,535);
            Type(675,214,id==10?"INCIDENT REPORT":"MEDAL TARGETS",30,paper,530,display);
            for(int i=0;i<3;i++){
                string name=id==10?new[]{"Pass / style","Contacts / penalty","Power remaining"}[i]:medals[i+1];
                var d=road.damage;
                string val=id==10?new[]{$"{road.passes} / {road.style:0}",$"{d.count} / -{d.cost}",$"{100*(1-d.loss):0}%"}[i]:trial.Goal(i).ToString("N0");
                Type(675,293+i*63,name,21,soft,285,ui);
                Type(964,291+i*63,val,22,mint,231,mono,TextAnchor.MiddleRight);
            }
            if(id==10)Type(675,511,$"{road.ticks/180f:F2} S    /    {road.gate} OF 6 MARKS",18,amber,531,mono);
        }
        Footer();
    }
    void DrawBoard()
    {
        targets.Clear();
        if(page==Page.Map){MapBoard();return;}
        float age=Time.unscaledTime-entered;
        if(page==Page.Home||page==Page.Routes||page==Page.Grid||page==Page.Shift||page==Page.Opening){
            RectFill(-2000,0,2000,H,ink);
            Image(shade,0,0,page==Page.Home?988:1160,H,new Color(.018f,.045f,.055f,.97f));
        }
        else if(page!=Page.Cars)RectFill(-2000,0,5300,H,new Color(.016f,.04f,.061f,page==Page.Pause?.88f:.96f));
        if(page!=Page.Home)RectFill(-2000,0,5300,87,dark);
        switch(page){
            case Page.Home:HomeBoard();break;
            case Page.Shift:case Page.Opening:ShiftBoard();break;
            case Page.Routes:case Page.Grid:Routes();break;
            case Page.Cars:CarBoard();break;
            case Page.Settings:case Page.Guide:Options();break;
            case Page.Records:Records();break;
            case Page.Result:Results();break;
            case Page.Pause:
                Header("PIT LANE   /   "+Trials.titles[trial.mode].ToUpper());
                Type(51,121,"PAUSED",83,paper,610,display);
                Actions(53,256,426,trial.mode==4?new[]{"RESUME","RESTART","WORLD MAP","SETTINGS","MAIN MENU","QUICK PLAY"}:
                    new[]{"RESUME","RESTART",trial.shift.Active?"FIRST SHIFT":"FREE DRIVE","SETTINGS","MAIN MENU"});
                Footer();break;
            case Page.Confirm:
                Header("CONFIRM");
                Type(52,163,pendingAction==QuitAction?"QUIT SIDEWAYS?":"LEAVE THIS RUN?",65,paper,1052,display);
                Type(55,264,pendingAction==QuitAction?"Records and settings are saved.":"This attempt will end without a finish. Your previous records will stay.",21,soft,949,ui);
                Actions(53,362,406,new[]{"CANCEL",pendingAction==QuitAction?"QUIT":"LEAVE RUN"});
                Footer();break;
        }
        if(age<.19f)RectFill(-2000,0,5300,H,new Color(.03f,.06f,.084f,.67f*(1-SmoothStep(0,1,age/.19f))));
    }
}
