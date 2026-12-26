using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Drive : MonoBehaviour
{
    readonly Motor car = new(); readonly Trials trial = new();
    Valley valley;
    Camera cam; Transform root, shell;
    readonly Transform[] wheels = new Transform[4];
    float wheel, accumulator; V look;
    float cameraPull, roll, pitch;
    bool pause, snap, pad;
    int row, route = 4;
    float volume;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            c.gameObject.SetActive(false);
        foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            l.enabled = false;
        new GameObject("Sideways").AddComponent<Drive>();
    }
    void Start()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
        var sun = new GameObject("September").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(32, -51, 0);
        RenderSettings.sun = sun;
        cam = new GameObject("Crane").AddComponent<Camera>();
        cam.gameObject.AddComponent<AudioListener>();
        cam.transform.rotation = Quaternion.Euler(53, -22, 0);
        cam.fieldOfView = 37;
        cam.nearClipPlane = .5f;
        cam.farClipPlane = 170;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.79f, .89f, .91f);
        valley = new Valley();
        root = new GameObject("Vela 240").transform;
        for (int i = 0; i < 4; i++)
        {
            var batch = new MeshBatch { surface = 215 };
            batch.Load("Alloy", V.zero);
            wheels[i] = batch.Bake("Alloy", valley.solid);
            wheels[i].SetParent(root, false);
            wheels[i].localPosition = new V(i % 2 == 0 ? -.878f : .878f, .35f, i < 2 ? 1.34f : -1.34f);
        }
        car.assist = PlayerPrefs.GetFloat("assist", .8f);
        volume = PlayerPrefs.GetFloat("audio", .65f);
        Setup();
        Body();
        Effects();
        trial.mastery.showGhost = PlayerPrefs.GetInt("svit.ghost",1) != 0;
        Restart(4);
        TestStart();
    }
    void Body()
    {
        if (shell)
        {
            Destroy(shell.GetComponent<MeshFilter>().sharedMesh);
            Destroy(shell.gameObject);
        }
        var b = new MeshBatch { surface = 215 };
        b.Load("Vela", V.zero, car.sport);
        shell = b.Bake("Coupe", valley.solid);
        shell.SetParent(root, false);
    }
    void Setup()
    {
        AudioListener.volume = volume;
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp)
        {
            urp.renderScale = PlayerPrefs.GetInt("eco") == 1 ? .75f : 1;
            urp.msaaSampleCount = PlayerPrefs.GetInt("eco") == 1 ? 1 : 2;
        }
    }
    void Restart(int id)
    {
        CountRestart();
        if (!trial.Open(id))
        {
            trial.Tell(id == 8 ? "Bronze all three lines first" : "Earn a bronze to unlock");
            return;
        }
        trial.Start(id, car);
        SetCourse();
        gear = 0;
        accumulator = 0;
        mist.Clear();
        ClearContacts();
        heat = 0;
        snap = true;
        pause = false;
        route = id;
    }
    partial void CountRestart();
    partial void TestStart();
    partial void Replay(ref float turn, ref float gas, ref float brake, ref bool hand, ref float dt);
    partial void SampleStep(float dt, float impact);
    void Update()
    {
        var k = Keyboard.current;
        var g = Gamepad.current;
        bool Press(Key key) => k != null && k[key].wasPressedThisFrame;
        bool Held(Key key) => k != null && k[key].isPressed;
        int Axis(Key a, Key b) => (Held(a) || Held(b)) ? 1 : 0;
        if (k != null && k.anyKey.wasPressedThisFrame)
            pad = false;
        if (g != null && (g.wasUpdatedThisFrame && (g.leftStick.ReadValue().magnitude > .12f || g.rightTrigger.isPressed || g.rightShoulder.wasPressedThisFrame || g.buttonNorth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.leftShoulder.wasPressedThisFrame || g.startButton.wasPressedThisFrame || g.buttonSouth.wasPressedThisFrame)))
            pad = true;
        if (trial.mode == 4 && !pause && (Press(Key.G) || g?.leftShoulder.wasPressedThisFrame == true))
        {
            trial.continuous = !trial.continuous;
            trial.armed = false;
            trial.Tell(trial.continuous ? "Continuous practice" : "Drive-in events enabled");
        }
        if (Press(Key.Escape) || g?.startButton.wasPressedThisFrame == true)
        {
            pause = !pause;
            row = 0;
            route = trial.mode;
        }
        if (Press(Key.R) || g?.buttonNorth.wasPressedThisFrame == true)
            Restart(trial.mode);
        if (Press(Key.F) || g?.buttonEast.wasPressedThisFrame == true)
            Restart(4);
        if (!pause)
        {
            for (int i = 0; i < 4; i++)
                if (Press((Key)((int)Key.Digit1 + i)))
                    Restart(i);
            for (int i = 5; i <= 9; i++)
                if (Press((Key)((int)Key.Digit1 + i - 1))) Restart(i);
        }
        bool ok = Press(Key.Enter) || g?.buttonSouth.wasPressedThisFrame == true;
        if (Press(Key.H) || g?.rightShoulder.wasPressedThisFrame == true)
        {
            trial.mastery.showGhost = !trial.mastery.showGhost;
            PlayerPrefs.SetInt("svit.ghost",trial.mastery.showGhost ? 1 : 0);
        }
        if (!pause && trial.mode == 9 && trial.lesson == 4 && ok) Restart(5);
        if (pause)
        {
            int up = Press(Key.UpArrow) || g?.dpad.up.wasPressedThisFrame == true ? -1 : Press(Key.DownArrow) || g?.dpad.down.wasPressedThisFrame == true ? 1 : 0;
            row = (row + up + 7) % 7;
            int change = Press(Key.LeftArrow) || g?.dpad.left.wasPressedThisFrame == true ? -1 : Press(Key.RightArrow) || g?.dpad.right.wasPressedThisFrame == true ? 1 : 0;
            if (row == 1)
                route = (route + change + Trials.titles.Length) % Trials.titles.Length;
            if (ok && row == 0)
                pause = false;
            if (ok && row == 1)
                Restart(route);
            if (row == 2 && (ok || change != 0) && trial.Open(3))
            {
                car.sport = !car.sport;
                Body();
                Restart(trial.mode);
            }
            if (row == 3 && change != 0)
            {
                car.assist = Clamp01(car.assist + change * .1f);
                PlayerPrefs.SetFloat("assist", car.assist);
            }
            if (row == 4 && (change != 0 || ok))
            {
                PlayerPrefs.SetInt("eco", 1 - PlayerPrefs.GetInt("eco"));
                Setup();
            }
            if (row == 5 && change != 0)
            {
                volume = Clamp01(volume + change * .1f);
                PlayerPrefs.SetFloat("audio", volume);
                Setup();
            }
            if (row == 6 && ok)
            {
                PlayerPrefs.Save();
                Application.Quit();
            }
        }
        else if (trial.results)
        {
            if (ok)
                Restart(trial.mode);
        }
        else
        {
            float turn = Axis(Key.D, Key.RightArrow) - Axis(Key.A, Key.LeftArrow);
            if (turn == 0 && g != null)
                turn = g.leftStick.x.ReadValue();
            float gas = Max(Axis(Key.W, Key.UpArrow), g?.rightTrigger.ReadValue() ?? 0);
            float brake = Max(Axis(Key.S, Key.DownArrow), g?.leftTrigger.ReadValue() ?? 0);
            bool hand = Held(Key.Space) || g?.buttonSouth.isPressed == true;
            float dt = Min(.0667f, Time.deltaTime);
            Replay(ref turn, ref gas, ref brake, ref hand, ref dt);
            accumulator += dt;
            const float step = 1f / 180;
            while (accumulator >= step && !trial.results)
            {
                float hit = car.Step(step, turn, gas, brake, hand, valley);
                if (hit > 2)
                    thud = 1;
                int oldLinks = trial.links;
                trial.Tick(step, car, hit, hand);
                if (trial.links > oldLinks) chime = 1;
                SampleStep(step, hit);
                accumulator -= step;
            }
            Pose(dt);
            Fx(dt, hand);
        }
        CourseFrame();
        bool showEvents = trial.mode == 4 && !trial.continuous;
        if (valley.eventRings.activeSelf != showEvents)
            valley.eventRings.SetActive(showEvents);
        AudioListener.pause = pause || trial.results;
    }
    void Pose(float dt)
    {
        V p = car.pos + car.vel * accumulator;
        p.y = Valley.Height(p.z) + .037f;
        root.SetPositionAndRotation(p, Quaternion.Euler(-Atan(Valley.Slope(p.z)) * Rad2Deg, 0, 0) * Quaternion.Euler(0, car.heading * Rad2Deg, 0));
        float settle = snap ? 1 : 1 - Exp(-dt * 12);
        pitch = Lerp(pitch, -car.load * 1.56f, settle);
        roll = Lerp(roll, car.lateral * .28f, settle);
        shell.localRotation = Quaternion.Euler(pitch, 0, roll);
        wheel += dt * (V.Dot(car.forward, car.vel) + car.gas * car.slip * 8) * 166;
        for (int i = 0; i < 4; i++)
            wheels[i].localRotation = Quaternion.Euler(0, i < 2 ? car.lockAngle * Rad2Deg : 0, 0) * Quaternion.Euler(wheel, 0, 0);
        Shader.SetGlobalVector("_Driver", p);
        Shader.SetGlobalVector("_Nose", car.forward);
        look = V.Lerp(look, car.vel * .43f, snap ? 1 : 1 - Exp(-dt * 5));
        cameraPull = Lerp(cameraPull, car.speed, snap ? 1 : 1 - Exp(-dt * 2.35f));
        cam.transform.position = p + look - cam.transform.forward * (32 + cameraPull * .55f);
        snap = false;
    }
}
