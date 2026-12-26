using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
public partial class Drive
{
    ParticleSystem mist;
    readonly V[] prev = new V[2];
    readonly MeshBatch marks = new();
    readonly Transform[] rubber = new Transform[160];
    int cursor, count, gear;
    void Effects()
    {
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
        int next = (int)(car.speed / 10);
        if (next != gear)
        {
            gear = next;
            thud = .22f;
        }
        pedal = car.gas;
        tyre = car.slip;
        rpm = 28 + Min(155, car.speed * 7 / (1 + .38f * gear) + car.gas * 28 + car.slip * 37);
        for (int i = 0; i < 2; i++)
        {
            V p = wheels[i + 2].position;
            p.y = Valley.Height(p.z) + .038f;
            if (car.slip > .16f)
            {
                mist.Emit(new ParticleSystem.EmitParams { position = p, velocity = car.vel * .12f + V.up * .78f + Random.insideUnitSphere * .6f, startSize = 1 + car.slip * 1.95f, startColor = car.gravel ? new Color(.75f, .6f, .37f) : Color.white }, 1);
                float d = V.Distance(prev[i], p);
                if (d < .09f)
                    continue;
                if (d < 1.4f && d > .001f)
                    marks.Segment(car.gravel ? 0x816738 : 0x36363f, prev[i], p, .216f);
                if (++count >= 8)
                {
                    if (rubber[cursor])
                    {
                        Destroy(rubber[cursor].GetComponent<MeshFilter>().sharedMesh);
                        Destroy(rubber[cursor].gameObject);
                    }
                    rubber[cursor] = marks.Bake("Rubber", valley.solid, false);
                    cursor = (cursor + 1) % rubber.Length;
                    count = 0;
                }
            }
            prev[i] = p;
        }
    }
}
