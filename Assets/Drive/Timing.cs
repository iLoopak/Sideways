using UnityEngine;
using static UnityEngine.Mathf;
public partial class Drive
{
    static readonly string[] medals={"FINISH","BRONZE","SILVER","GOLD"};
    static readonly string[] tasks={"INITIATE","HOLD","CATCH","LINK","READY"};
    string NextMark(int value)
    {
        int tier=trial.Medal(value);
        return tier==3 ? "GOLD   /   SECURED" : medals[tier+1]+"   "+trial.Goal(tier).ToString("N0")+"    ·    "+(trial.Goal(tier)-value)+" TO GO";
    }
    void School()
    {
        int n=trial.lesson;
        string tip=n switch{
            0=>pad?"RT + steer, tap A above 20 km/h":"Accelerate and turn, tap Space above 20 km/h",
            1=>"Hold 16–58° for 0.7 s with short throttle inputs",
            2=>"Steer against the slide, settle below 7° at speed",
            3=>"Switch to the opposite slide within 1.6 s",
            _=>pad?"A   Start Factory Flow":"Enter   Start Factory Flow"
        };
        RectFill(392,26,496,80,dark);
        Center(32,$"DRIFT SCHOOL     {Min(4,n+1)} / 4     {tasks[n]}",17,mint);
        Center(60,tip,16,paper);
        for(int i=0;i<4;i++) RectFill(392+i*125,103,121,3,i<n?mint:i==n?amber:Color.gray);
        RectFill(936,H-79,316,51,dark);
        Text(949,H-71,$"{Abs(car.angle):0}°   /   "+(pad?"Y  Retry     B  Skip":"R  Retry     F  Skip"),17,paper);
    }
    void Timing()
    {
        var m=trial.mastery;
        var path=m.line;
        int n=m.sector;
        bool before=m.node<=path.clips[n];
        float metres=Max(0,path.lengths[before?path.clips[n]:path.exits[n]]-m.progress);
        RectFill(28,92,246,94,dark);
        RectFill(28,92,4,94,before?amber:mint);
        Text(42,99,$"S{n+1:00}   {path.names[n].ToUpper()}",15,paper,226);
        string aim=before ? (path.direction[n]>0?"LEFT CLIP":"RIGHT CLIP") : "EXIT";
        Text(42,125,m.gap>6?"RETURN TO LINE":$"{aim}    {metres:0} M",18,m.gap>6?amber:mint);
        for(int i=0;i<path.names.Count;i++)
        {
            float w=218f/path.names.Count;
            RectFill(42+w*i,161,w-3,6,i<n?mint:i==n?amber:Color.gray);
        }
        RectFill(975,27,277,125,dark);
        RectFill(975,27,277,4,mint);
        Text(990,36,$"{trial.time:0.0} S    /    { (car.sport?"RS":"240") }",14,mint);
        Text(986,52,m.total.ToString("N0"),32,paper,249,TextAnchor.MiddleRight);
        Text(990,65,"BANK",13,mint);
        Text(990,101,NextMark(m.total),14,amber);
        int tier=trial.Medal(m.total);
        RectFill(990,134,247*Clamp01(m.total/(float)trial.Goal(Min(2,tier))),4,mint);
        RectFill(975,156,277,64,dark);
        RectFill(975,156,4,64,amber);
        if(m.linkFlash>0)RectFill(975,156,277*m.linkFlash/.72f,4,mint);
        Text(991,162,m.contact?"CONTACT    −55%":$"{Abs(car.angle):0}°    /    {(m.linkFlash>0?"LINK +100":m.clipValue>.16f?"CLIP":"SECTOR")}",15,m.linkFlash>0?amber:mint);
        Text(986,176,"+"+m.pending,24,amber,249,TextAnchor.MiddleRight);
        if(m.bankFlash>0 && n>0)
        {
            RectFill(975,224,277,36,dark);
            Text(990,230,$"BANK  +{m.splits[n-1]}   /   {m.notes[n-1]}",15,mint);
        }
        if(m.gap>6 || Vector3.Dot(car.vel,path.points[m.node]-car.pos)<-6)
        {
            var v=path.points[m.node]-car.pos;
            Vector2 dir=new(Vector3.Dot(cam.transform.right,v),-Vector3.Dot(cam.transform.up,v));
            var old=GUI.matrix;
            var pivot=new Vector2(640,H*.5f);
            GUIUtility.RotateAroundPivot(Atan2(dir.y,dir.x)*Rad2Deg,pivot);
            RectFill(769,H*.5f-3,36,6,amber);
            for(int j=0;j<9;j++) RectFill(803+2*j,H*.5f-11+j,2,22-j*2,amber);
            GUI.matrix=old;
        }
        RectFill(878,H-94,374,66,dark);
        Text(893,H-87,$"PB   {m.best?.score??0:N0}     /     {(pad?"RB":"H")}  GHOST {(m.showGhost?"ON":"OFF")}",14,mint);
        Text(893,H-62,pad?"Y   Retry       B   Hub       Menu   Pit lane":"R   Retry       F   Hub       Esc   Pit lane",15,paper);
        // North-up overview. Highlight the current leg, not every route at once.
        RectFill(28,190,157,167,dark);
        float extent=path.id==6? .92f:path.id==5?1.18f:path.id==8?.66f:.86f;
        Vector2 Map(Vector3 v)=>new(106+(v.x-(path.id==5?31:0))*extent,274-(v.z-(path.id==5?29:path.id==6?-11:path.id==8?71:97))*extent);
        for(int i=1;i<path.points.Count;i++)
        {
            var a=Map(path.points[i-1]);var d=Map(path.points[i])-a;
            var old=GUI.matrix;
            GUIUtility.RotateAroundPivot(Atan2(d.y,d.x)*Rad2Deg,a);
            RectFill(a.x,a.y-1.3f,d.magnitude+1,2.6f,i<m.node?mint:i<=path.exits[n]?amber:Color.gray);
            GUI.matrix=old;
        }
        var mark=Map(car.pos);
        RectFill(Clamp(mark.x,32,181)-3,Clamp(mark.y,194,353)-3,7,7,paper);
    }
    void FinishBoard()
    {
        var m=trial.mastery;
        RectFill(-1000,0,3280,H,new Color(.02f,.04f,.07f,.46f));
        int rows=m.splits.Length;
        float height=302+rows*23, top=(H-height)*.5f;
        RectFill(315,top,650,height,dark);
        RectFill(315,top,650,5,mint);
        Text(344,top+22,Trials.titles[trial.mode].ToUpper(),22,paper,460);
        Text(686,top+23,m.failed?"TIME UP":medals[trial.Medal(m.total)],20,amber,246,TextAnchor.MiddleRight);
        Text(344,top+56,m.total.ToString("N0"),42,mint);
        Text(610,top+69,m.newBest?"PERSONAL BEST":"BEST    "+(m.best?.score??0).ToString("N0"),18,paper,322,TextAnchor.MiddleRight);
        Text(344,top+124,m.failed?"Incomplete   /   no record":NextMark(m.total),16,amber);
        Text(682,top+124,$"{m.elapsed:0.00} S    /    {m.links} LINKS",15,mint,250,TextAnchor.MiddleRight);
        float y=top+167;
        Text(344,y,"SECTOR",13,mint);Text(590,y,"RESULT",13,mint);Text(762,y,"PTS",13,mint);Text(866,y,"VS PB",13,mint);
        for(int i=0;i<rows;i++)
        {
            y+=23;
            if(i%2==0)RectFill(337,y,604,22,new Color(.8f,1,1,.065f));
            Text(344,y,$"{i+1:00}    {m.line.names[i]}",14,paper,240);
            Text(590,y,m.notes[i]??"—",14,m.notes[i]=="Clean"||m.notes[i]=="Linked"?mint:amber);
            Text(762,y,m.splits[i].ToString(),14,paper);
            int diff=m.splits[i]-(m.best?.splits[i]??0);
            Text(866,y,m.best==null||i>=m.sector?"—":diff.ToString("+0;-0;0"),14,diff<0?amber:mint);
        }
        if(m.newBest) RectFill(344,top+113,590,2,mint);
        Center(y+42,pad?"Y   Retry       B   Hub       Menu   Routes":"R   Retry       F   Hub       Esc   Routes",18,paper);
        Center(y+78,trial.mode<8 && Mastery.Unlocked?"SVIT WORKS FULL RUN   /   OPEN":"BRONZE  "+trial.Goal(0)+"      SILVER  "+trial.Goal(1)+"      GOLD  "+trial.Goal(2),14,mint);
    }
}
