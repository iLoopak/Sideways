using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    void Grass(float x, float z, float y)
    {
        var a = P(x, z, y);
        for (int j = 0; j < 5; j++)
        {
            var b = a + new V(R(-.18f, .18f), R(.15f, .46f), R(-.12f, .12f));
            Face(j % 3 == 0 ? 0xd4bf59 : 0x819238, a, a + V.right * .074f, b, b);
        }
    }
    void Detail()
    {
        // Embedded freight siding across the west apron
        for (int j = -1; j <= 1; j += 2)
        {
            float x = -72 + j * .74f;
            Mark(x, 0, .18f, 52, metal, .024f);
            Mark(x + j * .03f, 0, .069f, 52, 0xaab3b7, .028f);
            for (int z = -24; z < 26; z += 2)
                Mark(x + j * .12f, z, .11f, .19f, metal, .026f);
        }
        for (int k = 0; k < 8; k++)
            Mark(-72, -22 + k * 6, .05f, 2, yellow, .026f);
        // Drainage strip and cast iron grilles
        for (int side = -1; side <= 1; side += 2)
        {
            Mark(0, 25.65f * side, 161, .28f, 0x535961, .021f);
            for (int a = -76; a < 77; a += 8)
            {
                Mark(a, 25.65f * side, .89f, .33f, metal, .025f);
                for (int j = -4; j <= 4; j++)
                    Mark(a + j * .092f, 25.65f * side, .03f, .29f, 0x9c9890, .03f);
                if (Abs(a) > 7 && Abs(Abs(a) - 57) > 7)
                    for (int j = 0; j < 28; j++)
                        Grass(a + R(-2, 2), -27.8f + R(-1.3f, 1.3f), .27f);
            }
            for (int j = 0; j < 3; j++)
            {
                float x = side * (23 - j * 2.6f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * 18;
                    int paint = j == 1 ? 0xcf5433 : 0x32818a;
                    for (int i = -9; i <= 9; i++)
                    {
                        Box(paint, P(x - 1.21f, z + i * .31f, .08f), .09f, 2.36f, .15f);
                        Box(paint, P(x + 1.21f, z + i * .31f, .08f), .09f, 2.36f, .15f);
                    }
                    for (int i = -2; i <= 2; i++)
                        Box(0xb4aba1, P(x + i * .46f, z - s * 3.03f, .1f), .04f, 2.29f, .06f);
                    Box(yellow, P(x + .61f, z - s * 3.04f, 1.73f), .32f, .33f, .05f);
                    Box(line, P(x - .7f, z - s * 3.04f, 1.83f), .32f, .12f, .05f);
                    Mark(x, z - s * 3.77f, 2.57f, .105f, yellow);
                    Segment(yellow, P(x - 1.28f, z - s * 3.77f, .022f), P(x - .18f, z - s * 4.87f, .022f), .13f);
                    Segment(yellow, P(x, z - s * 3.77f, .022f), P(x + 1.1f, z - s * 4.87f, .022f), .13f);
                }
            }
            for (int i = 0; i < 36; i++)
            {
                float x = side * R(10, 78);
                Tree(x, 26.8f, R(1, 2.9f));
            }
            for (int j = 0; j < 20; j++)
            {
                float x = side * R(3, 78);
                Tree(x, -41, R(.6f, 2.5f), -.45f);
                for (int k = 0; k < 9; k++)
                    Grass(x + R(-1, 1), R(-40.8f, -39.8f), 0);
            }
            for (int j = -1; j <= 1; j += 2)
            {
                float x = side * 25.55f, z = j * 13;
                Box(metal, P(x, z, 2.7f), .13f, .87f, 2.1f);
                for (int i = -1; i <= 1; i++)
                {
                    V a = P(x - side * .081f, z + i * .59f, 2.8f), b = a + V.up * .35f + V.forward * .27f;
                    Face(yellow, a, a + V.forward * .17f, b + V.forward * .17f, b);
                    Face(yellow, b, b + V.forward * .17f, a + V.up * .7f + V.forward * .17f, a + V.up * .7f);
                }
            }
        }
        for (int i = 0; i < 9; i++)
        {
            float z = -20 + i * 4.9f;
            if (Abs(z) < 6)
                continue;
            Mark(-3, z, .11f, 2.1f, yellow);
            Mark(3, z, .11f, 2.1f, yellow);
        }
        for (int i = 0; i < 3; i++)
        {
            float z = -11 + i * 1.3f;
            Segment(line, P(-1.1f, z, .03f), P(0, z + .62f, .03f), .19f);
            Segment(line, P(1.1f, z, .03f), P(0, z + .62f, .03f), .19f);
        }
        for (int i = 0; i < 18; i++)
            for (int j = 0; j < 2; j++)
                Box((i + j) % 2 == 0 ? line : metal, P(-5.4f + i * .6f, 30 + j * .6f, .027f), .6f, .025f, .6f);
        for (int s = -1; s <= 1; s += 2)
        {
            Box(metal, P(s * 5.7f, 30), .1f, 4, .1f);
            Box(0x12d8aa, P(s * 5.7f, 30, 1.68f), .19f, 2.3f, .23f);
        }
    }
}
