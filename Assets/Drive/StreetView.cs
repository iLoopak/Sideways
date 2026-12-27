using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    Transform trafficRoot,signs;
    readonly Transform[] locals=new Transform[8], stops=new Transform[8], indicators=new Transform[8];
    Bodywork panels;
    int seen,flashTick;
    void SetStreet()
    {
        panels?.Restore();panels=null;seen=0;
        var road=trial.street;
        valley.traffic=road.active?road:null;
        if(road.active && !trafficRoot)BuildStreet();
        if(trafficRoot)
        {
            trafficRoot.gameObject.SetActive(road.active);
            signs.gameObject.SetActive(road.active && road.challenge);
        }
        if(road.active){Bodywork.Prepare(shell);StreetFrame();}
    }
    void BuildStreet()
    {
        trafficRoot=new GameObject("Local traffic").transform;
        int[] paints={0x99a9b3,0x699888,0x8e4242,0xd5b781,0x44637b,0xbb6849,0x557268,0xcacdd0};
        for(int i=0;i<locals.Length;i++)
        {
            var v=trial.street.cars[i].model;
            var b=new MeshBatch{surface=215};
            b.Load(v.body,V.zero,false,paints[i]);
            for(int j=0;j<4;j++)b.Load(v.rim,v.Wheel(j));
            if(i%3==0)
            {
                for(int s=-1;s<=1;s+=2)b.Box(0x252731,new V(s*.48f,1.51f,-.35f),.055f,.1f,1.46f);
                b.Box(0x313944,new V(0,1.59f,-.37f),1.04f,.21f,1.29f);
                b.Box(0x778389,new V(0,1.8f,-.37f),.99f,.035f,1.24f);
            }
            locals[i]=b.Bake("Civilian "+i,valley.solid);locals[i].SetParent(trafficRoot,false);
            var light=new MeshBatch();float z=v==Vehicle.Pico?1.82f:2.48f;
            for(int s=-1;s<=1;s+=2)light.Box(0xff4021,new V(s*.63f,.67f,-z),.19f,.15f,.07f);
            stops[i]=light.Bake("Brake",valley.solid,false);stops[i].SetParent(locals[i],false);
            light=new MeshBatch();
            for(int s=-1;s<=1;s+=2)light.Box(0xffb400,new V(-v.width+.095f,.71f,s*(z-.10f)),.14f,.10f,.26f);
            indicators[i]=light.Bake("Turn",valley.solid,false);indicators[i].SetParent(locals[i],false);
        }
        var paint=new MeshBatch();
        for(int j=-1;j<RoadTraffic.gates.Length;j++)
        {
            float x=j<0?68:RoadTraffic.gates[j];
            bool finish=j==RoadTraffic.gates.Length-1;
            for(int k=0;k<16;k++)
            {
                if(j>=0&&!finish&&k>1&&k<14)continue;
                paint.Box(k%2==0?0xf9f6ec:finish?0x132331:0x46dfbc,new V(x,.025f,-38.5f+k*.52f),.48f,.012f,.52f);
            }
            foreach(float z in new[]{-38.6f,-30.1f})
                for(int k=-1;k<=1;k+=2)
                    paint.Segment(finish?0xffb644:0x5be8cd,new V(x+2,.039f,z+k*.28f),new V(x+1.43f,.039f,z),.13f);
            if(finish||j<0){
                paint.Box(0x3e4953,new V(x,0,-39.4f),.12f,2.1f,.12f);
                paint.Box(finish?0xffad33:0x55efcf,new V(x,1.6f,-39.4f),1.5f,.57f,.13f);
            }
        }
        signs=paint.Bake("Quay sprint",valley.solid,false);
    }
    void StreetFrame()
    {
        panels?.Publish();
        var road=trial.street;
        for(int i=0;i<locals.Length;i++)
        {
            var a=road.cars[i];
            locals[i].gameObject.SetActive(a.enabled);
            if(!a.enabled)continue;
            var rot=Quaternion.Euler(-Atan(Valley.Slope(a.pos.z))*Rad2Deg,0,0)*Quaternion.LookRotation(a.forward);
            locals[i].SetPositionAndRotation(Valley.P(a.pos.x,a.pos.z,.034f),rot);
            stops[i].gameObject.SetActive(a.brake);
            indicators[i].gameObject.SetActive(a.signal && (road.ticks/72)%2==0);
        }
    }
    void IncidentFrame()
    {
        var road=trial.street;var d=road.damage;
        if(seen==d.count)return;
        seen=d.count;flashTick=road.ticks;
        var hit=d.last;
        panels??=new Bodywork(shell);
        panels.Dent(hit);
        thud=.19f+.81f*hit.severity;
        scrape=.23f+.45f*Clamp01(hit.tangent/10);
        V p=root.TransformPoint(hit.local);
        var burst=new ParticleSystem.EmitParams{position=p,velocity=car.vel*.3f+V.up*.7f,
            startSize=.18f+.3f*hit.severity,startLifetime=.25f,startColor=new Color(.91f,.82f,.7f,.44f)};
        mist.Emit(burst,2+RoundToInt(5*hit.severity));
    }
    void StreetHud()
    {
        var r=trial.street;var d=r.damage;var h=d.last;
        if(trial.results)
        {
            RectFill(-1000,0,3280,H,new Color(.02f,.04f,.07f,.42f));
            float y=H*.5f-188;
            RectFill(338,y,604,376,dark);
            RectFill(338,y,604,4,mint);
            Center(y+27,r.finished?"WEST QUAY    /    FINISH":"TIME UP    /    NO RECORD",22,mint);
            Center(y+70,$"{trial.score:N0}  PTS",43,paper);
            Center(y+153,$"{r.ticks/180f:F2} s     /     Clean pass   {r.passes}     /     {RoundToInt(r.style)} style",18,paper);
            Center(y+200,$"Contacts   {d.count}     −{d.cost} pts     /     Power {100*(1-d.loss):0}%",18,amber);
            Center(y+247,$"{car.spec.name}    /    BEST   {PlayerPrefs.GetInt(r.Key(car.spec)):N0}",17,mint);
            Center(y+308,pad?"Y   Repair & retry      B   Hub":"R   Repair & retry      F   Hub",18,paper);return;
        }
        RectFill(28,92,246,86,dark);
        Text(43,101,r.challenge?$"{r.gate+1:00}   {RoadTraffic.labels[r.gate].ToUpper()}   {Max(0,car.pos.x-RoadTraffic.gates[r.gate]):0} m":"OPEN ROAD",16,mint);
        bool missed=r.challenge && car.pos.x<RoadTraffic.gates[r.gate]-1.5f;
        Text(43,133,missed?"RETURN TO MARK   →":r.challenge?"←   WEST QUAY":"Traffic + damage",17,missed?amber:paper);
        if(r.challenge){
            RectFill(978,26,274,115,dark);
            Text(996,36,$"{r.left:F1} s     /     {r.gate} OF 6",15,mint);
            Text(996,58,$"{r.Score:N0}  PTS",26,paper);
            Text(996,105,$"Style +{r.style:0}     Pass +{230*r.passes}",15,amber);
            if(r.ticks<800 || car.pos.z> -30) {
                RectFill(377,28,526,61,dark);
                Center(35,car.pos.z> -30?"RETURN TO THE RIVERSIDE ROAD":"Pass on the left when clear. Return right.",16,mint);
                Center(59,"Drift for style. Cross all six marks before time runs out.",14,paper);
            }
        }
        if(r.challenge && car.pos.z< -33.7f)
        {
            foreach(var a in r.cars)
            {
                float gap=car.pos.x-a.pos.x;
                if(a.lane!=r.river || a.forward.x<.75f || gap<=0 || gap>36)continue;
                RectFill(28,182,246,41,dark);
                Text(43,190,$"ONCOMING    {gap:0} m",17,amber);
                break;
            }
        }
        if(d.count>0 && r.ticks-flashTick<380)
        {
            RectFill(973,149,279,75,dark);
            Text(988,158,$"{h.region}   /   {(h.severity>.4f?"IMPACT":"SCRAPE")}    −{h.points}",16,amber);
            Text(988,187,$"{h.speed:F1} m/s   ·   {(h.civilian?"Vehicle":"Roadside")}",15,paper);
        }
        RectFill(28,H-89,232,61,dark);
        Text(43,H-79,$"{car.speed*3.6f:000} KM/H    {100*(1-d.loss):0}% PWR",17,paper);
        Text(43,H-54,$"Contact  {d.count}    /    −{d.cost} pts",14,d.count>0?amber:mint);
        RectFill(863,H-89,389,61,dark);
        Text(880,H-79,(r.stuck>2?"STUCK?   ":"")+(pad?"Y":"R")+"   Repair & restart",16,r.stuck>2?amber:mint);
        Text(880,H-54,r.challenge?(pad?"B    Return to hub":"F    Return to hub"):(pad?"X    Disable traffic":"T    Disable traffic"),14,paper);
    }
}
