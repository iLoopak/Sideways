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
        passing = new Passage(valley);
        car.spec=Restore(trial.Open(3));
        root=new GameObject(car.spec.name).transform;
        car.assist = PlayerPrefs.GetFloat("assist", .8f);
        volume = PlayerPrefs.GetFloat("audio", .65f);
        Setup();
        Body();
        Effects();
        ReadSky();
        trial.mastery.showGhost = PlayerPrefs.GetInt("svit.ghost",1) != 0;
        Restart(4);
        BootBoard();
        InitRoads();
        StartCoroutine(PrimeTyres());
        TestStart();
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
    void Restart(int id,ShiftRun ticket=default)
    {
        CountRestart();
        if (!trial.Open(id))
        {
            trial.Tell(id == 8 ? "Bronze all three lines first" : "Earn a bronze to unlock");
            return;
        }
        touched=false;
        trial.Start(id, car,true,ticket);
        valley.Access(id);
        SetCourse();
        SetStreet();
        SetDuel();
        gear = 0;
        accumulator = 0;
        mist.Clear();
        if(mist.isPaused)mist.Play();
        ClearContacts();
        heat = 0;
        snap = true;
        pause = false;
        page=Page.Drive;
        if(id==4&&preset!=0)weatherTicks=0;
        RunLight();
        AudioListener.pause=false;
    }
    partial void CountRestart();
    partial void TestStart();
    partial void Replay(ref float turn, ref float gas, ref float brake, ref bool hand, ref float dt);
    partial void SampleStep(float dt, float impact);
    void Update()
    {
        var k = Keyboard.current;
        var g = Gamepad.current;
        if(hintKeyboard!=k||keyboardLayout!=k?.keyboardLayout)RefreshKeyText(k);
        bool Held(Key key) => k != null && k[key].isPressed;
        int Axis(Key a, Key b) => (Held(a) || Held(b)) ? 1 : 0;
        if (k != null && k.anyKey.wasPressedThisFrame)
            pad = false;
        if (g != null && (g.wasUpdatedThisFrame && (g.selectButton.wasPressedThisFrame || g.leftStickButton.wasPressedThisFrame || g.rightStickButton.wasPressedThisFrame || g.leftTrigger.isPressed || g.buttonWest.wasPressedThisFrame || g.dpad.IsPressed() || g.leftStick.ReadValue().magnitude > .12f || g.rightTrigger.isPressed || g.rightShoulder.wasPressedThisFrame || g.buttonNorth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.leftShoulder.wasPressedThisFrame || g.startButton.wasPressedThisFrame || g.buttonSouth.wasPressedThisFrame)))
            pad = true;
        if(Navigate(k,g,Mouse.current))return;
        if(!trial.results)
        {
            float turn = Axis(driveKeys[(int)Act.Right], Key.RightArrow) - Axis(driveKeys[(int)Act.Left], Key.LeftArrow);
            if (turn == 0 && g != null)
                turn = g.leftStick.x.ReadValue();
            float gas = Max(Axis(driveKeys[(int)Act.Gas], Key.UpArrow), g?.rightTrigger.ReadValue() ?? 0);
            float brake = Max(Axis(driveKeys[(int)Act.Brake], Key.DownArrow), g?.leftTrigger.ReadValue() ?? 0);
            bool hand = Held(driveKeys[(int)Act.Slide]) || g?[controls[(int)Act.Slide]].isPressed == true;
            float dt = Min(.0667f, Time.deltaTime);
            Replay(ref turn, ref gas, ref brake, ref hand, ref dt);
            if(trial.mode==Chain.Id){
                // Local bullet time. The same accumulator feeds the entire field.
                float rate=trial.arcade.Rate;
                dt*=rate;
                var vapor=mist.main;vapor.simulationSpeed=rate;
            }
            accumulator += dt;
            const float step = 1f / 180;
            while (accumulator >= step && !trial.results)
            {
                float hit = Ridge.Rival(trial.mode)
                    ? trial.duel.Step(valley,new Duel.Input{turn=turn,gas=gas,brake=brake,hand=hand})
                    : car.Step(step, turn, gas, brake, hand, valley);
                if (valley.traffic!=null) IncidentFrame();
                else if (hit > 2)
                    thud = 1;
                int oldLinks = trial.links;
                int previousMode=trial.mode;
                if(previousMode==4){
                    trial.fixedPractice=preset!=0;
                    if(preset==0)skyTicks++;
                    weatherTicks++;
                }
                trial.Tick(step, car, hit, hand);
                if(previousMode!=trial.mode){
                    valley.Access(trial.mode);
                    if(liveSky)mist.Clear();
                }
                if (trial.links > oldLinks) chime = 1;
                if(hit>0)touched=true;
                SampleStep(step, hit);
                accumulator -= step;
            }
            Pose(dt);
            if(trial.mode==Chain.Id)FrameCrossing();
            RunLight(brake);
            Passages(dt);
            near=Nearby();
            Fx(dt, hand);
        }
        CourseFrame();
        if(Ridge.Rival(trial.mode))DuelFrame();
        if(valley.traffic!=null) StreetFrame();
        AudioListener.pause = pause || trial.results;
        if(trial.results)Show(Page.Result);
    }
    void Pose(float dt)
    {
        V p = car.pos + car.vel * accumulator;
        p.y = Quays.Depth(p.z) + .037f;
        root.SetPositionAndRotation(p, Quaternion.Euler(-Atan(Valley.Slope(p.z)) * Rad2Deg, 0, 0) * Quaternion.Euler(0, car.heading * Rad2Deg, 0));
        float settle = snap ? 1 : 1 - Exp(-dt * (car.spec.spring*1.5f));
        pitch = Lerp(pitch, -car.load * 1.56f, settle);
        roll = Lerp(roll, car.lateral * .28f, settle);
        // Bound cosmetic travel at the furthest axle inside the cut wheel arches.
        // Leave the contact positions and simulated load transfer unchanged.
        float travel=Deg2Rad*(Abs(pitch)*1.61f+Abs(roll)*1.04f);
        float scale=.032f/Max(.032f,travel);
        shell.localRotation = Quaternion.Euler(pitch*scale, 0, roll*scale);
        wheel += dt * (V.Dot(car.forward, car.vel) + car.gas * car.slip * 8) * (car.spec.legacy?166:Rad2Deg/car.spec.radius);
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
