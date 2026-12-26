using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // Small fenced transformer yard at the foot of the pass.
    void Substation()
    {
        const int tank = 0x567976, porcelain = 0xd8c49c;
        V At(float x, float z, float y = 0) => new(-12 + x, .85f + y, 34 + z);
        Box(0x958c7c, At(0, 0, -1), 8, 1, 7.6f);
        Shade(-12, 34, 8, 7.6f, 1.32f, .8f);
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -1.96f : 1.96f;
            Box(metal, At(x, 0), 2.45f, .21f, 3.2f);
            Box(tank, At(x, 0, .21f), 1.59f, 1.78f, 2.74f);
            Box(0x81a39d, At(x, 0, 1.99f), 1.74f, .09f, 2.95f);
            for (int s = -1; s <= 1; s += 2)
                for (int j = -7; j <= 7; j++)
                    Box(0x416468, At(x + s * .97f, j * .167f, .39f), .48f, 1.41f, .072f);
            Pipe(tank, At(x - .72f, .86f, 2.35f), At(x + .72f, .86f, 2.35f), .29f);
            Box(yellow, At(x, -1.385f, 1.2f), .42f, .32f, .025f);
            for (int j = -1; j <= 1; j++)
            {
                V q = At(x + j * .57f, -.74f, 2.08f);
                Pipe(0x44332f, q, q + V.up * .74f, .074f, 6);
                for (int k = 1; k < 6; k++)
                    Pipe(porcelain, q + V.up * k * .11f, q + V.up * (k * .11f + .047f), .15f, 8);
                V end = At(x + j * .57f, 2.5f, 4.1f);
                V mid = (q + end) / 2 + V.up * .07f;
                Pipe(metal, q + V.up * .74f, mid, .029f, 4);
                Pipe(metal, mid, end, .029f, 4);
            }
            Box(metal, At(x, 2.5f), .16f, 4.29f, .16f);
            Box(metal, At(x, 2.5f, 4), 2.27f, .14f, .16f);
        }
        void Fence(V a, V b)
        {
            for (int i = 0; i < 4; i++)
            {
                var q = V.Lerp(a, b, i * .25f);
                Box(metal, q, .092f, 1.73f, .092f);
                for (int j = 0; j < 10; j++)
                    Box(0x64716a, V.Lerp(a, b, (10 * i + j) / 40f), .024f, 1.51f, .024f);
            }
            foreach (float h in new[] { .18f, 1.5f })
                Segment(metal, a + V.up * h, b + V.up * h, .065f, .067f);
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Fence(At(-3.88f * s, -3.64f * s), At(3.88f * s, -3.64f * s));
            Fence(At(3.88f * s, -3.64f * s), At(3.88f * s, 3.64f * s));
        }
        for (int i = 0; i < 125; i++)
        {
            float z = R(31, 44);
            Grass(Road(z) - R(6.7f, 8.3f), z, -.12f);
        }
        for (int i = 0; i < 14; i++)
            Tree(R(-16, -8), R(38.1f, 42), R(.95f, 3.14f));
    }
}
