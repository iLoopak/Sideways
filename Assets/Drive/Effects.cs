using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;
public partial class Drive
{
    ParticleSystem mist;
    Material tread;
    float heat;
    readonly V[] prev = new V[2];
    readonly V[] edge = new V[2];
    readonly float[] emissionCarry = new float[2];
    readonly MeshBatch marks = new();
    float airborne;
    void ClearContacts()
    {
        for (int i = 0; i < 2; i++)
        {
            edge[i] = prev[i] = V.zero;
            emissionCarry[i] = 0;
        }
        airborne = 0;
    }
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
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.32f, 0), new GradientAlphaKey(.54f, .13f), new GradientAlphaKey(.21f, .54f), new GradientAlphaKey(0, 1) });
        var fade = mist.colorOverLifetime;
        fade.enabled = true;
        fade.color = gradient;
        var size = mist.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(-.18f, .08f, .92f, 1));
        var mat = new Material(Resources.Load<Shader>("Mist"));
        mist.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
        mist.Play();
    }
    void Fx(float dt, bool hand)
    {
        // Hysteresis keeps the engine from shifting twice on a small speed dip.
        int next = gear;
        if (car.speed >= car.spec.gear * (gear + 1))
            next++;
        else if (gear > 0 && car.speed < car.spec.gear * gear - 1.55f)
            next--;
        if (next != gear)
        {
            gear = next;
            thud = .22f;
        }
        heat = MoveTowards(heat, car.slip, dt * (car.slip > heat ? 2.45f : 3.64f));
        pedal = car.gas;
        tyre = car.slip;
        timbre=(car.spec.pitch-1)*4;
        rpm = car.spec.pitch * (28 + Min(155, car.speed * 7 / (1 + .38f * gear) + car.gas * 28 + car.slip * 37));
        float sliding = InverseLerp(.08f, .94f, car.slip) * InverseLerp(2.8f, 10, car.speed);
        airborne = MoveTowards(airborne, sliding, dt * (sliding > airborne ? 1.8f : 5.2f));
        for (int i = 0; i < 2; i++)
        {
            V p = wheels[i + 2].position;
            p.y = Valley.Height(p.z) + .043f;
            float side = i == 0 ? -1 : 1;
            bool dirt = !Valley.Paved(p);
            float weight = Clamp(1 + car.load * .11f - side * car.lateral * .021f, .63f, 1.3f);
            float energy = dirt ? InverseLerp(3, 15, car.speed) * (.54f + .46f * sliding)
                : Sqrt(sliding * airborne) * weight;
            float distance = V.Distance(prev[i], p);
            if(liveSky&&!dirt&&sky.wet>.12f&&distance>.066f&&distance<2&&car.speed>5){
                mist.Emit(new ParticleSystem.EmitParams {
                    position=p,velocity=car.vel*.19f-car.forward*1.6f+V.up*1.34f+car.right*side,
                    startSize=.77f,startLifetime=.34f,startColor=new Color(.73f,.84f,.92f,.4f*sky.wet)
                },1);
            }
            if (energy > .025f && distance < 2)
            {
                // Space puffs along each contact path, independent of display rate.
                emissionCarry[i] += (19 + 26 * energy) * dt + distance * 1.25f;
                int n = FloorToInt(emissionCarry[i]);
                emissionCarry[i] -= n;
                for (int j = 0; j < n; j++)
                {
                    V pos = V.Lerp(prev[i], p, (j + .5f) / n);
                    V wake = car.vel * .085f + car.right * (side * .46f) + V.up * (.47f + .38f * energy);
                    var tint = dirt ? new Color(.83f, .65f, .43f) : new Color(.94f, .96f, 1);
                    tint.a = Clamp01(.64f * energy);
                    mist.Emit(new ParticleSystem.EmitParams {
                        position = pos + V.up * .09f, velocity = wake + Random.insideUnitSphere * .77f,
                        startSize = (.98f + 3.65f * energy) * Random.Range(.77f, 1.24f),
                        startLifetime = (.52f + 1.36f * energy) * Random.Range(.77f, 1.16f),
                        rotation = Random.Range(0, 360), angularVelocity = Random.Range(-65f, 65f),
                        startColor = tint }, 1);
                }
            }
            if (distance < .026f) continue;
            if (distance < 1.85f && sliding > .025f && !dirt && Valley.Paved(prev[i]))
            {
                V across = V.Cross(V.up, p - prev[i]).normalized * (.102f + .038f * weight);
                V last = V.Dot(edge[i], across) > 0 ? edge[i] : across;
                marks.surface = (byte)(Clamp01((.69f * sliding + .31f * heat) * weight) * 218);
                marks.Face(0xffffff, prev[i] - last, p - across, p + across, prev[i] + last);
                edge[i] = across;
                count++;
            }
            else edge[i] = V.zero;
            prev[i] = p;
        }
        if (count >= 8 || count > 0 && sliding <= .025f)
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
}
