using UnityEngine;
using System;
using static System.Math;

// Flat, unobstructed test pad. Motor.cs is compiled directly from the game.
public class Valley
{
    public float Resolve(Motor m) => 0;
    public static bool Paved(Vector3 p) => true;
    public static float Slope(float z) => 0;
    const int hz = 180;
    static void Check(bool success, string failure)
    {
        if (!success)
            throw new Exception(failure);
    }
    static void Main(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var world = new Valley();
        if(args.Length>0){ FleetBench.Run(world); return; }
        foreach (bool rs in new[] { false, true })
        {
            Console.WriteLine(rs ? "Vela RS" : "Vela 240");
            float neutralRecovery = 0;
            foreach (string test in new[] { "release", "counter", "hand", "feint", "brake", "slalom", "small", "half", "full", "reverse", "idle" })
            {
                Motor car = new()
                {
                    sport = rs
                };
                car.Reset(Vector3.zero, 0);
                float peak = 0, settled = 0;
                for (int i = 0; i < 10 * hz; i++)
                {
                    float t = (float)i / hz;
                    float turn = t < 1.4f ? 0 : 1, gas = 1, brake = 0;
                    bool hand = test == "hand" && t >= 1.4f && t < 1.85f;
                    if (test == "feint" && t >= 1 && t < 1.5f)
                        turn = -1;
                    if (test == "brake" && t >= 1.4f && t < 1.83f)
                    {
                        brake = .48f;
                        gas = 0;
                    }
                    if (test == "slalom")
                        turn *= Sign(Sin((t - 1.4f) * 2));
                    if (test == "half")
                        turn *= .5f;
                    if (test == "small")
                        turn *= .2f;
                    if (t >= 3 && (test == "release" || test == "counter"))
                        turn = test == "counter" && t < 3.45f ? -.7f : 0;
                    if (test == "reverse")
                    {
                        turn = -.5f;
                        gas = 0;
                        brake = 1;
                    }
                    if (test == "idle")
                    {
                        gas = 0;
                        hand = true;
                    }
                    car.Step(1f / hz, turn, gas, brake, hand, world);
                    peak = Max(peak, Abs(car.angle));
                    if (t >= 3 && Abs(car.angle) > 5)
                        settled = t - 3;
                }
                Console.WriteLine($"{test,-10} peak {peak,6:F2} final {car.angle,7:F2} speed {car.speed,6:F2} m/s" + (test == "release" || test == "counter" ? $" recovery {settled:F3}s" : ""));
                if (test == "release" || test == "counter")
                    Check(settled < 1.5f && peak > 30, "Slide latched after steering release");
                if (test == "release")
                    neutralRecovery = settled;
                if (test == "counter")
                    Check(settled < neutralRecovery, "Countersteering must shorten the slide recovery");
                if (test == "half")
                    Check(Abs(car.angle)>10 && Abs(car.angle)<26, "Half steering should support a shallow drift");
                if (test == "idle")
                    Check(peak == 0 && car.speed == 0, "Stationary spin");
                if (test == "small")
                    Check(peak < 6, "Unstable small correction");
                if (test == "full")
                    Check(Abs(car.angle) > 28 && Abs(car.angle) < 52, "Lost sustained corner");
            }
            // 30 uninterrupted simulated minutes per tune. Do not reset between maneuvers.
            Motor m = new()
            {
                sport = rs
            };
            m.Reset(Vector3.zero, 0);
            float maxSpeed = 0, maxSlip = 0, travel = 0, drifting = 0;
            int links = 0, last = 0;
            for (int i = 0; i < 1800 * hz; i++)
            {
                float t = (float)i / hz;
                float steer = (float)Sin(t * 1.12) * (t % 24 < 18 ? 1 : .15f);
                float throttle = t % 24 < 14 ? 1 : .65f;
                bool hand = t % 37 < .19f;
                m.Step(1f / hz, steer, throttle, 0, hand, world);
                Check(float.IsFinite(m.speed) && float.IsFinite(m.angle) && float.IsFinite(m.yaw), "Non-finite state");
                travel += m.speed / hz;
                maxSpeed = Max(maxSpeed, m.speed);
                maxSlip = Max(maxSlip, Abs(m.angle));
                if (Abs(m.angle) > 15 && Abs(m.angle) < 65 && m.speed > 5)
                {
                    drifting += 1f / hz;
                    if (last != 0 && last != Sign(m.angle))
                        links++;
                    last = Sign(m.angle);
                }
            }
            Console.WriteLine($"1800 s simulated, {travel / 1000:F2} km, peak {maxSpeed:F2} m/s, peak slide {maxSlip:F2} deg, {drifting:F1} s in 15-65 deg band, {links} direction changes");
            Check(maxSpeed < 38 && links > 100 && maxSlip < 85, "Instability or no transitions");
        }
    }
}
