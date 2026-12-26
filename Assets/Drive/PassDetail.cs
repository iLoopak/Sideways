using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    void Verge(int i, int side)
    {
        V At(int z, float offset, float y) => P(EdgeOrigin(z, side) + side * offset, z, y);
        // Seam-matched continuous gravel verge and a shallow run-off channel.
        void Band(float a, float b, float low, float high, int color)
        {
            V u = At(i, a, low), v = At(i + 1, a, low), q = At(i + 1, b, high), r = At(i, b, high);
            if (side > 0)
                Face(color, u, v, q, r);
            else
                Face(color, r, q, v, u);
        }
        Band(5.36f, 6.6f, -.014f, -.054f, 0x94866c);
        if (i < 45)
            return;
        Band(6.6f, 7.23f, -.054f, -.18f, 0x757340);
        Band(7.23f, 7.68f, -.18f, -.21f, 0x534f37);
        Band(7.68f, 8.5f, -.21f, -.02f, 0x716f41);
        Band(8.5f, 9.3f, -.02f, -.12f, 0x879149);
        // Delineators point into the apex and face the approach from the works.
        float center = 30 + PI * 9 + Round((i - 30 - PI * 9) / (18 * PI)) * PI * 18;
        if (side == Sign(Road(i)) && Abs(i - center) < 8 && i % 5 == 0)
        {
            V p = At(i, 6.85f, .96f);
            V along = new V(1, 0, -.8f * side);
            along.Normalize();
            Pipe(metal, p - V.up * 1.12f, p + V.up * .66f, .044f);
            V a = p - along * .53f, b = p + along * .53f;
            Face(line, a, b, b + V.up * .74f, a + V.up * .74f);
            for (int j = 0; j < 2; j++)
            {
                V q = p + new V(-.018f * side, 0, -.024f) + along * side * (.4f - .45f * j);
                V tip = q + V.up * .37f - along * side * .28f;
                V w = along * side * .18f;
                Face(red, q, q - w, tip - w, tip);
                Face(red, tip, tip - w, q - w + V.up * .74f, q + V.up * .74f);
            }
        }
        if (i >= 118 && i <= 151 && side == -1)
        {
            float H(int z) => .26f + 1.6f * Sin((z - 118) * PI / 34);
            var p = At(i, 8.67f, 0);
            var q = At(i + 1, 8.67f, 0);
            V edge = V.right * .31f;
            Face(0x887d66, p + edge - V.up * .22f, q + edge - V.up * .22f, q + edge + V.up * H(i + 1), p + edge + V.up * H(i));
            Face(0x766a52, q - edge - V.up * .22f, p - edge - V.up * .22f, p - edge + V.up * H(i), q - edge + V.up * H(i + 1));
            Segment(0xb7af97, p + V.up * H(i), q + V.up * H(i + 1), .7f, .128f);
            for (int j = 0; j < 4; j++)
                if (j * .37f < Min(H(i), H(i + 1)))
                    Segment(0x675e51, p + V.up * j * .37f, q + V.up * j * .37f, .64f, .025f);
        }
        // Windrows collect along the edge lines. Keep their distribution patchy.
        float debris = PerlinNoise(i * .21f, side + 3.1f);
        for (int j = 0; j < 60 * Max(0, debris - .36f); j++)
        {
            float z = i + R(0, 1);
            V a = P(EdgeOrigin(z, side) + side * (5.34f - Pow(Random.value, 3) * 1.62f), z, .037f);
            V b = Quaternion.Euler(0, R(-180, 180), 0) * V.forward * R(.054f, .165f);
            V w = V.Cross(b, V.up) * .42f;
            Face(j % 3 == 0 ? 0xc78b38 : 0x9c692e, a, a + w + b * .55f, a + b, a - w + b * .56f);
        }
    }
}
