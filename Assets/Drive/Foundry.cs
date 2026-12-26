using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    void Pipe(int c, V start, V end, float r, int sides = 10)
    {
        V dir = (end - start).normalized;
        V a = V.Cross(dir, Abs(dir.y) > .9f ? V.right : V.up).normalized * r;
        V b = V.Cross(dir, a);
        V At(int i) => a * Cos(i * 2 * PI / sides) + b * Sin(i * 2 * PI / sides);
        for (int i = 0; i < sides; i++)
        {
            var u = At(i);
            var v = At(i + 1);
            Face(c, start + u, start + v, end + v, end + u);
            Face(c, end, end + u, end + v, end);
        }
    }

    void Pallet(float x, float z, int levels)
    {
        for (int j = 0; j < levels; j++)
        {
            float y = .15f * j;
            for (int i = -1; i <= 1; i++)
                Box(0x865337, P(x + i * .46f, z, y), .103f, .11f, .88f);
            for (int i = -3; i <= 3; i++)
                Box(i % 2 == 0 ? 0xc48753 : 0xdfaf79, P(x, z + i * .124f, y + .11f), 1.18f, .04f, .103f);
        }
        Shade(x, z, 1.14f, .8f, .9f, .77f);
    }

    void YardEquipment()
    {
        // Spare pallets, a parked counterbalance truck and banded crates in the loading strip.
        Load("Lift", P(-18, -18));
        Wall(-18, -17.9f, 1.17f, 2.52f);
        Pallet(-18, -16.13f, 2);
        Wall(-18, -16.13f, 1.19f, .89f);
        Pallet(-18, -20.4f, 6);
        Wall(-18, -20.4f, 1.2f, .91f);
        for (int j = 0; j < 3; j++)
        {
            float z = 15.8f + 1.35f * j;
            Pallet(18, z, 1);
            for (int i = -1; i < 2; i++)
            {
                Box(0x996c49, P(18 + i * .373f, z, .16f), .36f, .81f, .81f);
                Box(0xba9564, P(18 + i * .373f, z, .97f), .36f, .035f, .81f);
                Box(0x463d39, P(18 + i * .373f, z, .14f), .035f, .88f, .83f);
            }
            Wall(18, z, 1.22f, .95f);
        }
        Pallet(18, 20, 5);
        Wall(18, 20, 1.22f, .95f);
        for (int s = -1; s <= 1; s += 2)
        {
            // Individual bollards guard the loading corners.
            for (int z = -1; z <= 1; z += 2)
                Post(25.15f * s, 14 * z);
        }
    }

    void Services(float x, float z, float width, float height)
    {
        const int alloy = 0xb3b4a1, oxide = 0x9b4832;
        float roof = height + .28f;
        for (int side = -1; side <= 1; side += 2)
        {
            float end = x + side * (width * .5f + .045f);
            Box(0x847867, P(end, z), .16f, .66f, 12);
            Box(0xd0b899, P(end, z, 2.26f), .13f, .095f, 12);
            for (int j = -1; j <= 1; j++)
            {
                float u = z + j * 3.86f;
                Box(0x36505a, P(end, u, 1.15f), .21f, 1.02f, 3.35f);
                for (int k = -2; k <= 2; k++)
                    Box(k == 1 ? 0x85a4aa : 0x537989, P(end + .108f * side, u + k * .637f, 1.23f), .032f, .87f, .57f);
                Box(alloy, P(end, u, 1.07f), .38f, .085f, 3.53f);
            }
            float down = end + .147f * side;
            Pipe(alloy, P(down, z - 5.67f), P(down, z - 5.67f, roof), .08f);
            for (int j = 0; j < height; j += 2)
                Pipe(metal, P(down, z - 5.67f, j + .33f), P(down, z - 5.67f, j + .41f), .106f);
            Pipe(metal, P(end, z - 6.24f, roof), P(end, z + 6.24f, roof), .11f);
            Box(metal, P(x, z + side * 6.23f, height - .09f), width + .61f, .22f, .15f);
            for (int j = 0; j < width / 6 - 1; j++)
            {
                float u = x - width * .5f + 6.15f * (j + 1);
                Pipe(0x59665f, P(u, z + 6.195f * side), P(u, z + 6.195f * side, height), .066f);
            }
        }
        float sign = Sign(x);
        float ax = x - sign * (width * .5f - 1.6f);
        float az = z + (x > 0 ? 4.7f : -4.7f);
        for (int j = 0; j < 2; j++)
        {
            float a = ax + sign * j * 1.72f;
            Box(0x34454b, P(a, az, roof), 1.52f, .18f, 1.64f);
            Box(0xc9cbbd, P(a, az, roof + .18f), 1.42f, .77f, 1.51f);
            Pipe(0x233541, P(a, az, roof + .95f), P(a, az, roof + .99f), .56f, 20);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72;
                V v = Quaternion.Euler(0, angle, 0) * V.forward * .26f;
                Box(0x778387, P(a, az, roof + 1) + v, .176f, .023f, .46f, angle + 18);
            }
            for (int i = -4; i <= 4; i++)
                Box(metal, P(a + i * .14f, az - .76f, roof + .27f), .05f, .56f, .025f);
        }
        float ux = ax + sign * 3.22f;
        Pipe(oxide, P(ux, z - 5.82f, roof + .36f), P(ux, z + 5.82f, roof + .36f), .145f);
        for (int j = -5; j <= 5; j += 2)
            Box(0x40525c, P(ux, z + j, roof), .47f, .24f, .2f);
        // Faded white plant numbers on the end wall, drawn as enamel bars.
        int digit = (x < 0 ? 1 : 3) + (z > 0 ? 1 : 0);
        int mask = new[] { 0, 6, 91, 79, 102 }[digit];
        float px = x - sign * (width / 2 + .102f);
        Box(0x1e5159, P(px, z + 2.38f, 2.48f), .087f, 1.29f, 1.13f);
        for (int k = 0; k < 7; k++)
        {
            if ((mask & (1 << k)) == 0)
                continue;
            bool horizontal = k == 0 || k == 3 || k == 6;
            float yy = k == 0 ? .46f : k == 3 ? -.46f : k == 6 ? 0 : k == 1 || k == 5 ? .23f : -.23f;
            float dz = horizontal ? 0 : (k <= 2 ? 1 : -1) * .28f * sign;
            Box(line, P(px - sign * .05f, z + 2.38f + dz, 3.07f + yy), .038f, horizontal ? .108f : .43f, horizontal ? .62f : .106f);
        }
    }

    void Bank()
    {
        for (int i = -82; i <= 82; i++)
        {
            float z = -40.85f + R(-.26f, .13f);
            for (int j = 0; j < 4; j++)
            {
                float r = R(.13f, .49f);
                V p = P(i + R(-.35f, .35f), z - R(.06f, .8f), -.74f);
                V Top(int k, float level) => p + new V(r * Cos(k * PI / 3) * level, r * (1.55f - level), r * Sin(k * PI / 3) * level);
                int c = j % 3 == 0 ? 0x716a57 : 0x918a72;
                for (int k = 0; k < 6; k++)
                {
                    Face(c, Top(k, 1), Top(k, .55f), Top(k + 1, .55f), Top(k + 1, 1));
                    Face(c, Top(k, .55f), p + V.up * r * 1.36f, Top(k + 1, .55f), Top(k + 1, .55f));
                }
            }
            if (i % 4 == 0)
                for (int j = 0; j < 16; j++)
                    Grass(i + R(-1, 1), z + .34f, -.27f);
        }
    }
}
