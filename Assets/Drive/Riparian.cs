using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // Bend reed blades toward the bank, using the sampled bed for the roots.
    void Sedge(float x, float z, float size)
    {
        V foot = new(x, Land(x,z) - .06f, z);
        for (int j = 0; j < 11; j++)
        {
            float a = j * 2.4f;
            V wind = new(Cos(a), 0, Sin(a));
            V blade = V.Cross(wind,V.up) * .056f * size;
            V root = foot + wind * R(.02f,.23f);
            V tip = root + size * (wind * R(.16f,.53f) + V.up * R(.29f,.92f));
            V fold = V.Lerp(root,tip,.6f) + V.up * .092f * size;
            Face(j % 3 == 0 ? 0x81843b : 0x50602c, root - blade, root + blade, fold + blade * .63f, fold - blade * .63f);
            Face(j % 3 == 0 ? 0xc3ac59 : 0x899037, fold - blade * .63f, fold + blade * .63f, tip, tip);
        }
    }

    void Banks()
    {
        // At both ends, water slips under a break in the exposed bedding.
        foreach (float end in new[] { 61f, 96.6f })
        {
            surface = 230;
            for (int j = 0; j < 24; j++)
            {
                float z = end + R(-1.48f,1.48f);
                float x = Beck(z) + R(-4,4);
                float radius = R(.7f,1.65f);
                Outcrop(x,z,radius, R(.62f,1.7f), R(1.7f,3.8f), -2.35f);
            }
            surface = 255;
            for (int j = 0; j < 8; j++)
            {
                float z = end + Sign(end - 77) * R(1,4);
                Tree(Beck(z) + R(-4,4),z,R(1.6f,3.9f));
            }
        }
        for (int j = 0; j < 320; j++)
        {
            float z = R(57,100);
            int side = j % 2 == 0 ? 1 : -1;
            float x = Beck(z) + side * R(2.2f,7.3f);
            if (Land(x,z) < Water(z) - .08f) continue;
            if (j % 4 == 0)
            {
                surface = 230;
                Outcrop(x,z,R(.42f,1.4f),R(.46f,1.21f),R(.47f,1.56f),Land(x,z) - Height(z) - .31f);
                surface = 255;
            }
            else Sedge(x,z,R(.81f,1.49f));
        }
        // Small broadleaf shrubs beneath the canopy, leaving openings to the water.
        for (int i = 0; i < 76; i++)
        {
            float z = R(59,99);
            float x = Beck(z) + (i % 3 == 0 ? R(4.2f,6.6f) : -R(4.2f,8));
            if (Road(z) - x > 8.7f) Tree(x,z,R(1.2f,3.82f));
        }
        // Break up the sterile lawn outside the mill gates.
        for (int i = 0; i < 225; i++)
        {
            float z = R(32,54);
            float x = Road(z) - R(7.7f,16.3f);
            if (x < -7.5f && z < 40) continue;
            if (i % 12 == 0) Tree(x,z,R(.94f,3.53f));
            else Sedge(x,z,R(.48f,1.16f));
        }
    }
}
