using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public class Trials
{
    public static readonly V[] gates = { new(39, 0, 0), new(-48, 0, -18), new(0, 0, 18), new(Valley.Road(194), 0, 194) };
    public static string[] titles = { "Orbit", "Switchback", "Clipping point", "Summit run", "Free drive" };
    public static string[] tips = { "Circle the yellow post within 13 m", "Link opposite slides near the west posts", "Slide close to walls in the central yard", "Stay on the pass to the green finish", "Enter a mint ring or choose a route" };
    public int mode = 4;
    public float score, time, chain, grace, valid, penalty, orbit;
    public int links;
    public bool results, armed;
    public bool continuous;
    public double practiceSeconds, practiceMetres;
    public string flash;
    public float notice;
    readonly int[,] goals = { { 250, 650, 1200 }, { 240, 550, 1000 }, { 220, 500, 950 }, { 180, 420, 820 }, { 500, 1200, 2400 } };
    readonly float[] visited = new float[120 * 160];
    readonly double[] lastPass = new double[120 * 160];
    double movingTime;
    float lastSign, run, driftTime, lastTurn, heldTurn, heldPedal, staticTime;
    int impacts;
    public int Goal(int tier) => goals[mode, tier];
    public int Medal(float n) => n >= Goal(2) ? 3 : n >= Goal(1) ? 2 : n >= Goal(0) ? 1 : 0;
    public int Best(int id) => PlayerPrefs.GetInt("best" + id);
    public bool Open(int id) => id != 3 || Best(0) >= goals[0, 0] || Best(1) >= goals[1, 0] || Best(2) >= goals[2, 0];
    public void Tell(string s)
    {
        flash = s;
        notice = 1.35f;
    }
    public void Start(int id, Motor m, bool warp = true)
    {
        if (!Open(id))
        {
            Tell("Earn a bronze to open Summit run");
            return;
        }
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
        if (warp)
            m.Reset(id == 4 ? new V(-10, 0, -17) : gates[id], id switch
            {
                0 => 33,
                1 => -17,
                2 => 180,
                3 => 180 + Atan(1.1667f * Cos(164f / 18)) * Rad2Deg,
                _ => 28
            });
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
            PlayerPrefs.SetInt("best" + mode, (int)score);
    }
    public void Tick(float dt, Motor m, float hit)
    {
        var p = m.pos;
        notice -= dt;
        penalty -= dt;
        run += dt;
        if (mode == 4)
            movingTime += dt * InverseLerp(2, 8, m.speed);
        if (mode == 4 && continuous)
        {
            practiceSeconds += dt;
            practiceMetres += m.speed * dt;
        }
        if (mode == 4 && !continuous)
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
        int cell = Clamp((int)((p.z + 45) / 2) * 120 + (int)((p.x + 92) / 2), 0, visited.Length - 1);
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
        if (mode == 4)
            Record();
    }
}
