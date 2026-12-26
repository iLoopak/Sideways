using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // One metre samples around the drive. The outer slopes use the same
    // boundary vertices at every chunk edge, with no view-dependent switches.
    const int Radius = 72, First = 44, Last = 244;
    const int Span = Radius * 2 + 1;
    readonly float[] heights = new float[Span * (Last - First + 1)];
    static int Cell(int x, int z) => (z - First) * Span + x + Radius;
    static float Beck(float z) => Road(z) - 15.6f - 1.65f * Sin(z * .31f) - .59f * Sin(z * .74f);
    static float Reach(float z) => SmoothStep(0, 1, Min(InverseLerp(51, 65, z), InverseLerp(104, 93, z)));
    static float Water(float z) => Height(z) - 1.54f + .096f * Sin(.91f * z);
    float Land(float x, float z)
    {
        if (z < First || z >= Last || Abs(x) >= Radius)
            return Height(z) - .09f;
        int i = FloorToInt(x), j = FloorToInt(z);
        float Row(int v) => Lerp(heights[Cell(i, v)], heights[Cell(i + 1, v)], x - i);
        return Lerp(Row(j), Row(j + 1), z - j);
    }
    void Catchment()
    {
        var water = new float[heights.Length];
        var order = new int[heights.Length];
        for (int z = First; z <= Last; z++)
            for (int x = -Radius; x <= Radius; x++)
            {
                int k = Cell(x, z);
                float dist = RoadDistance(x, z);
                float rise = Max(0, dist - 8.6f);
                float rain = PerlinNoise(31 + x * .057f, z * .062f);
                float relief = rise * (.17f + .47f * PerlinNoise(x * .032f + 84, z * .026f))
                    + (rain - .5f) * Min(rise, 7) + .36f * PerlinNoise(x * .39f, z * .31f);
                float cut = Reach(z) * InverseLerp(8, 11, dist) *
                    (1 - SmoothStep(0, 1, InverseLerp(2, 9.5f, Abs(x - Beck(z)))));
                float bed = -2.35f + .125f * Pow(Abs(x - Beck(z)), 2) + .39f * (rain - .5f);
                float h = Lerp(relief, bed, cut) * InverseLerp(First, 56, z);
                heights[k] = Height(z) + Lerp(-.33f, h - .09f, InverseLerp(8, 11, dist));
                water[k] = .7f + rain;
                order[k] = k;
            }
        // Route rainfall downhill in height order. Incise convergent flow,
        // keeping a fixed bench beneath the road, shoulder and ditch.
        System.Array.Sort(order, (a, b) => heights[b].CompareTo(heights[a]));
        var incision = new float[heights.Length];
        foreach (int k in order)
        {
            int x = k % Span - Radius, z = First + k / Span;
            if (Abs(x) == Radius || z == First || z == Last) continue;
            float gradient = 0;
            int next = k;
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                {
                    int j = k + a + b * Span;
                    float drop = (heights[k] - heights[j]) * (a * b == 0 ? 1 : .7071f);
                    if (drop > gradient) { gradient = drop; next = j; }
                }
            if (next != k) water[next] += water[k] * .94f;
            float mask = InverseLerp(9, 14, RoadDistance(x, z)) * InverseLerp(First, 56, z);
            incision[k] = mask * Min(.82f, .059f * Sqrt(water[k]) * Sqrt(gradient));
        }
        for (int i = 0; i < heights.Length; i++) heights[i] -= incision[i];

        var xs = new List<int>();
        for (int x = -140; x <= 140; x += x < -Radius || x >= Radius ? 4 : 1) xs.Add(x);
        float H(int x, int z) => heights[Cell(Clamp(x, -Radius, Radius), Clamp(z, First, Last))]
            + Max(0, Abs(x) - Radius) * .19f * InverseLerp(First, 67, z);
        for (int start = First; start < Last; start += 20)
        {
            int stride = xs.Count;
            var vertices = new V[21 * stride];
            var normals = new V[vertices.Length];
            var colors = new Color32[vertices.Length];
            var triangles = new int[120 * (stride - 1)];
            int t = 0;
            for (int z = start; z <= start + 20; z++)
                for (int i = 0; i < stride; i++)
                {
                    int x = xs[i], k = (z - start) * stride + i;
                    vertices[k] = new V(x, H(x, z), z);
                    normals[k] = new V(H(x - 1, z) - H(x + 1, z), 2, H(x, z - 1) - H(x, z + 1)).normalized;
                    float flow = water[Cell(Clamp(x, -Radius, Radius), z)];
                    colors[k] = new Color32((byte)(255 * InverseLerp(1, 24, flow)),
                        (byte)(255 * InverseLerp(7, 11, RoadDistance(x, z))), 0, 74);
                    if (i == 0 || z == start) continue;
                    triangles[t++] = k - stride - 1; triangles[t++] = k - 1; triangles[t++] = k;
                    triangles[t++] = k - stride - 1; triangles[t++] = k; triangles[t++] = k - stride;
                }
            var go = new GameObject("Watershed " + start);
            var mesh = new Mesh { vertices = vertices, normals = normals, colors32 = colors, triangles = triangles };
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = cut;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    void Brook()
    {
        surface = 160;
        V Shore(float z, int s) => new(Beck(z) + 4.65f * s, Water(z), z);
        for (int z = 52; z < 104; z++)
            Face(0x346c70, Shore(z,-1), Shore(z+1,-1), Shore(z+1,1), Shore(z,1));
        surface = 230;
        for (int i = 0; i < 390; i++)
        {
            float z = R(60, 98);
            float x = Beck(z) + (i % 2 == 0 ? -1 : 1) * R(1.38f, 3.18f);
            float radius = R(.13f, .69f);
            Outcrop(x, z, radius, radius * R(.71f, 1.55f), radius * R(.8f, 1.64f), Land(x,z) - Height(z) - radius * .4f);
        }
        surface = 255;
    }
}
