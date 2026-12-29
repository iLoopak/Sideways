using UnityEngine;
using static UnityEngine.Mathf;

public partial class Drive
{
    FirstShift chapter;
    bool advanced,repeatAttempt;
    int ShiftCount=>chapter.Stage switch {2=>3,4=>5,_=>2};
    int PreviewRace=>page==Page.Opening?FirstShift.Factory:chapter.Stage switch {
        1=>FirstShift.Factory,
        2=>focus==1?Quays.Loop:Freight.Id,
        3=>FirstShift.Summit,
        _=>focus switch {1=>FirstShift.Factory,2=>Freight.Id,3=>Quays.Loop,_=>FirstShift.Summit}
    };
    void StartShift(int id,bool retry=false){
        if(!chapter.Available(id))return;
        advanced=false;repeatAttempt=retry;
        trial.continuous=trial.openRoad=false;
        cam.transform.rotation=Quaternion.Euler(53,-22,0);
        Restart(id,new ShiftRun(id));
        Pose(0);
        targets.Clear();
    }
    void ShiftChoice(){
        if(focus==2){Show(Page.Shift,ShiftCount-1);Cars();return;}
        if(focus==3){Show(Page.Home,5);return;}
        if((focus==0)==FirstShift.Qualified(trial))Show(Page.Shift);
        else StartShift(trial.mode,true);
    }
    // A cut-paper setting sun and ridge, repeated on the title tab and pass.
    Texture2D duskSeal;
    void Seal(float x,float y,float side){
        if(!duskSeal){
            const int n=192;
            duskSeal=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float u=i/191f,v=j/191f;
                float a=u-.5f,b=v-.5f;
                if(a*a+b*b>.245f)continue;
                float hill=.32f+.26f*Abs(u-.51f)*2+.047f*Sin(u*14)+.018f*Sin(u*27);
                Color c=Color.Lerp(red,new Color(1,.83f,.41f),v*v);
                if(v<hill){
                    c=new Color(.18f,.18f,.32f);
                    if(v<.29f-.1f*Sin(u*6))c=ink;
                    float lane=.48f+.18f*Sin(16*v-1.6f);
                    if(v<.345f && Abs(u-lane)<.105f*(.395f-v))c=paper;
                }
                else if(v<.72f && j%14<3)continue;
                pixels[j*n+i]=c;
            }
            duskSeal.SetPixels32(pixels);duskSeal.Apply(true,true);
        }
        Image(duskSeal,x,y,side,side,Color.white);
    }
    void CareerTile(float y){
        bool on=focus==5;
        Plate(398,y,271,111,on?paper:ink);
        RectFill(391,y,5,111,on?red:amber);
        Seal(406,y+24,63);
        Type(476,y+13,"CAREER   /   01",16,on?ink:amber,182,mono);
        Type(475,y+34,"AFTER HOURS",33,on?ink:paper,158,display);
        Type(477,y+79,chapter.Won?"INVITED":chapter.introduced?"RESUME   >":"FIRST SHIFT   >",14,on?ink:mint,176,mono);
        Field(390,y,278,111,5);
    }
    void ShiftPass(float x,float y){
        RectFill(x+5,y+6,347,106,ink);
        RectFill(x,y,347,106,paper);
        RectFill(x,y,9,106,red);
        Seal(x+21,y+15,76);
        Type(x+110,y+8,"AFTER HOURS",14,ink,133,mono);
        Type(x+109,y+25,"FIRST SHIFT",31,ink,139,display);
        Type(x+111,y+72,$"{chapter.net}  /  {chapter.ticks/180f:F3} S",14,ink,140,mono);
        for(int i=0;i<11;i++)RectFill(x+260,y+10*i,2,6,ink);
        Type(x+272,y+4,"01",54,ink,68,display,TextAnchor.MiddleCenter);
        Type(x+266,y+74,"CLUB",14,ink,76,mono,TextAnchor.MiddleCenter);
    }
    void Message(float x,float y,string who,string first,string second=null){
        Color c=who=="IVA"?apricot:who=="RADEK"?violet:mint;
        RectFill(x,y+5,4,second==null?55:85,c);
        Type(x+17,y,who,17,c,460,mono);
        float width=page==Page.Result?491:557;
        Type(x+17,y+25,first,21,paper,width,ui);
        if(second!=null)Type(x+17,y+54,second,21,paper,width,ui);
    }
    void InviteLine(float x,float y){
        Message(x,y,chapter.Speaker,"The guy who ran your brother off? Private crew.",
            chapter.branch==Freight.Id?"I got you on their grid tomorrow. Don't be late.":"Their next race is tomorrow. Come with me.");
    }
    void ShiftBoard(){
        bool intro=page==Page.Opening;
        Header("CAREER    /    FIRST SHIFT");
        if(intro){
            Seal(53,125,108);
            Type(179,111,"AFTER HOURS",94,paper,485,display);
            Type(183,225,"01    /    FIRST SHIFT",20,amber,453,mono);
            Type(53,293,"My brother survived the crash.",32,paper,585,ui);
            Type(53,348,"A driver pushed him off the road in an underground race.",21,paper,596,ui);
            Type(53,382,"I'm racing to find out who. Then I hand him over to the police.",21,paper,596,ui);
            Message(54,443,"DANA","One slot left at the mill. Want it?");
            Actions(53,H-164,420,new[]{"TAKE THE SLOT"});
            Footer(pad?"A   SKIP TO GRID":"ENTER   SKIP TO GRID");
            return;
        }
        int stage=chapter.Stage,id=PreviewRace;
        var entry=entries[Index(id)];
        string name=entry.Name.ToUpper();
        bool duel=id==FirstShift.Summit;
        Type(54,111,stage==4?"01   /   AFTER HOURS     +     INVITED":$"01   /   AFTER HOURS     +     {stage} OF 3",17,amber,561,mono);
        Type(50,137,stage switch{1=>"THE OPEN SLOT",2=>"CHOOSE A CONTACT",3=>"THE CLUB GRID",_=>"YOU'RE IN"},64,paper,588,display);
        if(stage==4){
            InviteLine(54,236);
            Type(55,339,"FIRST WIN   /   "+Vehicle.Find(chapter.car).name.ToUpper()+"   /   "+Trials.titles[chapter.branch].ToUpper(),16,amber,536,mono);
            Actions(53,H-345,475,new[]{"REMATCH   /   SUMMIT DUEL","REPLAY   /   "+Trials.titles[FirstShift.Factory].ToUpper(),"REPLAY   /   "+Trials.titles[Freight.Id].ToUpper(),"REPLAY   /   "+Trials.titles[Quays.Loop].ToUpper(),"GARAGE"},50);
            ShiftPass(866,108);
        }else{
            if(stage==1)Message(54,244,"DANA","Five bends around the mill. Bring it home with bronze.","Pick your car. The Vela 240 is ready if you want it.");
            if(stage==2)Message(54,244,"DANA","Radek's at the sidings. Iva's across the water.","You only need one of them to vouch for you.");
            if(stage==3)Message(54,244,chapter.Speaker,"Ten gates. Thirty seconds. Stay within seven of first.","Bring back some style. I want to see you beat us.");
            Type(54,356,stage switch{1=>"CLASSIC   /   RECORDS + WORKSHOP",2=>"BRONZE ON EITHER LINE   /   CAREER ONLY",_=>"CLUB   /   CAREER ONLY"},16,mint,568,mono);
            string[] rows=stage==2?new[]{"RADEK    /    "+Trials.titles[Freight.Id].ToUpper(),"IVA    /    "+Trials.titles[Quays.Loop].ToUpper(),"GARAGE"}:new[]{"START    /    "+name,"CHANGE CAR"};
            Actions(53,H-105-rows.Length*62,478,rows,62);
            if(!duel)Diagram(id);
            else{
                Plate(908,114,315,93,ink);
                Type(926,124,"IVA     /   PICO 13",20,apricot,265,mono);
                Type(926,159,"RADEK   /   VELA RS",20,violet,265,mono);
            }
        }
        float top=H-230;
        RectFill(637,top,591,146,dark);
        RectFill(637,top,6,146,amber);
        Type(661,top+9,entry.place.ToUpper()+"    /    "+Atmosphere.Names[new ShiftRun(id).Light].ToUpper(),16,mint,548,mono);
        Type(660,top+37,name,36,paper,277,display);
        Type(940,top+48,duel?"CLUB  /  WIN ON STYLE":$"BRONZE   {trial.Goal(id,0):N0}",18,amber,260,mono,TextAnchor.MiddleRight);
        Type(661,top+91,duel?"Positive style required. Highest net wins. Time breaks ties.":entry.brief,18,paper,546,ui);
        Type(661,top+118,car.spec.name.ToUpper()+(id==FirstShift.Factory?"   /   CLASSIC":"   /   CAREER ONLY"),15,soft,545,mono);
        Footer(pad?"D-PAD   CHOOSE      A   CONFIRM":"ARROWS   CHOOSE      ENTER   CONFIRM");
    }
    string Verdict(){
        var r=trial.duel;var p=r.You;var first=r.At(1);var second=r.At(2);
        if(p.finish==0)return p.reason=="Time"?(r.deadline<r.Cap?"Outside the seven-second finish window.":"The 30-second cutoff expired.") :
            p.reason=="Stalled"?"Seven seconds without forward progress.":p.reason+"  /  "+p.gate+" gates cleared.";
        if(p.Score==0)return "A finish needs positive net style.";
        if(second.finish==0)return "Only one driver finished in time.";
        var other=first==p?second:p;
        if(first.Score==other.Score)return first.finish==other.finish?"Style and time tied. Grid order decided it.":"Style tied. "+first.name+" crossed first.";
        int gap=first.Score-other.Score;
        string opponent=other.id==1?"Iva":"Radek";
        return first==p?$"You beat {opponent} by {gap} style points.":$"{(first.id==1?"Iva":"Radek")} beat you by {gap} style points.";
    }
    void ShiftResult(){
        var m=trial.mastery;var r=trial.duel;
        bool duel=trial.mode==FirstShift.Summit,ok=FirstShift.Qualified(trial);
        Header("AFTER HOURS    /    "+Trials.titles[trial.mode].ToUpper());
        string title=duel?(ok?"CLUB WIN":r.You.finish==0?"DNF":"OUTSCORED"):m.failed?"TIME UP":ok?medals[trial.Medal(m.total)]:"BELOW BRONZE";
        Type(52,109,title,64,ok?paper:amber,540,display);
        Type(54,205,duel?$"{r.You.Score:N0} NET   /   {r.You.gate} GATES":$"{m.total:N0} PTS   /   {m.sector} SECTORS   /   {m.elapsed:F2} S",20,mint,524,mono);
        Type(55,245,duel?Verdict():m.failed?"Finish all five sectors before time runs out.":!ok?$"{trial.Goal(0)-m.total} points short of bronze.":award??"Career line complete.",20,paper,531,ui);
        if(advanced){
            if(duel)InviteLine(53,291);
            else if(trial.mode==FirstShift.Factory)Message(53,291,"DANA","That's one. Now show them it wasn't luck.");
            else if(trial.mode==Freight.Id)Message(53,291,"RADEK","All five at the depot. I saved you a spot on the hill.");
            else Message(53,291,"IVA","Both bridges, all five sectors. Race us on the hill.");
        }else if(!ok&&duel&&!repeatAttempt)Message(53,291,chapter.Speaker,r.You.finish==0?"Get to the line. I'll wait up top.":"Try the bends again. That's where we count style.");
        if(duel){
            DuelTable();
            if(ok)ShiftPass(595,465);
        }else{
            Type(638,129,"SECTOR    /    STYLE",18,mint,520,mono);
            for(int i=0;i<m.splits.Length;i++){
                float y=175+i*47;
                RectFill(636,y,591,42,dark);
                Type(648,y+7,$"{i+1:00}   {m.line.names[i]}",19,paper,252,ui);
                Type(910,y+9,m.notes[i]??"—",16,soft,151,mono);
                Type(1050,y+8,i<m.sector?m.splits[i].ToString():"—",18,mint,153,mono,TextAnchor.MiddleRight);
            }
            Type(640,437,trial.shift.Private?"CAREER ONLY   /   CLASSIC RECORDS UNCHANGED":m.newBest?"NEW CLASSIC BEST   /   GHOST SAVED":"CLASSIC   /   FACTORY FLOW",17,amber,575,mono);
        }
        string next=chapter.Won?"INVITATION":chapter.Stage==2?"CONTACTS":chapter.Stage==3?"CLUB GRID":"FIRST SHIFT";
        string again=duel?"REMATCH":"RETRY";
        Actions(53,H-307,421,new[]{ok?next:again,ok?again:next,"GARAGE","MAIN MENU"},53);
        Footer(pad?"A   SELECT      Y   RETRY      B   HUB":"ENTER   SELECT      R   RETRY      F   HUB      ESC   CAREER",false);
    }
}
