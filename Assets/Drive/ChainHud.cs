using UnityEngine;
using static UnityEngine.Mathf;

public partial class Drive
{
    void ChainCard(){
        RectFill(580,112,648,227,dark);
        Stripe(580,112,7,48,amber);
        Type(607,124,"FIRST TO FINISH    /    10 GATES    /    60 S",23,mint,590,mono);
        Type(609,169,"Slide to charge. Press "+Binding(Act.Traffic)+" when lit. Misses cost charge.",20,paper,595,ui);
        Type(608,212,"Gallery   /   2 bars     Lower the bridge. Take the short road right.",19,mint,593,ui);
        Type(608,247,"Bell Bend   /   1 bar     Rocks fall on the right. Keep left.",19,amber,598,ui);
        Type(608,290,"Finish within 7 s of first. Style only fills your meter.",19,paper,587,ui);
    }
    void ChainHud(){
        var a=trial.arcade;var r=trial.duel;var p=r.You;int now=r.ticks;
        float left=Max(0,r.deadline-Max(0,now))/180f;
        RectFill(28,92,246,74,dark);
        Type(42,98,$"GATE  {p.gate:00} / 10",19,soft,222,mono);
        Type(42,125,(r.deadline<r.Cap?"CUTOFF  ":"TIME  ")+left.ToString("0.0")+" s",21,left<7?amber:paper,220,mono);
        RectFill(993,27,259,132,dark);
        for(int i=1;i<=3;i++){
            var d=a.At(i);
            float y=35+38*(i-1);
            if(d.id==0)Stripe(994,y,5,32,mint);
            Type(1014,y,i+"   "+d.name,22,DriverInk(d.id),134,display);
            Type(1133,y+1,d.finish>0?"IN":d.Done?"DNF":d.id==0?"":$"{p.m.pos.z-d.m.pos.z:+0;-0;0} m",18,soft,101,mono,TextAnchor.MiddleRight);
        }
        if(now<=0||p.Done){
            RectFill(382,34,518,95,dark);
            Type(382,40,p.Done?(p.finish>0?"FINISHED   /   P"+a.Place(p):p.reason):"CHAIN REACTION    /    "+Min(3,1-now/180),34,mint,518,display,TextAnchor.MiddleCenter);
            Type(382,92,p.Done?"Waiting for the field":"Finish first. Hold a slide to charge.",19,paper,518,ui,TextAnchor.MiddleCenter);
        }
        EventBar();
        RectFill(28,173,246,74,ink);
        Type(43,179,"CHARGE",18,paper,105,mono);
        Type(147,179,a.charge>=2?"FULL":now>0&&now<a.ready?$"{(a.ready-now)/180f:0.0} s":$"{a.charge:0.0} / 2",18,amber,110,mono,TextAnchor.MiddleRight);
        for(int i=0;i<2;i++){
            float x=43+110*i;
            RectFill(x,215,104,17,legend);
            float t=Clamp01(a.charge-i);
            if(t>0)RectFill(x,215,104*t,17,t>=1?(i==0?amber:mint):soft);
        }
        if(now<=0||p.Done)return;
        var scene=a.Next;
        bool active=a.Age>=0 && a.Age<a.last.impact+310;
        if(active)scene=a.last;
        if(scene==null)return;
        bool cut=scene==a.gallery;
        bool waiting=!active&&a.Distance>scene.early;
        string text=cut?"LIFT BRIDGE   /   2":"BELL BEND   /   1";
        if(active){
            float remaining=(scene.impact-a.Age)/180f;
            text=remaining>0?(cut?"LOWERING":"ROCKFALL")+$"   {remaining:0.00} s":
                cut?"BRIDGE DOWN":a.self>0?"IMPACT":a.hits>0?"RIVAL HIT":"ROCKFALL";
        }
        RectFill(992,167,260,active||waiting?84:132,ink);
        Type(1007,175,text,22,cut?mint:amber,233,display);
        string sub=active?(cut?"Right at the fork":"Clear lane · left"):
            waiting?$"{a.Distance:0} m   /   "+(a.charge>=scene.cost?"Charged":"Drift to fill"):a.CanFire?(cut?"Right at the fork":"Drop on right"):"Not enough charge";
        Type(1007,209,sub,19,paper,230,ui);
        if(!active&&!waiting)KeyButton(1005,244,233,Binding(Act.Traffic),cut?"Drop bridge":"Rockfall",49,true,a.CanFire);
        if(active&&a.Age<scene.impact)
            RectFill(992,246,260*a.Age/(float)scene.impact,5,amber);
    }
    void ChainResult(){
        var a=trial.arcade;var r=trial.duel;var p=r.You;
        Type(52,119,"CHAIN REACTION",55,paper,518,display);
        Rail(52,207,396);
        bool win=p.finish>0&&a.Place(p)==1;
        Type(52,231,p.finish==0?"DNF    /    "+p.reason.ToUpper():win?"VICTORY":"FINISHED   /   P"+a.Place(p),44,win?mint:amber,518,display);
        Type(54,306,Chain.Fields[a.field].ToUpper()+"    /    "+p.gate+" OF 10 GATES",19,soft,500,mono);
        Actions(53,H-313,380,new[]{"RETRY","QUICK PLAY","GARAGE","FREE DRIVE"},54);
        Type(594,133,"FINISH ORDER",36,paper,620,display);
        for(int i=1;i<=3;i++){
            var d=a.At(i);float y=213+(i-1)*67;
            RectFill(586,y,642,60,dark);Stripe(586,y,5,60,DriverInk(d.id));
            Type(612,y+10,(d.finish>0?"0"+i:"—")+"    "+d.name,26,DriverInk(d.id),256,display);
            Type(862,y+13,d.finish>0?$"{d.finish/180f:F3} s":"DNF   /   "+d.reason,20,paper,338,mono,TextAnchor.MiddleRight);
        }
        Type(591,448,$"{a.shots} TRIGGERS   /   {a.hits} RIVAL HITS   /   {a.self} SELF",19,amber,630,mono);
        Type(591,492,$"{p.slide:0.0} m controlled drift    /    "+(a.branches[0]==1?"Gallery":"Main road")+$"    /    {a.Misses} "+(a.Misses==1?"miss":"misses"),20,soft,634,ui);
        Footer();
    }
}
