using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    Transform raceRoot;
    readonly Transform[] opponents=new Transform[3];
    readonly Transform[,] shoes=new Transform[3,4];
    readonly float[] rotation=new float[3];
    readonly Color apricot=new(1,.47f,.21f),violet=new(.76f,.64f,1);
    Color DriverInk(int id)=>id==0?mint:id==1?apricot:violet;

    void SetDuel()
    {
        if(raceRoot)raceRoot.gameObject.SetActive(trial.mode==11);
        if(trial.mode!=11)return;
        if(!raceRoot)
        {
            raceRoot=new GameObject("Summit Duel").transform;
            for(int i=1;i<=2;i++)
            {
                var driver=trial.duel.grid[i];var v=driver.m.spec;
                var b=new MeshBatch();
                b.Load(v==Vehicle.RS?"VelaRS":v.body,V.zero,racing:i==1?0xff6419:0x9951ed);
                var body=opponents[i]=b.Bake(driver.name,valley.solid);
                body.SetParent(raceRoot,false);
                for(int j=0;j<4;j++)
                {
                    b.Load(RimAsset(v),V.zero);
                    var t=shoes[i,j]=b.Bake(v.name,valley.solid);
                    t.SetParent(body,false);t.localPosition=v.Wheel(j);
                }
            }
            var paint=new MeshBatch();
            for(int k=-1;k<Duel.marks.Length;k++)
            {
                int z=k<0?194:Duel.marks[k];float x=Duel.Line(z);
                bool apex=Duel.Apex(k),finish=k==9;
                int color=apex?0xffae24:0x50f1cd;
                V P(float dx,float dz)=>Valley.P(x+dx,z+dz,.063f);
                for(int j=-10;j<10;j++)
                    paint.Segment(finish && (j&1)==0?0x101c27:finish?0xffeddb:color,
                        P(j*.53f,0),P((j+1)*.53f,0),finish?.57f:.15f);
                if(apex)
                {
                    float c=Duel.Target(k)-x;
                    for(int j=-1;j<=1;j++)for(int s=-1;s<=1;s+=2)
                        paint.Segment(color,P(c+s*1.1f,j*.77f+.22f),P(c,j*.77f-.22f),.2f);
                }
                if(k<0)
                    for(int j=-1;j<=1;j++)paint.Segment(0xffeddb,P(j*3.42f-.89f,2),P(j*3.42f+.89f,2),.24f);
                if(finish||apex)for(int s=-1;s<=1;s+=2)
                {
                    paint.Box(0x18202c,P(s*5.88f,0),.105f,2.7f,.105f);
                    paint.Box(color,P(s*5.88f,0)+V.up*1.22f,.13f,1.52f,.67f);
                }
            }
            paint.Bake("Timing stripes",valley.solid,false).SetParent(raceRoot,false);
        }
        rotation[1]=rotation[2]=0;
        DuelFrame();
    }
    void DuelFrame()
    {
        for(int i=1;i<3;i++)
        {
            var d=trial.duel.grid[i];Motor m=d.m;
            var t=opponents[i];
            t.gameObject.SetActive(d.reason=="");
            t.SetPositionAndRotation(Valley.P(m.pos.x,m.pos.z,.037f),
                Quaternion.Euler(-Atan(Valley.Slope(m.pos.z))*Rad2Deg,0,0)*Quaternion.Euler(0,m.heading*Rad2Deg,0));
            rotation[i]+=Time.deltaTime*V.Dot(m.forward,m.vel)*Rad2Deg/m.spec.radius;
            for(int j=0;j<4;j++)shoes[i,j].localRotation=Quaternion.Euler(0,j<2?m.lockAngle*Rad2Deg:0,0)*Quaternion.Euler(rotation[i],0,0);
            if(!d.Done && Abs(m.angle)>14 && m.speed>6 && Time.frameCount%2==0)
            {
                var puff=new ParticleSystem.EmitParams{position=shoes[i,2+Time.frameCount/2%2].position,
                    startSize=.55f,startLifetime=.65f,startColor=new Color(.9f,.93f,1,.48f)};
                mist.Emit(puff,1);
            }
        }
    }
    void DuelCard()
    {
        RectFill(580,112,648,200,dark);
        Stripe(580,112,7,48,red);
        Type(610,128,"01   /   SUMMIT     •     3 CARS     •     30 S LIMIT",17,mint,590,mono);
        Type(610,166,"IVA    /    13    PICO",22,apricot,270,display);
        Type(883,166,"RADEK    /    71    VELA RS",22,violet,331,display);
        Type(610,212,"Finish within 7 s of the leader and before 30 s.",19,paper,595,ui);
        Type(610,251,"Link slides through amber clips. Causing contact costs style.",18,soft,590,ui);
    }
    void DuelHud()
    {
        var r=trial.duel;var p=r.You;
        int gate=Min(p.gate,9);
        bool apex=Duel.Apex(gate);
        float left=(r.deadline-Max(0,r.ticks))/180f;
        RectFill(28,92,246,92,dark);
        Type(43,99,$"SECTOR {Min(3,gate/3+1)}   /   {p.gate:00} OF 10",16,soft,224,mono);
        string next=gate==9?"FINISH":apex?"CLIP":"GATE";
        Type(43,134,p.Done?p.finish>0?"QUALIFIED":"DNF":$"{next}   {Max(0,p.m.pos.z-Duel.marks[gate]):0} M",22,apex?amber:mint,222,display);
        RectFill(976,27,276,155,dark);
        Type(993,38,"LIVE    /    NET STYLE",16,soft,249,mono);
        for(int i=1;i<=3;i++)
        {
            var d=r.At(i);float y=40+i*32;
            Type(992,y,$"{i}   {d.name}"+(d.finish>0?"  Q":d.Done?"  ×":""),18,DriverInk(d.id),171,mono);
            Type(1164,y,d.Score.ToString(),18,paper,69,mono,TextAnchor.MiddleRight);
        }
        RectFill(440,27,400,72,dark);
        Type(448,34,r.deadline<Duel.Limit?"FINISH WINDOW":"TIME LEFT",15,soft,384,mono,TextAnchor.MiddleCenter);
        Type(448,53,$"{left:0.00} S",24,left<7?amber:paper,384,mono,TextAnchor.MiddleCenter);
        if(r.ticks<=0 || p.Done)
        {
            RectFill(402,136,476,89,dark);
            string label=r.ticks<=0?$"GRID    /    {Min(3,1-r.ticks/180)}":p.finish>0?"QUALIFIED   /   "+p.Score:"DNF   /   "+p.reason.ToUpper();
            Type(402,145,label,34,mint,476,display,TextAnchor.MiddleCenter);
            Type(402,192,p.Done?"Waiting for the field":"STYLE FIRST    /    TIME BREAKS TIES",16,paper,476,mono,TextAnchor.MiddleCenter);
        }
        else
        {
            RectFill(923,H-102,329,72,dark);
            Type(940,H-93,$"{Abs(car.angle):0}°   /   {p.clips} CLIPS   {p.links} LINKS",16,soft,300,mono);
            Type(940,H-62,p.stale>360?$"STALLED   {7-p.stale/180} S":r.ticks<110?"GO":p.flash>r.ticks?p.note:$"STYLE    {p.Score}",18,amber,295,mono);
        }
    }
    void DuelResult()
    {
        var r=trial.duel;var p=r.You;var winner=r.At(1);
        bool won=winner.finish>0 && winner.Score>0;
        Type(52,119,"SUMMIT DUEL",54,paper,512,display);
        Rail(52,207,396);
        Type(52,234,won?winner.name+"   /   WINNER":"NO WINNER",39,mint,530,display);
        Type(54,306,$"{Duel.levels[r.level].ToUpper()}   /   BEST {scores[selected]}"+(trial.duelBest?"   NEW BEST":""),17,amber,518,mono);
        Actions(53,H-313,380,new[]{"RETRY","NEXT ROUTE","GARAGE","MAIN MENU"},54);
        Type(594,133,"FINAL CLASSIFICATION",32,paper,612,display);
        Type(634,194,"DRIVER",16,soft,124,mono);
        Type(763,194,"STYLE",16,soft,86,mono);
        Type(867,194,"COST",16,soft,80,mono);
        Type(958,194,"NET",16,soft,80,mono);
        Type(1035,194,"FINISH",16,soft,181,mono,TextAnchor.MiddleRight);
        for(int i=1;i<=3;i++)
        {
            var d=r.At(i);float y=231+68*i-68;
            RectFill(586,y,642,61,dark);
            Stripe(586,y,5,61,DriverInk(d.id));
            Type(634,y+17,(d.finish>0?i+"   ":"–   ")+d.name,18,DriverInk(d.id),128,mono);
            Type(763,y+17,RoundToInt(d.bank).ToString(),18,paper,86,mono);
            Type(867,y+17,d.cost==0?"—":"−"+d.cost,18,soft,80,mono);
            Type(958,y+17,d.Score.ToString(),18,mint,80,mono);
            Type(1035,y+17,d.finish>0?$"{d.finish/180f:F3} s":"DNF "+d.reason,16,d.Done&&d.finish==0?amber:paper,181,mono,TextAnchor.MiddleRight);
        }
        Type(592,467,"Finish in time. Highest net style wins, then fastest time.",18,paper,637,ui);
        Type(592,505,$"YOUR RUN    /    {p.clips} CLIPS    {p.links} LINKS    {p.hits} PENALTIES",16,soft,638,mono);
        Footer("SELECT   CONFIRM       /       RETRY   R OR Y       /       BACK   HOME",false);
    }
}
