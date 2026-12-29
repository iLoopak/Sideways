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
    float airborne;
    void ClearContacts()
    {
        for (int i = 0; i < 2; i++)
        {
            edge[i] = prev[i] = V.zero;
            emissionCarry[i] = 0;
        }
        count=0;
        airborne = 0;
        ResetWake();
    }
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
        main.maxParticles=VapourLimit;
        main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
        var emission = mist.emission;
        emission.enabled = false;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.32f, 0), new GradientAlphaKey(.54f, .13f), new GradientAlphaKey(.21f, .54f), new GradientAlphaKey(0, 1) });
        var fade = mist.colorOverLifetime;
        fade.enabled = true;
        fade.color = gradient;
        var size = mist.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0,.15f,1.9f,1.9f),new Keyframe(.37f,.73f,1,1),new Keyframe(1,1,0,0)));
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
        LiftWake(dt);
        Exhaust(dt);
        float sliding = InverseLerp(.08f, .94f, car.slip) * InverseLerp(2.8f, 10, car.speed);
        airborne = MoveTowards(airborne, sliding, dt * (sliding > airborne ? 1.8f : 5.2f));
        for (int i = 0; i < 2; i++)
        {
            V p = wheels[i + 2].position;
            p.y = Quays.Depth(p.z) + .043f;
            float side = i == 0 ? -1 : 1;
            bool dirt = !Valley.Paved(p);
            float weight = Clamp(1 + car.load * .11f - side * car.lateral * .021f, .63f, 1.3f);
            float energy = dirt ? InverseLerp(3, 15, car.speed) * (.54f + .46f * sliding)
                : Sqrt(sliding * airborne) * weight;
            float distance = V.Distance(prev[i], p);
            WheelWake(i,p,side,dt,distance,energy,dirt);
            if (distance < .026f) continue;
            if (distance < 1.85f && sliding > .025f && !dirt && Valley.Paved(prev[i]))
            {
                V across = V.Cross(V.up, p - prev[i]).normalized * (.102f + .038f * weight);
                V last = V.Dot(edge[i], across) > 0 ? edge[i] : across;
                byte alpha = (byte)(Clamp01((.69f * sliding + .31f * heat) * weight) * 218);
                var page=rubber[cursor/Group]??=new TreadPage(tread);
                page.Add(cursor%Group,count,alpha, prev[i] - last, p - across, p + across, prev[i] + last);
                edge[i] = across;
                count++;
            }
            else edge[i] = V.zero;
            prev[i] = p;
        }
        if (count >= 8 || count > 0 && sliding <= .025f)
        {
            rubber[cursor/Group].Flush(cursor%Group,count);
            cursor=(cursor+1)%Flushes;
            count = 0;
        }
    }
}
