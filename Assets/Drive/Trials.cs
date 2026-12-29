using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public class Trials
{
    public static readonly V[] gates = { new(39, 0, 0), new(-48, 0, -18), new(0, 0, 18), new(Valley.Road(194), 0, 194) };
    public static string[] titles = { "Orbit", "Switchback", "Clipping point", "Summit run", "Free drive", "Factory Flow", "Riverside Rhythm", "Forest Descent", "Svit Works Full Run", "Drift school", "Riverside Traffic", "Summit Duel", "Freight Loop", "Brick Terrace", "Kiln Road", "Pine Divide", "Ridge Duel", "Two Banks", "Freight Arches" };
    public static string[] tips = { "Circle the yellow post within 13 m", "Link opposite slides near the west posts", "Slide close to walls in the central yard", "Descend to the twin finish posts", "Approach an event or choose a route" };
    public bool fixedPractice;
    public ShiftRun shift;
    public readonly Duel duel=new();
    public int difficulty;
    public bool duelBest;
    public readonly RoadTraffic street=new();
    public bool openRoad;
    public int mode = 4;
    public float score, time, chain, grace, valid, penalty, orbit;
    public int links;
    public bool results, armed;
    public bool continuous;
    public readonly Mastery mastery = new();
    public bool Ranked => mode >= 5 && mode <= 8 || mode==Freight.Id || mode==Estate.Id || mode==Ridge.Works || mode==Ridge.Pass || Quays.Event(mode);
    public int lesson;
    float lessonTime, lessonSign, switchTime;
    public void Coach(Motor car)
    {
        float a = Abs(car.angle);
        bool drifting = a >= 16 && a <= 58 && car.speed > 5 && !car.gravel;
        if (lesson == 0 && drifting) lesson++;
        else if (lesson == 1)
        {
            lessonTime = drifting ? lessonTime + 1f/180 : 0;
            if (lessonTime > .72f) { lesson++; lessonSign = Sign(car.angle); lessonTime = 0; }
        }
        else if (lesson == 2)
        {
            if (drifting) lessonSign = Sign(car.angle);
            if (a > 8 && car.steer * lessonSign > .12f) lessonTime = 1.3f;
            lessonTime -= 1f/180;
            if (lessonTime > 0 && a < 7 && car.speed > 5) { lesson++; lessonSign = 0; }
        }
        else if (lesson == 3)
        {
            switchTime -= 1f/180;
            if (!drifting) { lessonTime = 0; return; }
            lessonTime += 1f/180;
            if (lessonTime < .12f) return;
            if (switchTime > 0 && Sign(car.angle) == -lessonSign) lesson++;
            lessonSign = Sign(car.angle);
            switchTime = 1.6f;
        }
    }
    public double practiceSeconds, practiceMetres;
    public string flash;
    public float notice;
    readonly int[,] goals = { { 250, 650, 1200 }, { 240, 550, 1000 }, { 220, 500, 950 }, { 180, 420, 820 }, { 500, 1200, 2400 },
        { 1250, 2350, 3300 }, { 750, 1550, 2350 }, { 950, 2000, 3100 }, { 3600, 6300, 8800 } };
    readonly float[] visited = new float[210 * 160];
    readonly double[] lastPass = new double[210 * 160];
    double movingTime;
    float lastSign, run, driftTime, lastTurn, heldTurn, heldPedal, staticTime;
    int impacts;
    public float FreeTime => run;
    public int Goal(int tier) => Goal(mode,tier);
    public int Goal(int id,int tier) => Quays.Event(id)?(tier==0?850:tier==1?1750:2750):id==Ridge.Works?(tier==0?950:tier==1?1900:2900):id==Ridge.Pass?(tier==0?1050:tier==1?2100:3000):id==Estate.Id ? (tier==0?700:tier==1?1500:2300) : id==Freight.Id ? (tier==0?550:tier==1?1300:2100) : goals[id,tier];
    public int Medal(float n) => Medal(mode,n);
    public int Medal(int id,float n) => n >= Goal(id,2) ? 3 : n >= Goal(id,1) ? 2 : n >= Goal(id,0) ? 1 : 0;
    Vehicle active=Vehicle.Standard;
    static string ScoreKey(int id,Vehicle v) => v.legacy ? "best"+id : $"svit.event.{v.id}.{id}";
    string ScoreKey(int id)=>ScoreKey(id,active);
    public static int Best(int id,Vehicle v)=>PlayerPrefs.GetInt(ScoreKey(id,v));
    public int Best(int id) => PlayerPrefs.GetInt(ScoreKey(id));
    static bool Summit => PlayerPrefs.GetInt("svit.summit")==1 || PlayerPrefs.GetInt("best0")>=250 || PlayerPrefs.GetInt("best1")>=240 || PlayerPrefs.GetInt("best2")>=220;
    public bool Open(int id) => id >= 0 && id < titles.Length && (id == 8 ? Mastery.Unlocked : id != 3 || Summit);
    public void Tell(string s)
    {
        flash = s;
        notice = 1.35f;
    }
    public void Start(int id, Motor m, bool warp = true,ShiftRun ticket=default)
    {
        if (!Open(id))
        {
            Tell("Earn a bronze to open Summit run");
            return;
        }
        shift=ticket;
        if(id!=4)openRoad=false;
        active=m.spec;
        mode = id;
        practiceSeconds = practiceMetres = 0;
        time = id == 3 ? 42 : 30;
        links = 0;
        score = chain = valid = grace = penalty = orbit = lastSign = run = driftTime = lastTurn = notice = 0;
        results = armed = false;
        System.Array.Clear(visited, 0, visited.Length);
        System.Array.Clear(lastPass, 0, lastPass.Length);
        movingTime = 0;
        impacts = 0;
        staticTime = 0;
        street.active=false;
        m.powerLoss=0;
        if(Ridge.Rival(id))
        {
            duel.Begin(m,shift.Active?0:difficulty,id==Ridge.Race);
            duelBest=false;
            return;
        }
        if(id==10)
        {
            m.Reset(new V(65,0,-32.1f),-90);
            street.Begin(m,true);
            time=RoadTraffic.Limit;
            return;
        }
        if (Ranked)
        {
            mastery.Begin(id,m,!shift.Private);
            time = mastery.line.limit;
            return;
        }
        if (id == 9)
        {
            lesson = 0;
            lessonTime = lessonSign = switchTime = 0;
            m.Reset(new V(42,0,-12),32);
            return;
        }
        if (warp)
            m.Reset(id == 4 ? new V(-10, 0, -17) : gates[id], id switch
            {
                0 => 33,
                1 => -17,
                2 => 180,
                3 => 180 + Atan(1.1667f * Cos(164f / 18)) * Rad2Deg,
                _ => 28
            });
        if(openRoad)street.Begin(m,false);
    }
    public void End(bool complete)
    {
        results = true;
        if (!complete)
            score = 0;
        else if (mode == 3)
            score += Max(0, time * 8 - impacts * 28);
        Record();
        PlayerPrefs.Save();
    }
    void Record()
    {
        if ((int)score > Best(mode))
            PlayerPrefs.SetInt(ScoreKey(mode), (int)score);
        if(mode<3 && score>=Goal(0) && !Summit) PlayerPrefs.SetInt("svit.summit",1);
    }
    public void Tick(float dt, Motor m, float hit, bool hand=false)
    {
        var p = m.pos;
        notice -= dt;
        penalty -= dt;
        run += dt;
        if(Ridge.Rival(mode))
        {
            var you=duel.You;
            score=you.Score;links=you.links;
            time=(duel.deadline-Max(0,duel.ticks))/180f;
            if(duel.Complete)
            {
                results=true;
                if(shift.Private)return;
                string key=Duel.Key(active,duel.level,duel.ridge);
                if(you.finish>0 && you.Score>0 && (you.Score>PlayerPrefs.GetInt(key) ||
                    you.Score==PlayerPrefs.GetInt(key) && you.finish<PlayerPrefs.GetInt(key+".ticks",int.MaxValue)))
                {
                    duelBest=true;
                    PlayerPrefs.SetInt(key,you.Score);
                    PlayerPrefs.SetInt(key+".ticks",you.finish);
                    PlayerPrefs.Save();
                }
            }
            return;
        }
        if(street.active)
        {
            street.Progress(m,hand);
            if(mode==10)
            {
                score=street.Score;time=street.left;
                if(street.expired || street.finished)
                {
                    results=true;
                    string key=street.Key(m.spec);
                    if(street.expired)score=0;
                    else if(score>PlayerPrefs.GetInt(key)){PlayerPrefs.SetInt(key,(int)score);PlayerPrefs.Save();}
                }
                return;
            }
            hit=0;
        }
        if (Ranked)
        {
            mastery.Step(m,hand,hit);
            time = Max(0,mastery.line.limit-mastery.elapsed);
            score = mastery.total;
            links = mastery.links;
            if (mastery.finished)
            {
                results = true;
                if(!shift.Private)mastery.Save(Medal(score));
            }
            return;
        }
        if (mode == 9) { Coach(m); return; }
        if (mode == 4)
            movingTime += dt * InverseLerp(2, 8, m.speed);
        if (mode == 4 && continuous)
        {
            practiceSeconds += dt;
            practiceMetres += m.speed * dt;
        }
        if (mode == 4 && !continuous && !openRoad)
        {
            bool outside = true;
            for (int i = 0; i < 4; i++)
                if ((p - gates[i]).sqrMagnitude < 13.7f)
                {
                    outside = false;
                    if (armed)
                    {
                        armed = false;
                        Start(i, m, i == 3);
                        return;
                    }
                }
            if (outside)
                armed = true;
        }
        else if (mode != 4 && (time -= dt) <= 0)
        {
            End(mode != 3);
            return;
        }
        else if (mode == 3 && p.z < 30)
        {
            End(true);
            return;
        }
        if (hit > 1 && penalty < 0)
        {
            impacts++;
            penalty = .75f;
            chain = grace = lastSign = 0;
            score *= .82f;
            Tell("Contact   −18%");
        }
        if (Abs(heldTurn - m.steer) > .24f || Abs(heldPedal - m.gas) > .25f)
        {
            heldTurn = m.steer;
            heldPedal = m.gas;
            staticTime = 0;
        }
        staticTime += dt;
        grace -= dt;
        if (grace <= 0)
        {
            chain = lastSign = 0;
        }
        float a = Abs(m.angle);
        float quality = InverseLerp(10, 32, a) * InverseLerp(82, 52, a) * InverseLerp(3.2f, 9, m.speed);
        float range = (p - new V(57, 0, 0)).magnitude;
        float turn = V.Cross(p - new V(57, 0, 0), m.vel).y / Max(1, range * range);
        bool inside = mode switch
        {
            0 => range < 13 && Abs(turn) > .43f,
            1 => p.x < -40 && Abs(p.z) < 26 && m.near < 8,
            2 => Abs(p.x) < 26 && Abs(p.z) < 26 && m.near < 5,
            3 => m.vel.z < 0,
            _ => true
        };
        if (!inside || quality <= .01f || penalty > 0 || m.gravel)
        {
            valid = 0;
            return;
        }
        valid += dt;
        if (valid < .115f)
            return;
        int cell = Clamp((int)((p.z + 45) / 2) * 210 + (int)((p.x + 92) / 2)+85, 0, visited.Length - 1);
        // A return after a tour of the valley should score like a fresh line.
        // Revisiting within 20 moving seconds or waiting at rest gives no relief.
        // Keep the original repeat penalty for the full duration of timed trials.
        if (mode == 4)
        {
            visited[cell] *= 1 - InverseLerp(20, 50, (float)(movingTime - lastPass[cell]));
            lastPass[cell] = movingTime;
        }
        visited[cell] += dt;
        float fresh = InverseLerp(6, 3.8f, staticTime) / (1 + Pow(visited[cell] / .75f, 3));
        if (mode == 0)
        {
            orbit += turn * dt;
            fresh *= InverseLerp(6 * PI, 3 * PI, Abs(orbit)) * (.64f + 1.24f * InverseLerp(13, 5, range));
        }
        if (fresh < .02f)
        {
            if (notice <= 0)
                Tell("Vary the line or throttle");
            return;
        }
        if (lastSign != 0 && lastSign != Sign(m.angle) && run - lastTurn > .55f)
        {
            links++;
            lastTurn = run;
            chain += 1;
            Tell("Transition   +1");
        }
        lastSign = Sign(m.angle);
        grace = 1.45f;
        chain = Min(5, chain + dt * .32f);
        driftTime += dt;
        float reward = quality * (34 + 2 * m.speed) * (1 + chain * .35f) * (1 + InverseLerp(6, 0, m.near)) * fresh;
        score += dt * reward * (mode == 1 && links == 0 ? .24f : 1);
        if (mode == 1 && links == 0)
            score = Min(score, Goal(0) - 1);
        if (mode == 4 && !openRoad && !fixedPractice && !continuous)
            Record();
    }
}
