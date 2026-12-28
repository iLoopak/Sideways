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
        if(label.font==mono && label.CalcSize(new GUIContent(s)).x>width)label.font=ui;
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
        if(Ridge.Rival(id))DuelHud();
        if(trial.street.active){StreetHud();return;}
        if (trial.Ranked && !trial.results) Timing();
        else if (id == 9) School();
        else if (!trial.Ranked && !Ridge.Rival(id)) LegacyScore(id);
        RectFill(28, H - 104, 193, 76, dark);
        Type(41,H-101,(car.speed*3.6f).ToString("000"),36,paper,84,mono);
        Text(128, H - 84, "KM/H", 14, mint);
        Text(181, H - 93, Vector3.Dot(car.forward, car.vel) < -.2f ? "R" : (gear + 1).ToString(), 23, amber);
        for (int i = 0; i < 19; i++)
            RectFill(43 + i * 8.6f, H - 48, 6.6f, 6, i > rpm / 10 ? Color.gray : i > 14 ? amber : mint);
        if ((trial.Ranked || id == 9 || Ridge.Rival(id)) && !pause) return;
        bool compact = id==4 && !pause && car.speed>5 && trial.FreeTime>8;
        if(!compact)
        {
        RectFill(716, H - 68, 536, 40, dark);
        Text(731, H - 59, pad ? "RT / LT   Drive     A   Slide     Y   Retry     B   Hub     Menu   Pause" : "WASD   Drive     SPACE   Slide     R   Retry     F   Hub     ESC   Pause", 14, paper, 512);
        }
        if (id == 4 && !pause)
        {
            if(car.pos.x < -38 && car.pos.x > -97 && Abs(car.pos.z)<26){
                RectFill(28,94,246,29,dark);
                Type(42,98,car.pos.x > -81?"WEST   /   FREIGHT LOOP":car.pos.z>0?"01   /   NORTH SIDING":"02   /   SOUTH SIDING",15,amber,226,mono);
            }
            if(!compact || trial.continuous)
            {
            RectFill(236, H - 77, 302, 49, dark);
            if (trial.continuous)
            {
                int t = (int)trial.practiceSeconds;
                Text(250, H - 71, $"{t / 60:00}:{t % 60:00}     /     {trial.practiceMetres / 1000:0.00} KM", 15, paper);
                Text(250, H - 52, $"{trial.links}   TRANSITIONS", 13, mint);
            }
            else
            {
                Text(250, H - 71, pad ? "Menu   Pause" : "1–4   Events      5–8   Mastery", 14, paper);
                Text(250, H - 52, pad ? "Pause to change route" : "9   Drift school     H   Ghost", 13, mint);
            }
            RectFill(236, H - 102, 302, 24, dark);
            Text(250, H - 100, (pad ? "LB" : "G") + (trial.continuous ? "   Enable drive-in events" : "   Continuous practice"), 13, paper);
            }
            if(!compact){
                RectFill(236,H-129,346,26,dark);
                Text(250,H-127,pad?"X   Traffic practice     Menu   Pause":"T   Traffic practice     0   Riverside Traffic",13,mint);
            }
        }
    }
    void SkyPanel(){
        var s=Atmosphere.Sample(preset,skyTicks);
        int minutes=(int)(s.hour*60);
        RectFill(419,27,442,61,dark);
        Type(435,34,$"{minutes/60:00}:{minutes%60:00}   {s.Weather}    /    "+Atmosphere.Names[preset].ToUpper(),15,paper,410,mono);
        string hint=(pad?"D-PAD RIGHT":"C")+"   SKY    /    "+(preset==0?"LIVE":"FIXED");
        if(!trial.continuous&&!trial.openRoad){
            float nearest=30;
            for(int i=0;i<Trials.gates.Length;i++){
                var d=Trials.gates[i]-car.pos;
                if(d.magnitude>=nearest)continue;
                nearest=d.magnitude;
                float a=DeltaAngle(car.heading*Rad2Deg,Atan2(d.x,d.z)*Rad2Deg);
                string cue=Abs(a)>128?"BEHIND":Abs(a)<24?"AHEAD":a>0?"RIGHT":"LEFT";
                hint=$"{Trials.titles[i].ToUpper()}   {cue} {nearest:0} M   /   "+(trial.Open(i)?"DRY DAY":"LOCKED");
            }
        }
        int entry=RidgeEntry();
        if(entry>=0)hint=(pad?"D-PAD UP":"E")+(Quays.Event(entry)?"   "+Trials.titles[entry].ToUpper():entry==Ridge.Works?"   KILN ROAD":"   PINE DIVIDE / RIDGE DUEL")+"   •   DRY DAY";
        Type(435,60,hint,14,mint,411,mono);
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
            Center(68, Trials.tips[id], 15, mint);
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
