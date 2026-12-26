using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using static UnityEngine.Mathf;

// Audio pass only. The recorded drive has no gravel or collision events.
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
        new Drive().Mix(args[0],args[1]);
    }
    void Mix(string path,string output)
    {
        rate = 48000;
        using var file = new BinaryWriter(File.Create(output));
        using var csv = File.OpenText(path);
        csv.ReadLine();
        var car = new Motor();
        var valley = new Valley();
        car.Reset(new Vector3(54,0,10),80);
        int gear=0;
        var samples = new float[rate/60];
        int stage=0, links=0;
        while (!csv.EndOfStream)
        {
            var fields = csv.ReadLine().Split(',');
            if(int.Parse(fields[0])!=stage)
            {
                stage++;
                file.Write(new byte[123*samples.Length*4]);
                gear=links=0;
                car.Reset(new Vector3(54,0,10),80);
            }
            if(int.Parse(fields[16])>links) chime=1;
            links=int.Parse(fields[16]);
            fields=fields[1..];
            float F(int index) => float.Parse(fields[index]);
            if (F(13)!=0 || bool.Parse(fields[12])) throw new Exception("Expected paved route without contacts");
            car.pos = new Vector3(F(2),0,F(3));
            car.yaw = F(6);
            float slipAngle = F(5)*Deg2Rad;
            car.vel = (car.forward*Cos(slipAngle)+car.right*Sin(slipAngle))*F(4);
            for (int n=0; n<3; n++)
                car.Step(1f/180,F(8),F(9),F(10),bool.Parse(fields[11]),valley);
            int next=gear;
            if (car.speed>=10*(gear+1)) next++;
            else if (gear>0 && car.speed<10*gear-1.55f) next--;
            if (next!=gear) thud=.22f;
            gear=next;
            pedal=car.gas;
            tyre=car.slip;
            rpm=28+Min(155,car.speed*7/(1+.38f*gear)+car.gas*28+car.slip*37);
            OnAudioFilterRead(samples,1);
            foreach (float sample in samples) file.Write(sample);
        }
        file.Write(new byte[123*samples.Length*4]);
    }
}
