using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    // Slot names and catalog IDs are permanent save identifiers. Ownership comes
    // from the existing result records, including those earned before this update.
    static readonly string[] categories={"Rear aero","Side skirts","Hood","Wheels","Paint","Vinyl"};
    static readonly string[][] choices={
        new[]{"stock","relay"},new[]{"stock","step"},new[]{"stock","induction"},
        new[]{"stock","forge"},new[]{"stock","ceramic","lagoon","ochre"},new[]{"stock","relayprint","paceprint"}};
    static readonly string[] keys={"relay","sills","hood","wheels","paint","print"};
    static readonly int[] medalsOn={Freight.Id,5,6,7,Freight.Id,Freight.Id};
    static string BuildKey(Vehicle v,int c)=>"svit.work.1."+v.id+"."+keys[c];
    static string CleanKey(Vehicle v)=>"svit.work.clean.1."+v.id;
    bool touched;
    string award;
    void WorkshopResult(){
        var v=car.spec;
        int id=trial.mode;
        var m=trial.mastery;
        award=null;
        if(trial.shift.Private||!trial.Ranked||m.failed||!m.finished||m.sector!=m.splits.Length||trial.Medal(m.total)==0)return;
        if(id==Freight.Id){
            bool fresh=!touched&&PlayerPrefs.GetInt(CleanKey(v))!=1;
            if(fresh){PlayerPrefs.SetInt(CleanKey(v),1);PlayerPrefs.Save();}
            award=fresh?"CLEAN RUN   /   PACE VINYL + REAR AERO":"WORKSHOP   /   REAR AERO AVAILABLE";
        }else if(id>=5&&id<=7)award="WORKSHOP   /   "+categories[id-4].ToUpper()+" AVAILABLE";
    }
    static int ValidScore(Vehicle v,int id)
    {
        var record=Mastery.Read(id,v);
        if(record==null)return 0;
        long sum=0;
        foreach(int n in record.splits){if(n<0)return 0;sum+=n;}
        return sum==record.score?record.score:0;
    }
    bool Own(Vehicle v,int c,int variant)
    {
        if(variant==0)return true;
        if(c==4&&variant<3||c==5&&variant==1)return true;
        int route=medalsOn[c];
        return ValidScore(v,route)>=trial.Goal(route,c==4?1:0) &&
            (c!=5||PlayerPrefs.GetInt(CleanKey(v))==1);
    }
    int[] LoadBuild(Vehicle v)
    {
        var parts=new int[categories.Length];
        for(int i=0;i<parts.Length;i++){
            int n=System.Array.IndexOf(choices[i],PlayerPrefs.GetString(BuildKey(v,i),"stock"));
            if(n>0 && Own(v,i,n))parts[i]=n;
        }
        return parts;
    }
    bool working,owned;
    int category,variant;
    readonly bool[] access=new bool[categories.Length];
    int[] fitted;
    void CycleView(){
        turntable=turntable< -70?-49:turntable< -15?0:turntable<65?99:-110;
        Preview(0);
    }
    Vehicle Subject=>Vehicle.All[slot];
    void Workshop()
    {
        if(Subject==Vehicle.RS&&!trial.Open(3))return;
        working=true;lineup=false;
        fitted=LoadBuild(Subject);
        for(int i=0;i<access.Length;i++)access[i]=Own(Subject,i,1);
        SelectPart(0,1);
    }
    void SelectPart(int c,int n)
    {
        int count=categories.Length+1;
        category=(c+count)%count;
        bool reset=category==categories.Length;
        var build=(int[])fitted.Clone();
        if(reset){variant=0;owned=true;System.Array.Clear(build,0,build.Length);}
        else{
            int length=choices[category].Length;
            variant=(n+length)%length;
            build[category]=variant;
            owned=Own(Subject,category,variant);
        }
        turntable=category switch{0=>-108,1=>-49,3=>-32,5=>30,_=>0};
        ReplaceExhibit(build);
    }
    void ReplaceExhibit(int[] build)
    {
        var old=exhibits[slot];
        old.gameObject.SetActive(false);
        Release(old);
        exhibits[slot]=Model(Subject,true,build).Bake(Subject.name,Paint(Subject));
        exhibits[slot].SetParent(studio,false);
        FinishPaint(exhibits[slot],Subject,build);
        Preview(0);
    }
    void ApplyPart()
    {
        if(!owned||category<fitted.Length&&fitted[category]==variant)return;
        if(category==categories.Length)System.Array.Clear(fitted,0,fitted.Length);
        else fitted[category]=variant;
        for(int i=0;i<fitted.Length;i++)PlayerPrefs.SetString(BuildKey(Subject,i),choices[i][fitted[i]]);
        PlayerPrefs.Save();
        if(Subject==car.spec){
            panels?.Restore();panels=null;
            Body();
        }
    }
    void CloseWorkshop()
    {
        working=false;turntable=0;
        ReplaceExhibit(fitted);
    }
    void WorkBoard()
    {
        Header("GARAGE    /    WORKSHOP");
        bool reset=category==categories.Length;
        bool active=!reset&&fitted[category]==variant;
        string state=reset?"PREVIEW":active?"EQUIPPED":owned?"OWNED":"LOCKED";
        var fit=Mount.For(Subject);
        string name=reset?"FACTORY RESET":variant==0?"STOCK":category switch{
            0=>fit.wing,1=>fit.sill,2=>fit.hood,3=>fit.wheels,
            4=>variant==1?"CERAMIC":variant==2?"LAGOON":"HARVEST",_=>variant==1?"CUTBACK":"PACE NOTES"};
        string goal=reset?"Return all parts on this car to stock.":variant==0?"Original factory equipment.":
            category==4&&variant<3||category==5&&variant==1?"Starter finish   /   Available on every car":
            category==5?"Freight Loop   /   Bronze, zero hits on a new run":
            Trials.titles[medalsOn[category]]+(category==4?"   /   Silver":"   /   Bronze")+"   /   "+trial.Goal(medalsOn[category],category==4?1:0)+" pts";
        Type(53,110,Subject.name.ToUpper(),43,paper,620,display);
        Type(55,176,Subject.textured?"AI-GENERATED BASE   /   TRIPO H2.5":"WORKS SERIES    /    COSMETIC ONLY",16,mint,620,mono);
        Plate(55,H-151,306,47,ink);
        Type(71,H-140,pad?"Y    CHANGE VIEW":"V    CHANGE VIEW",17,mint,288,mono);
        Field(55,H-151,306,47,0,11);
        float y=H*.5f-246;
        RectFill(756,y,474,486,dark);
        Stripe(756,y,5,50,red);
        Type(779,y+15,"PARTS   /   "+Subject.name.ToUpper(),16,mint,417,mono);
        for(int i=0;i<=categories.Length;i++){
            float sy=y+55+i*36;
            bool on=i==category;
            if(on)Plate(781,sy,415,32,paper);
            Type(794,sy+2,i==categories.Length?"RESTORE STOCK":categories[i].ToUpper(),19,on?ink:paper,318,display);
            if(i<categories.Length){
                string code=on?"< "+(variant+1)+"/"+choices[i].Length+" >":fitted[i]>0?"FITTED":access[i]?"OWNED":"LOCKED";
                Type(1083,sy+5,code,14,on?ink:access[i]?mint:soft,96,mono,TextAnchor.MiddleRight);
            }
            Field(778,sy,421,34,i,9);
        }
        RectFill(781,y+313,414,1,line);
        Type(782,y+322,name,27,paper,325,display);
        Type(1083,y+331,state,14,owned?mint:amber,111,mono,TextAnchor.MiddleRight);
        Type(782,y+368,goal,16,owned?paper:amber,429,ui);
        Plate(782,y+410,410,50,owned?red:line);
        Type(799,y+419,reset?"CONFIRM RESET":active?"FITTED":owned?"EQUIP":"PREVIEW ONLY",22,owned?ink:paper,375,display);
        Field(782,y+410,410,50,0,10);
        Footer(pad?"UP / DOWN   PART    LEFT / RIGHT   DESIGN    A   FIT":"UP / DOWN   PART    LEFT / RIGHT   DESIGN    ENTER   FIT");
    }
}
