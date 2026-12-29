using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // One world-space mask for ground contact, independent of the shadow camera.
    const int Width = 2048, Depth = 1536;
    byte[] contact = new byte[Width * Depth];
    // The original apron atlas ends at 237 m. Use a second, coarser sheet
    // from the orchard so the factory shadows cannot wrap onto the ridge.
    readonly byte[] ridgeShade=new byte[512*1536];
    byte[] quayShade=new byte[1152*512];
    void Shade(float x, float z, float w, float l, float spread, float darkness)
    {
        bool upper=z>=228;
        int scale=upper?2:5,width=upper?512:Width,depth=upper?1536:Depth;
        byte[] sheet=upper?ridgeShade:contact;
        int u = upper?RoundToInt((x+128)*2):RoundToInt((x + 100) * 5)+840;
        int v = upper?RoundToInt((z-220)*2):RoundToInt((z + 70) * 5);
        if(x>95 && z<56){
            scale=2;width=1152;depth=512;sheet=quayShade;
            u=RoundToInt((x-80)*2);v=RoundToInt((z+200)*2);
        }
        int rx = CeilToInt((w * .5f + spread) * scale), rz = CeilToInt((l * .5f + spread) * scale);
        for (int j = Max(0, v - rz); j < Min(depth, v + rz + 1); j++)
            for (int i = Max(0, u - rx); i < Min(width, u + rx + 1); i++)
            {
                float a = Max(0, Abs(i - u) / (float)scale - w * .5f);
                float b = Max(0, Abs(j - v) / (float)scale - l * .5f);
                float f = Clamp01(1 - Sqrt(a * a + b * b) / spread);
                int k = j * width + i;
                sheet[k] = (byte)Max(sheet[k], 255 * darkness * f * f);
            }
    }

    void FinishGround()
    {
        RoadSurface();
        var tex = new Texture2D(Width, Depth, TextureFormat.R8, false, true){wrapMode=TextureWrapMode.Clamp};
        tex.SetPixelData(contact, 0);
        tex.Apply(false, true);
        Shader.SetGlobalTexture("_GroundShade", tex);
        var ridge=new Texture2D(512,1536,TextureFormat.R8,false,true){wrapMode=TextureWrapMode.Clamp};
        ridge.SetPixelData(ridgeShade,0);
        ridge.Apply(false,true);
        Shader.SetGlobalTexture("_RidgeShade",ridge);
        var quay=new Texture2D(1152,512,TextureFormat.R8,false,true){wrapMode=TextureWrapMode.Clamp};
        quay.SetPixelData(quayShade,0);
        quay.Apply(false,true);
        Shader.SetGlobalTexture("_QuayShade",quay);
        quayShade=null;
        contact = null;
    }

    // Grow a spray of leaflets onto a cutout atlas. Red stores variation across the leaf blade.
    static void BranchTexture()
    {
        const int n = 256;
        var pixels = new Color32[n * n];
        void Blade(Vector2 a, Vector2 b, float width, float tone)
        {
            Vector2 t = b - a;
            float sq = Max(1, t.sqrMagnitude);
            for (int y = Max(0, (int)(Min(a.y, b.y) - width)); y < Min(n, Max(a.y, b.y) + width); y++)
                for (int x = Max(0, (int)(Min(a.x, b.x) - width)); x < Min(n, Max(a.x, b.x) + width); x++)
                {
                    Vector2 d = new Vector2(x, y) - a;
                    float s = Vector2.Dot(d, t) / sq;
                    float cross = (d.x * t.y - d.y * t.x) / Sqrt(sq);
                    if (s <= 0 || s >= 1 || Abs(cross) > width * Pow(Sin(s * PI), .64f))
                        continue;
                    pixels[y * n + x] = new Color32((byte)(tone * (cross > 0 ? 1 : .78f)), 0, 0, 255);
                }
        }
        Vector2 root = new(128, 128);
        for (int i = 0; i < 24; i++)
        {
            float angle = i * 2.4f;
            Vector2 dir = new(Cos(angle), Sin(angle)), normal = new(-dir.y, dir.x);
            float length = R(68, 111);
            Blade(root, root + dir * length, 1.8f, 90);
            for (int j = 0; j < 12; j++)
            {
                Vector2 start = root + dir * length * (.08f + j * .074f);
                Vector2 end = start + dir * R(12, 21) + normal * (j % 2 == 0 ? 1 : -1) * R(9, 24);
                Blade(start, end, R(3, 6), R(135, 254));
                Blade(start, end, 1, 206);
            }
        }
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, true, true);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.SetPixels32(pixels);
        tex.Apply(true, true);
        Shader.SetGlobalTexture("_Sprig", tex);
    }

    void Tree(float x, float z, float size, float baseY = 0)
    {

        float radius = size * R(.25f, .39f);
        bool tall = size > 4;
        bool poplar = tall && Random.value < .19f;
        if (poplar)
            radius *= .56f;
        // Keep the projected crown edge off the driving line, including on blind bends.
        if (z > 44 && z<220 && tall)
        {
            float side = Sign(x - Road(z));
            for (int j = 1; j <= 3; j++)
            {
                float h = size * j / 3;
                float clearance = (x - .265f * h - EdgeOrigin(z + .65f * h, side)) * side;
                x += side * Max(0, 6.65f + 1.3f * radius - clearance);
            }
        }
        if (z > 164 && z < 176 && x > 37.6f && x < 42.8f)
            x = 43 + (x - 37.6f);
        if (tall && z > 102 && z < 125 && x < Road(z) - 8 && x > Road(z) - 14)
            x -= 6;
        if (Reach(z) > .21f && Abs(x - Beck(z)) < (tall ? 8 : 3.8f))
            x = Beck(z) - (tall ? 9 : 4.1f) - Abs(x - Beck(z)) * .45f;
        var root = P(x, z, baseY - .13f);
        if (z > First) root.y = Land(x, z) + baseY - .18f;
        Shade(x, z, .1f, .1f, radius * 1.95f, .77f);
        V trunkTop = root + V.up * size * .64f;
        if (tall)
        {
            Box(0x513d30, root, size * .036f, size * .71f, size * .033f, R(0, 45));
            for (int i = 0; i < 6; i++)
            {
                V a = V.Lerp(root, trunkTop, R(.46f, .95f));
                V b = trunkTop + new V(Cos(i * 2.4f) * radius * .65f, R(-.09f, .12f) * size, Sin(i * 2.4f) * radius * .65f);
                Segment(0x5c4936, a, b, size * .015f, size * .012f);
            }
        }
        float tint = Random.value;
        int color = poplar ? 0x93a542 : tint < .09f ? 0xd58129 : tint < .19f ? 0xd3ad38 : tint < .44f ? 0x506829 : tint < .73f ? 0x718931 : 0x426e43;
        surface = 195;
        int count = tall ? 78 : 29;
        float center = tall ? .64f : .32f;
        for (int j = 0; j < count; j++)
        {
            float y = 2 * (j + .5f) / count - 1, theta = j * 2.4f + R(-.2f, .2f);
            float radial = Sqrt(1 - y * y) * R(.37f, 1.08f);
            V outward = new(Cos(theta), 0, Sin(theta));
            V p = root + size * (center + y * (poplar ? .39f : .295f)) * V.up + outward * radius * radial;
            float r = radius * R(.32f, .56f);
            V tangent = V.Cross(outward, V.up);
            V across = (outward * R(.35f, 1.05f) + V.up * R(-.94f, .7f)).normalized;
            V a = (tangent + V.up * R(-.68f, .65f)).normalized * r, b = across * r;
            Color32 c = Ink(color);
            float value = Lerp(.42f, 1.26f, (y + 1) * .5f) * R(.76f, 1.16f);
            FaceTint(new Color32((byte)(c.r * value), (byte)(c.g * value), (byte)(c.b * value), surface), p - a - b, p - a + b, p + a + b, p + a - b);
        }
        surface = 255;
    }
}
