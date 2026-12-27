using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using static UnityEngine.Mathf;

// Audio pass only. Short excerpts of the riverside course.
// Re-anchor velocity and yaw to the native player each frame to avoid
// integration drift between the Mono and .NET maths implementations.
public class Valley
{
    public float Resolve(Motor m) => 0;
    public static bool Paved(Vector3 p) => true;
    public static float Slope(float z) => z > 30 ? .105f : 0;
}
public partial class Drive
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        new Drive().Mix(args[0],args[1],args[2]);
    }
    void Mix(string path,string output,string id)
    {
        rate = 48000;
        using var file = new BinaryWriter(File.Create(output));
        using var csv = File.OpenText(path);
        csv.ReadLine();
        var car = new Motor(){spec=Vehicle.Find(id)};
        var valley = new Valley();
        car.Reset(new Vector3(54,0,10),80);
        int gear=0;
        var samples = new float[rate/60];
        int links=0;
        while (!csv.EndOfStream)
        {
            var fields = csv.ReadLine().Split(',');
            if(fields[0]!=id)continue;
            int frame=int.Parse(fields[1]);
            if(int.Parse(fields[16])>links) chime=1;
            links=int.Parse(fields[16]);
            fields=fields[1..];
            float F(int index) => float.Parse(fields[index]);
            if(F(13)>2)thud=1;
            car.pos = new Vector3(F(2),0,F(3));
            car.yaw = F(6);
            float slipAngle = F(5)*Deg2Rad;
            car.vel = (car.forward*Cos(slipAngle)+car.right*Sin(slipAngle))*F(4);
            for (int n=0; n<3; n++)
                car.Step(1f/180,F(8),F(9),F(10),bool.Parse(fields[11]),valley);
            int next=gear;
            if (car.speed>=car.spec.gear*(gear+1)) next++;
            else if (gear>0 && car.speed<car.spec.gear*gear-1.55f) next--;
            if (next!=gear) thud=.22f;
            gear=next;
            pedal=car.gas;
            tyre=car.slip;
            timbre=(car.spec.pitch-1)*4;
            rpm=car.spec.pitch*(28+Min(155,car.speed*7/(1+.38f*gear)+car.gas*28+car.slip*37));
            OnAudioFilterRead(samples,1);
            if(frame>=239 && frame<1079) foreach (float sample in samples) file.Write(sample);
        }

    }
}
