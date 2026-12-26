using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // The widened hairpin is a timber landing. A broken white line marks
    // the through lane, with the sweep of the apron left clear to turn.
    void Landing()
    {
        for (int i = 153; i < 189; i += 4)
            Segment(0xe4ddbb, P(Road(i) + 4.93f, i, .028f), P(Road(i + 1) + 4.93f, i + 1, .028f), .13f);
        for (int z = 166; z <= 176; z += 2)
        {
            V u = P(EdgeOrigin(z, 1) + 4.74f, z, .022f);
            V v = P(EdgeOrigin(z + 1, 1) + 3.75f, z + 1, .022f);
            Segment(0xe1aa45, u, v, .19f);
        }
        // Split bark, sawn ends, and orange paint on selected cut faces.
        for (int layer = 0; layer < 5; layer++)
            for (int j = 0; j < 8 - layer; j++)
            {
                float x = 39.05f + .43f * (j + layer * .5f);
                float y = .2f + layer * .366f;
                V a = P(x, 167 + R(-.26f, .29f), y);
                V b = P(x, 174 + R(-.32f, .22f), y);
                float r = R(.19f, .219f);
                Pipe(j % 3 == 0 ? 0x684636 : 0x80563b, a, b, r);
                Pipe((j + layer) % 4 == 1 ? 0xff8939 : 0xf0c78a, a, a - V.forward * .026f, r * .88f);
                Pipe(0xdba567, b, b + V.forward * .024f, r * .88f);
                Pipe(0xb58551, a - V.forward * .026f, a - V.forward * .032f, r * .44f);
                if (layer == 4 || j == 0)
                    Pipe(0xa67247, a + V.up * r * .95f, b + V.up * r * .95f, .022f, 4);
            }
        Shade(40.44f, 170.5f, 3.4f, 7.1f, 1.35f, .91f);
        foreach (float z in new[] { 167.8f, 173.1f })
        {
            Box(metal, P(38.76f, z, -.35f), .145f, 1.84f, .15f);
            Box(yellow, P(38.76f, z, 1.36f), .154f, .22f, .16f);
        }
    }

    // Layered rock faces alongside the cut, with talus at the foot.
    void Outcrop(float x, float z, float w, float depth, float height, float foot = -.43f)
    {
        V origin = P(x, z, foot);
        float tilt = R(-.34f, .28f);
        float lean = R(-.18f, .46f);
        V[] ring = new V[9];
        for (int i = 0; i < ring.Length; i++)
        {
            float angle = 2 * PI * (i + R(-.18f, .18f)) / ring.Length;
            ring[i] = new V(w * Cos(angle), R(-.23f, .19f), depth * Sin(angle));
            ring[i].y += ring[i].x * tilt;
        }
        V Rim(int i, int layer)
        {
            V v = ring[i % ring.Length];
            float f = layer / 4f;
            float fracture = Sin(i % ring.Length * 11.6f + layer * 7.79f + z);
            float taper = 1 - .48f * f * f + fracture * .16f;
            return origin + v * taper + V.up * (height * f + .16f * fracture) + V.right * w * lean * f;
        }
        for (int i = 0; i < ring.Length; i++)
        {
            for (int k = 0; k < 4; k++)
            {
                int tint = k == 1 ? 0x716859 : k == 3 ? 0xa39a81 : 0x887f70;
                Face(tint, Rim(i, k), Rim(i, k + 1), Rim(i + 1, k + 1), Rim(i + 1, k));
            }
            V crown = origin + V.up * (height + .07f);
            Face(0x88826b, crown, Rim(i + 1, 4), Rim(i, 4), crown);
        }
        Shade(x, z, w, depth, Max(w, depth), .82f);
    }

    void Cutting()
    {
        surface = 230;
        for (int i = 0; i < 16; i++)
        {
            float z = 102 + i * 1.45f;
            float size = Sin(PI * (i + 1) / 17);
            Outcrop(Road(z) - R(11.45f, 13.4f), z, R(1.6f, 2.72f), R(1.18f, 2.49f), .89f + size * R(1.5f, 4.65f));
            for (int j = 0; j < 3; j++)
            {
                float p = z + R(-1, 1);
                Outcrop(Road(p) - R(8.46f, 9.68f), p, R(.31f, .98f), R(.27f, .81f), R(.61f, 1.23f));
            }
        }
        surface = 255;
        for (int i = 0; i < 84; i++)
        {
            float z = R(102, 125);
            float x = Road(z) - R(8.15f, 10.1f);
            Grass(x, z, -.16f);
            if (i % 7 == 0)
                Tree(x, z, R(.96f, 2.96f));
        }
    }
}
