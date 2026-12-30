using UnityEngine;
using static UnityEngine.Mathf;
public partial class Drive
{
    static readonly Color dark = new(.013f, .029f, .046f, .925f), mint = new(.36f, 1, .82f), amber = new(1, .71f, .22f), paper = new(1, .98f, .92f);
    GUIStyle label;
    float H;
    void RectFill(float x, float y, float w, float h, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
    void Text(float x, float y, string s, int size, Color c, float width = 370, TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = true)
    {
        label.fontSize = size;
        label.font=!string.IsNullOrEmpty(s) && char.IsDigit(s[0]) && (size>=20 || s.Contains(" s"))?mono:ui;
        label.fontStyle=FontStyle.Normal;
        label.alignment = anchor;
        label.normal.textColor = c;
        measureLabel.text=s;
        if(label.font==mono && label.CalcSize(measureLabel).x>width)label.font=ui;
        GUI.Label(new Rect(x, y, width, size * 1.52f), s, label);
    }
    void Center(float y, string s, int n, Color c) => Text(0, y, s, n, c, 1280, TextAnchor.MiddleCenter);
    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || valley == null)
            return;
        label ??= new GUIStyle(GUI.skin.label) { wordWrap = false, padding = new RectOffset(0, 0, 0, 0) };
        float scale = Min(Screen.width / 1280f, Screen.height / 720f);
        H = Screen.height / scale;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
        if(page!=Page.Drive){DrawBoard();return;}
        targets.Clear();
        int id=trial.mode;
        RectFill(28,27,246,61,dark);
        Stripe(28,27,5,39,red);
        Logo(54,37,137);
        for(int i=0;i<2;i++)RectFill(241+7*i,40,4,13,paper);
        Type(54,60,id==8?"SVIT WORKS FULL RUN":trial.continuous && id==4?"CONTINUOUS":Trials.titles[id].ToUpper(),14,mint,222,mono);
        if(id==4)SkyPanel();
        if(coaching && (id==4&&!trial.openRoad||id==9)){
            RectFill(28,143,246,52,dark);
            Type(43,149,$"SLIP   {Abs(car.angle):0}°   /   16–58°",15,paper,216,mono);
            RectFill(43,175,216,4,line);
            RectFill(81,175,101,4,mint);
            RectFill(43+216*Clamp01(Abs(car.angle)/90)-2,171,4,12,amber);
        }
        if(id==Chain.Id)ChainHud();
        else if(Ridge.Rival(id))DuelHud();
        if(trial.street.active){StreetHud();if(id==4)RoadHud();return;}
        if (trial.Ranked && !trial.results) Timing();
        else if (id == 9) School();
        else if (!trial.Ranked && !Ridge.Rival(id)) LegacyScore(id);
        RectFill(28, H - 104, 193, 76, dark);
        Type(41,H-101,(car.speed*3.6f).ToString("000"),36,paper,84,mono);
        Text(128, H - 84, "KM/H", 14, mint);
        Text(181, H - 93, Vector3.Dot(car.forward, car.vel) < -.2f ? "R" : (gear + 1).ToString(), 23, amber);
        for (int i = 0; i < 19; i++)
            RectFill(43 + i * 8.6f, H - 48, 6.6f, 6, i > rpm / 10 ? Color.gray : i > 14 ? amber : mint);
        if(id==4)RoadHud();
        else if(id<4)EventBar();
    }
    void EventBar(){
        KeyButton(687,H-74,166,Binding(Act.Retry),"Retry",32);
        KeyButton(861,H-74,199,Binding(Act.Return),"Free drive",33);
        KeyButton(1068,H-74,184,pad?"Menu":"Esc","Pause",34);
    }
    void RoadHud(){
        KeyButton(28,96,246,Binding(Act.Map),"World map",30,true);
        if(near>=0){
            bool stopped=car.speed<=.6f;
            if(stopped&&!coaching&&!trial.openRoad)KeyButton(28,147,246,pad?"Menu":"Esc","Pause",34);
            RectFill(318,H-115,646,88,ink);
            RectFill(318,H-115,5,88,amber);
            Type(341,H-108,entries[near].Name.ToUpper(),30,paper,368,display);
            bool shared=localCount>1&&waypoint!=near;
            Type(341,H-66,shared?"Multiple starts   /   Select on map":!accessible[near]?"Locked   /   Check requirement":waypoint==near?"Waypoint reached":"Event start   /   Dry day",18,mint,360,ui);
            KeyButton(707,H-94,239,Binding(Act.Enter),!stopped?"Stop to enter":shared?"Choose start":accessible[near]?"View grid":"View lock",31,stopped,stopped);
        }else if(car.speed<5){
            if(waypoint<0&&car.speed<.6f&&trial.FreeTime<16){
                string keys=Binding(Act.Gas)+" / "+Binding(Act.Brake);
                RectFill(286,H-131,436,47,ink);
                Type(301,H-121,keys+"   Drive & brake      "+Binding(Act.Slide)+"   Handbrake",19,paper,413,ui);
            }
            KeyButton(275,H-74,207,Binding(Act.Traffic),trial.openRoad?"Traffic off":"Traffic on",43);
            if(!trial.openRoad)KeyButton(495,H-74,242,Binding(Act.Practice),trial.continuous?"Find events":"Continuous",46);
            KeyButton(750,H-74,192,pad?"Menu":"Esc","Pause",34);
        }
        if(trial.continuous){
            int t=(int)trial.practiceSeconds;
            RectFill(28,208,246,65,dark);
            Type(43,213,$"{t/60:00}:{t%60:00}   {trial.practiceMetres/1000:0.00} km",18,paper,219,mono);
            Type(43,239,$"{trial.links} transitions",18,mint,219,ui);
        }
        Navigator();
    }
    void SkyPanel(){
        var s=Atmosphere.Sample(preset,skyTicks);
        int minutes=(int)(s.hour*60);
        RectFill(388,27,504,61,dark);
        Type(402,43,$"{minutes/60:00}:{minutes%60:00}   {s.Weather}    /    "+Atmosphere.Names[preset],19,paper,302,ui);
        KeyButton(712,34,170,Binding(Act.Sky),"Sky",44);
    }
    void LegacyScore(int id)
    {
        RectFill(1044, 27, 208, 75, dark);
        Text(1060, 36, id==4&&(preset!=0||trial.continuous)?"UNRANKED":"BEST   " + trial.Best(id).ToString("N0"), 13, mint);
        Text(1056, 51, ((int)trial.score).ToString("N0"), 30, paper, 177, TextAnchor.MiddleRight);
        if (id < 4)
        {
            RectFill(402, 27, 476, 77, dark);
            Type(402,30,trial.time.ToString("0.0")+" s",23,trial.time<6?amber:paper,476,mono,TextAnchor.MiddleCenter);
            Center(66, Trials.tips[id], 18, mint);
            RectFill(402, 101, 476 * Clamp01(trial.score / trial.Goal(2)), 3, amber);
            for (int i = 0; i < 3; i++)
                RectFill(401 + 475f * trial.Goal(i) / trial.Goal(2), 97, 3, 7, paper);
        }
        if (id < 4)
        {
            int tier = trial.Medal(trial.score);
            RectFill(1044, 27, 208, 3, tier == 3 ? amber : tier == 2 ? paper : tier == 1 ? new Color(.85f, .48f, .23f) : mint);
            Text(1155, 36, tier == 3 ? "GOLD" : new[] { "B  ", "S  ", "G  " }[tier] + trial.Goal(tier), 13, amber, 80, TextAnchor.MiddleRight);
        }
        if (trial.grace > 0)
        {
            RectFill(1044, 102, 208, 33, dark);
            Text(1059, 105, Abs(car.angle).ToString("0") + "°    /    ×" + (1 + trial.chain * .35f).ToString("0.0"), 16, amber);
            RectFill(1044, 133, 208 * trial.grace / 1.45f, 2, mint);
        }
        if (trial.notice > 0)
        {
            RectFill(466, 119, 348, 34, dark);
            Center(123, trial.flash, 17, amber);
        }
    }
}
