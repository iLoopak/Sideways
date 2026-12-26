using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
public partial class Drive
{
    ParticleSystem mist;
    Material tread;
    float heat;
    readonly V[] prev = new V[2];
    readonly MeshBatch marks = new();
    readonly Transform[] rubber = new Transform[160];
    int cursor, count, gear;
    void Effects()
    {
        tread = new Material(Resources.Load<Shader>("Rubber"));
        rate = AudioSettings.outputSampleRate;
        var source = GetComponent<AudioSource>();
        if (!source)
            source = gameObject.AddComponent<AudioSource>();
        source.clip = AudioClip.Create("Vela engine", rate, 1, rate, false);
        source.loop = true;
        source.Play();
        mist = new GameObject("Vapour").AddComponent<ParticleSystem>();
        mist.Stop();
        var main = mist.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = 1.3f;
        main.startSpeed = 0;
        var emission = mist.emission;
        emission.enabled = false;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.53f, 0), new GradientAlphaKey(0, 1) });
        var fade = mist.colorOverLifetime;
        fade.enabled = true;
        fade.color = gradient;
        var size = mist.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .15f, 1, 1));
        var mat = new Material(Resources.Load<Shader>("Mist"));
        mist.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
        mist.Play();
    }
    void Fx(float dt, bool hand)
    {
        // Hysteresis keeps the engine from shifting twice on a small speed dip.
        int next = gear;
        if (car.speed >= 10 * (gear + 1))
            next++;
        else if (gear > 0 && car.speed < 10 * gear - 1.55f)
            next--;
        if (next != gear)
        {
            gear = next;
            thud = .22f;
        }
        heat = MoveTowards(heat, car.slip, dt * (car.slip > heat ? 2.45f : 3.64f));
        pedal = car.gas;
        tyre = car.slip;
        rpm = 28 + Min(155, car.speed * 7 / (1 + .38f * gear) + car.gas * 28 + car.slip * 37);
        for (int i = 0; i < 2; i++)
        {
            V p = wheels[i + 2].position;
            p.y = Valley.Height(p.z) + .038f;
            if (heat > .105f || car.gravel && car.speed > 5)
            {
                mist.Emit(new ParticleSystem.EmitParams { position = p, velocity = car.vel * .12f + V.up * .78f + Random.insideUnitSphere * .6f, startSize = 1.13f + heat * 2.65f, startColor = car.gravel ? new Color(.75f, .6f, .37f) : new Color(1, .98f, .95f, Clamp01(.11f + heat * 1.16f)) }, 1);
                float d = V.Distance(prev[i], p);
                if (d < .09f)
                    continue;
                if (d < 1.4f && heat > .105f)
                {
                    marks.surface = (byte)(Clamp01((heat - .1f) * 1.8f) * 230);
                    V extra = (p - prev[i]).normalized * .004f;
                    marks.Segment(0xffffff, prev[i] - extra, p + extra, .26f);
                }
                if (++count >= 8)
                {
                    if (rubber[cursor])
                    {
                        Destroy(rubber[cursor].GetComponent<MeshFilter>().sharedMesh);
                        Destroy(rubber[cursor].gameObject);
                    }
                    rubber[cursor] = marks.Bake("Rubber", tread, false);
                    cursor = (cursor + 1) % rubber.Length;
                    count = 0;
                }
            }
            prev[i] = p;
        }
    }
}
