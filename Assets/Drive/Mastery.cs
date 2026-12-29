using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public sealed class Mastery
{
    [Serializable] public class Record
    {
        public int score;
        public int[] splits;
        public V[] poses; // x, heading radians, z at 15 Hz
    }
    public Lines line;
    public int node, sector, links, ticks, total, pending;
    public int[] splits;
    public string[] notes;
    public Record best;
    public bool newBest, failed, finished, contact, linked;
    public float linkFlash, bankFlash, progress, gap, clipValue;
    public float elapsed => ticks / 180f;
    public bool showGhost = true;
    public readonly List<V> samples = new(2500);
    string key;
    float handTime, previousSign, heldSign, hold, lastLink, live, entry, arc, recovery, slipDistance;
    bool clipped, awardedLink;
    public static string Key(int id,Vehicle v) => $"svit.lines.v1.{id}.{v.id}";
    public static string Key(int id,bool sport) => Key(id,sport?Vehicle.RS:Vehicle.Standard);
    public static bool Unlocked => PlayerPrefs.GetInt("svit.lines.clear",0)==7;
    public static Record Read(int id,bool sport) => Read(id,sport?Vehicle.RS:Vehicle.Standard);
    public static Record Read(int id,Vehicle sport)
    {
        string json=PlayerPrefs.GetString(Key(id,sport),"");
        if(json.Length>0)
        {
            try
            {
                var r=JsonUtility.FromJson<Record>(json);
                if(r!=null && r.splits?.Length==(id==8?15:5) && r.poses?.Length>=2 && r.score>0) return r;
            }
            catch(ArgumentException) {}
        }
        return null;
    }
    static V Pose(Motor m) => new(m.pos.x,m.heading,m.pos.z);
    public void Begin(int id, Motor m,bool classic=true)
    {
        line=new Lines(id);
        key=classic?Key(id,m.spec):null;
        best=null;
        if(classic)best=Read(id,m.spec);
        node=1;
        sector=ticks=total=links=pending=0;
        failed=finished=newBest=false;
        splits=new int[line.names.Count];
        notes=new string[splits.Length];
        progress=gap=handTime=hold=heldSign=previousSign=linkFlash=bankFlash=0;
        lastLink=-10;
        samples.Clear();
        ClearSector();
        m.Reset(line.points[0],line.heading);
        samples.Add(Pose(m));
    }
    void ClearSector()
    {
        clipped=contact=linked=awardedLink=false;
        clipValue=entry=arc=recovery=slipDistance=0;
        live=0;
        pending=0;
    }
    public void Save(int medal)
    {
        if(key==null || !finished || failed || sector!=splits.Length || total<=0) return;
        if(medal>0 && line.id<8)
            PlayerPrefs.SetInt("svit.lines.clear",PlayerPrefs.GetInt("svit.lines.clear",0)|(1<<(line.id-5)));
        if(total>(best?.score??0))
        {
            newBest=true;
            var record=new Record {score=total,splits=splits,poses=samples.ToArray()};
            PlayerPrefs.SetString(key,JsonUtility.ToJson(record));
        }
        PlayerPrefs.Save();
    }
    public static float Angle(float a) => InverseLerp(9,33,a)*InverseLerp(68,39,a);
    public void Step(Motor m,bool hand,float impact)
    {
        if(finished) return;
        const float dt=1f/180;
        ticks++;
        if(ticks%12==0)samples.Add(Pose(m));
        linkFlash-=dt; bankFlash-=dt;
        if(elapsed>=line.limit){failed=finished=true;pending=0;return;}
        if(impact>.75f)
        {
            contact=true;
            previousSign=hold=0;
            lastLink=-10;
        }
        handTime=MoveTowards(handTime,hand?2:0,hand?dt:dt*1.6f);
        V a=line.points[node-1], b=line.points[node], tangent=(b-a).normalized;
        float len=line.lengths[node]-line.lengths[node-1];
        float along=V.Dot(m.pos-a,tangent);
        float lateral=Abs(V.Cross(m.pos-a,tangent).y);
        gap=V.Distance(m.pos,a+tangent*Clamp(along,0,len));
        float advance=V.Dot(m.vel,tangent);
        bool inLane=gap<6.4f && advance>1.8f;
        float station=line.lengths[node-1]+Clamp(along,0,len);
        // Only pay for new forward metres. Turning back or circling cannot
        // recharge the entry, clip, transition or clean-exit allowances.
        float fresh=Max(0,station-progress);
        float metres=inLane ? Min(fresh,advance*dt+.0001f) : 0;
        progress=Max(progress,station);
        int apex=line.clips[sector], exit=line.exits[sector];
        float offset=station-line.lengths[apex];
        float speed=InverseLerp(4,11,m.speed)*InverseLerp(26,18,m.speed);
        float clean=InverseLerp(1.05f,.24f,handTime);
        float slip=Abs(m.angle);
        float quality=Angle(slip)*speed*clean*(m.gravel?0:1);
        bool intended=Sign(m.angle)==line.direction[sector];
        if(metres>0 && quality>.085f && !contact)
        {
            float sign=Sign(m.angle);
            if(sign!=heldSign){hold=0;heldSign=sign;}
            hold+=dt;
            if(hold>=.12f)
            {
                if(previousSign==-sign && elapsed-lastLink<1.6f && !awardedLink)
                {
                    links++; linked=awardedLink=true; linkFlash=.72f;
                }
                previousSign=sign;
                lastLink=elapsed;
            }
        }
        else hold=0;
        if(metres>0)
        {
            float good=quality*(intended?1:.22f);
            slipDistance+=metres*good;
            if(offset<0 && offset>-13) entry+=metres*good;
            if(Abs(offset)<15)arc+=metres*good;
            if(Abs(offset)<4.5f && intended)
                clipValue=Max(clipValue,quality*InverseLerp(4.5f,.5f,V.Distance(m.pos,line.points[apex])));
            if(offset>2 && slipDistance>1 && !hand)
                recovery+=metres*speed*InverseLerp(23,5,slip)*InverseLerp(1.7f,.5f,Abs(m.yaw));
        }
        live=150*Clamp01(entry/4)+290*Clamp01(arc/10)+260*clipValue+
            110*Clamp01(recovery/4)+(linked?100:0);
        pending=RoundToInt(live*(contact?.45f:1));
        if(!inLane || lateral>6 || along<len-.35f) return;
        if(node==apex)clipped=clipValue>.16f;
        node++;
        if(node-1!=exit)return;
        int points=pending+(!contact && clipped && slipDistance>=1?90:0);
        splits[sector]=points;
        notes[sector]=contact?"Contact":!clipped?"Missed clip":linked?"Linked":recovery<1?"Late recovery":"Clean";
        total+=points;
        sector++;
        bankFlash=1.36f;
        ClearSector();
        if(sector==splits.Length)finished=true;
    }
}
