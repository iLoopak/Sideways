using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley : MeshBatch
{
    const int tar = 0x656972, line = 0xffeed1, yellow = 0xffb12d, metal = 0x47535c, red = 0xdf4625;
    public static float Road(float z) => 21 * Sin((z - 30) / 18);
    // The old logging turnout opens on the east side of the third bend.
    // Share its taper across the road mesh, drainage, plantings and contact normals.
    public static float Apron(float z) =>
        11 * SmoothStep(0, 1, Min(InverseLerp(148, 168, z), InverseLerp(193, 175, z)));
    static float EdgeOrigin(float z, float side) => Road(z) + (side > 0 ? Apron(z) : 0);
    static float RoadDistance(float x, float z) => Max(Road(z) - x, x - Road(z) - Apron(z));
    public static float Height(float z) => Max(0, z - 30) * .105f - .056f*(z>268?z-256:Max(0,z-244)*Max(0,z-244)/48);
    public static float Slope(float z) => z< -39.5f?Quays.Pitch(z):z>244?.105f-.056f*Clamp01((z-244)/24):z > 30 ? .105f : 0;
    public static V P(float x, float z, float y = 0) => new(x, Height(z) + y, z);
    public static bool Paved(V p) => p.x>=81&&p.z<26?Quays.Paved(p):p.x>=80&&p.z< -29.5f&&p.z> -39.5f?true:p.z>=220?Estate.Paved(p)||p.z>=398&&(Ridge.Paved(p)||Spur.Active&&Spur.Alternate(p)):p.x<= -81 ? Freight.Paved(p) : p.z > 27 ? RoadDistance(p.x, p.z) < 5.4f :
     (Abs(p.x) < 81 && Abs(p.z) < 26) || (Abs(p.x) < 80 && p.z >= -39 && (p.z < -29 || Abs(p.x) < 6 || Abs(Abs(p.x) - 57) < 6)) || Abs(p.x) < 6;
    public Material solid, cut;
    readonly List<Bounds> walls = new();
    static float R(float a, float b) => Random.Range(a, b);
    void Wall(float x, float z, float w, float l)
    {
        walls.Add(new Bounds(new V(x, 0, z), new V(w, 1, l)));
        Shade(x, z, w, l, w > 2 ? 2.45f : 1.04f, .78f);
    }
    public RoadTraffic traffic;
    bool estateRace,banksOpen;
    public float Resolve(Motor car)
    {
        var street=traffic;
        float impact = 0;
        if(street!=null){street.Advance(car);impact=street.Resolve(car);}
        car.near = 8;
        for (int j = -1; j <= 1; j++)
        {
            V p = car.pos + j * car.spec.reach * car.forward;
            void Push(V n, float gap,int id)
            {
                if(street!=null && gap<=.5f)
                    street.damage.Touch(id,gap,car,n,p-car.pos,car.vel+car.right*(car.yaw*j*car.spec.reach),false);
                car.near = Min(gap, car.near);
                if (gap >= 0)
                    return;
                float closing = Max(0, -V.Dot(n, car.vel));
                car.pos -= gap * n;
                p -= gap * n;
                car.vel += 1.24f * closing * n;
                car.yaw *= .88f;
                impact = Max(impact, closing);
            }
            float extraWidth=car.spec.width-.93f;
            if(banksOpen && p.x>=80 && (p.x>87||p.z< -29)){
                V bank=Quays.Gap(p);
                Push(bank.normalized,bank.magnitude-car.spec.width,14);
                continue;
            }
            Push(V.forward, p.z + 38.5f-extraWidth,8);
            if(!estateOpen)Push(V.back, 209 - p.z-extraWidth,9);
            if(p.z<398 || !estateOpen){
            if(!banksOpen||p.z>= -29)Push(V.left, 80 - p.x-extraWidth,10);
            if(freightOpen && p.x< -72 && p.z> -31)
            {
                V gap=Freight.Barrier(p);
                Push(gap.normalized,gap.magnitude-car.spec.width-.07f,11);
            }
            else Push(V.right, 80 + p.x-extraWidth,11);
            }
            if(estateOpen && p.z>=220){
                V edge=Spur.Active&&p.z>=Spur.End-2&&p.z<=Spur.Start+2&&p.x>0?Spur.Gap(p):p.z>431?Ridge.Gap(p):Estate.Gap(p,!estateRace);
                if(!estateRace&&p.z>=394&&p.z<=431){
                    V other=Ridge.Gap(p);
                    if(other.sqrMagnitude<edge.sqrMagnitude)edge=other;
                }
                Push(edge.normalized,edge.magnitude-car.spec.width,12);
            }
            else if (p.z > 28)
            {
                float slope = 1.1667f * Cos((p.z - 30) / 18);
                float offset = p.x - Road(p.z);
                float extra = Apron(p.z);
                float outer = slope + (extra > 0 ? Apron(p.z + .5f) - Apron(p.z - .5f) : 0);
                float left = Sqrt(1 + slope * slope), right = Sqrt(1 + outer * outer);
                Push(new V(1, 0, -slope) / left, (6.35f + offset) / left - (car.spec.legacy?.91f:car.spec.width-.02f),12);
                Push(new V(-1, 0, outer) / right, (6.35f + extra - offset) / right - (car.spec.legacy?.91f:car.spec.width-.02f),13);
            }
            int wallId=13;
            foreach (var b in walls)
            {
                wallId++;
                if (b.SqrDistance(p) > 36)
                    continue;
                V delta = p - b.ClosestPoint(p);
                Push(delta.normalized, delta.magnitude - car.spec.width,wallId);
            }
        }
        street?.damage.Commit(car);
        return impact;
    }
    void Mark(float x, float z, float w, float l, int c = line, float y = .018f) => Segment(c, P(x, z - l / 2, y), P(x, z + l / 2, y), w);
    void Post(float x, float z)
    {
        Box(metal, P(x, z), .46f, .13f, .46f);
        Box(yellow, P(x, z), .27f, 1, .27f);
        Box(metal, P(x, z, .65f), .28f, .18f, .28f);
        Wall(x, z, .3f, .3f);
    }
    void Factory(float x, float z, int bays, int floors)
    {
        float w = bays * 6.15f, h = floors * 3.9f;
        Wall(x, z, w + .4f, 12.4f);
        Services(x, z, w, h);
        surface = 110;
        Box(floors > 1 ? 0xb75c40 : 0xd08b60, P(x, z), w, h, 12);
        surface = 255;
        for (int s = -1; s <= 1; s += 2)
        {
            float edge = z + s * 6.04f;
            for (int i = 0; i <= bays; i++)
            {
                float a = x - w / 2 + i * 6.15f;
                Box(0xdbc7ad, P(a, edge), .32f, h, .32f);
                if (i == bays)
                    break;
                a += 3.075f;
                for (int f = 0; f < floors; f++)
                {
                    float y = f * 3.9f;
                    if (f == 0 && i % 3 == 1)
                    {
                        Box(0x255660, P(a, edge), 4.6f, 3.35f, .2f);
                        for (int k = 0; k < 12; k++)
                            Box(0x46767b, P(a, edge, .15f + k * .27f), 4.6f, .045f, .24f);
                        Box(metal, P(a, edge + s * .72f, 3.34f), 5.5f, .14f, 1.7f);
                        for (int k = -1; k <= 1; k += 2)
                            Post(a + 2.52f * k, edge + s * .51f);
                    }
                    else
                    {
                        Box(0x304656, P(a, edge, y + 1), 5.4f, 2.25f, .14f);
                        surface = 205;
                        for (int k = -3; k <= 3; k++)
                            Box(Random.value > .82 ? 0x8db0af : 0x537586, P(a + k * .75f, edge + s * .075f, y + 1.1f), .68f, 2, .055f);
                        surface = 255;
                        Box(metal, P(a, edge + s * .11f, y + 2.1f), 5.4f, .085f, .06f);
                    }
                }
            }
            for (int f = 1; f <= floors; f++)
                Box(0xdbc7ad, P(x, edge, f * 3.9f - .24f), w, .23f, .27f);
        }
        Box(0x406267, P(x, z, h), w + .6f, .25f, 12.6f);
        for (float a = x - w / 2; a < x + w / 2; a += .66f)
            Box(0x668483, P(a, z, h + .25f), .055f, .07f, 12.6f);
        for (int a = 0; a < bays; a++)
        {
            float u = x - w / 2 + 3 + a * 6.15f;
            Box(metal, P(u, z, h + .3f), 2.6f, .35f, 6);
            Box(0x8eb4bb, P(u, z, h + .65f), 2.4f, .055f, 5.8f);
            for (int j = -2; j <= 2; j++)
                Box(metal, P(u, z + j, h + .71f), 2.5f, .035f, .09f);
        }
    }
    void Rail(V a, V b)
    {
        Segment(0xb9c3c4, a + V.up * .53f, b + V.up * .53f, .12f, .28f);
        Box(metal, a, .14f, .8f, .14f);
    }
    void Pass()
    {
        for (int i = 26; i < 220; i++)
        {
            V Edge(float z, float dx, float y = 0) => P(EdgeOrigin(z, dx) + dx, z, y);
            Segment(line, Edge(i, 0, .03f), Edge(i + 1, 0, .03f), i % 6 < 3 ? .12f : 0);
            for (int s = -1; s <= 1; s += 2)
            {
                void Strip(int c, float a, float b, float y)
                {
                    Face(c, Edge(i, s * a, y), Edge(i + 1, s * a, y), Edge(i + 1, s * b, y), Edge(i, s * b, y));
                }
                surface = 10;
                Strip(tar, s < 0 ? 5.4f : 0, s < 0 ? 0 : 5.4f, 0);
                surface = 255;
                Strip(line, s < 0 ? 5 : 4.85f, s < 0 ? 4.85f : 5, .021f);
                if (i % 2 == 0 && i >= 28)
                    Rail(Edge(i, 6.35f * s), Edge(i + 2, 6.35f * s));
                if (i % 9 == 0)
                {
                    Box(line, Edge(i, 6.1f * s), .16f, 1.15f, .14f);
                    Box(red, Edge(i, 6.1f * s, .91f), .18f, .16f, .16f);
                }
                Verge(i, s);
                if (i > 44)
                {

                    for (int k = 0; k < 8; k++)
                        Grass(EdgeOrigin(i, s) + s * R(6.6f, 9.5f), i + R(0, 1), -.12f);
                    if (i % 2 == 0)
                        Tree(EdgeOrigin(i, s) + s * R(11, 17), i, R(5, 11));
                    if (i % 3 == 0)
                        Tree(EdgeOrigin(i, s) + s * R(8, 10), i, R(1, 3));
                    if (i % 3 == 0)
                        Tree(EdgeOrigin(i, s) + s * R(18, 30), i, R(7, 14));
                }
            }
            if (i % 12 == 0)
                Bake("Beech grove", cut);
        }
        Landing();
        Cutting();
        Substation();
        Bake("Pass approach",cut);
        for (int i = -6; i <= 6; i++)
            Box(red, P(Road(211) + i, 211), .95f, .95f, .4f);
    }
    public Valley()
    {
        Random.InitState(41);
        BranchTexture();
        solid = new Material(Resources.Load<Shader>("Valley"));
        cut = new Material(solid);
        cut.SetFloat("_Fade", 1);
        Catchment();
        surface = 60;
        for (int z = -90; z < First; z += 2)
            for (int x = -140; x < 140; x += 2)
            {
                V Ground(int u, int v)
                {
                    if (v == First)
                        return new V(u, heights[Cell(Clamp(u, -Radius, Radius), First)], v);
                    return P(u, v, -.09f - (v <= -42 && v >= -56 ? 3 : 0));
                }
                // Match the watershed's one-metre pitched edge at the join.
                int stride = z + 2 == First && x >= -Radius && x < Radius ? 1 : 2;
                for (int u = x; u < x + 2; u += stride)
                    Face(0x839347, Ground(u,z), Ground(u,z+2), Ground(u+stride,z+2), Ground(u+stride,z));
            }
        surface = 170;
        Mark(0, -49, 260, 16, 0x227e89, -.68f);
        surface = 10;
        Mark(0, 0, 162, 52, tar, 0);
        Mark(0, -34.5f, 162, 10, 0x595e64, 0);
        for (int x = -57; x <= 57; x += 57)
            Mark(x, -28, 12, 5, tar, .006f);
        for (int i = 0; i < 62; i++)
            Mark(R(-79, 79), R(-25, 25), R(.25f, 2), R(.4f, 4), i % 2 == 0 ? 0x585b64 : 0x6a6e75, .008f + i * .00004f);
        // The flat apron receives shadows. Keep the distant railway and
        // workshops independently culled from the road and each other.
        Bake("Svit works",cut,false);
        surface = 255;
        for (int i = -80; i < 80; i += 6)
            Mark(i, -34.5f, 3, .14f);
        Mark(0, -38.6f, 162, .15f);
        for (int x = -80; x < 81; x += 4)
            Rail(P(x, -39.5f), P(x + 4, -39.5f));
        for (int s = -1; s <= 1; s += 2)
        {
            for (int z = -38; z < 29; z += 2)
                if(s>0&&z>= -28)Rail(P(81*s,z),P(81*s,z+2));
            for (int j = 0; j < 2; j++)
            {
                float x = (j == 0 ? 28.5f : 75) * s, w = j == 0 ? 44 : 23;
                Box(0xc3b9a2, P(x, -27.8f), w, .16f, 3.25f);
                Wall(x, -27.8f, w, 3.25f);
                surface = 66;
                Box(0x727d35, P(x, -27.8f, .16f), w - .46f, .13f, 2.8f);
                surface = 255;
                for (float a = x - w / 2 + 2; a < x + w / 2; a += 6)
                {
                    Tree(a, -28, R(4, 8));
                    Tree(a + 1, -27, R(1, 2));
                }
            }
            Factory(32 * s, 12, 2, 1);
            Factory(32 * s, -14, 2, 1);
            Factory(32 * s, 33, 4, 3);
            Factory(64 * s, 33, 5, 2);
            Wall(45 * s, 28, 74, 2);
            Box(0xbbaea2, P(45 * s, 27.5f), 74, .26f, 1);
            for (int i = 0; i < 9; i++)
            {
                Mark(s * (4 + i * 2.7f), 23, .11f, 5);
                Mark(s * (4 + i * 2.7f), -23, .11f, 5);
            }
            for (int z = -18; z < 21; z += 3)
                if(s>0 || !Crossing(z))Mark(78*s,z,5,.11f);
            for (int i = 0; i < 4; i++)
                Mark(32 * s, -5 + i * 2, 9, .7f, 0xdacdb2);
            for (int t = -1; t <= 1; t += 2)
            {
                Load("Kiln", P(s * 48, 31 + t * 2.6f));
                for (int j = 0; j < 3; j++)
                {
                    if (s == t && j == 2)
                        continue;
                    float x = s * (23 - j * 2.6f), z = t * 18;
                    Box(j == 1 ? 0xbf4327 : 0x257682, P(x, z), 2.42f, 2.5f, 6);
                    for (int k = -9; k <= 9; k++)
                        Box(metal, P(x, z + k * .31f, 2.5f), 2.28f, .045f, .038f);
                    Wall(x, z, 2.45f, 6);
                }
            }
            for (int j = 0; j < 10; j++)
            {
                float z=R(-38,25);
                if(s<0 && z> -23 && z<19)z=z>0?20+z*.22f:-24+z*.11f;
                Tree(s*83,s>0&&z< -23?-20:z,R(4,11));
            }
            Bake(s<0?"West workshops":"East workshops",cut);
        }
        for (int i = -90; i <= 90; i++)
        {
            Box(0x775541, P(i, -60), .23f, .18f, 2.8f);
            if (i % 15 == 0)
            {
                Box(metal, P(i, -58), .21f, 7, .21f);
                Segment(metal, P(i, -58, 7), P(i + 15, -58, 7), .06f, .04f);
            }
            if (i % 2 == 0)
                Tree(i, -64, R(5, 12));
        }
        for (int s = -1; s <= 1; s += 2)
            Box(metal, P(0, -60 + s * .75f, .18f), 184, .13f, .12f);
        for (int j = 0; j < 6; j++)
            Box(j % 2 == 0 ? 0x983f27 : 0x286065, P(-42 + j * 11, -60, .5f), 10, 3, 3);
        Bake("Rail embankment",cut);
        for (int x = -72; x <= 72; x += 24)
        {
            Box(metal, P(x, -25), .15f, 7, .15f);
            Wall(x, -25, .18f, .18f);
            Box(metal, P(x, -24.3f, 7), .16f, .14f, 1.6f);
            surface=204;
            Box(line, P(x, -23.6f, 6.86f), .36f, .15f, .65f);
            surface=255;
            if (x < 72)
                for (int j = 0; j < 8; j++)
                    Segment(metal, P(x + j * 3, -25, 7 - .7f * Sin(j * PI / 8)), P(x + j * 3 + 3, -25, 7 - .7f * Sin((j + 1) * PI / 8)), .035f, .035f);
        }
        Post(57, 0);
        for (int i = -1; i <= 1; i++)
        {
            float x = i == 0 ? -52 : -63;
            Post(x, 13 * i);

        }
        Detail();
        YardEquipment();
        Bank();
        LoadingApron();
        Mill();
        Bake("Mill service pipes",cut);
        // Bay flags stand on the perimeter wall or pass rail, outside the drive.
        for(int i=0;i<4;i++){
            V foot=i==3?P(Road(194)+6.48f,194):P(Trials.gates[i].x,i==1?-40:27);
            Box(metal,foot,.14f,3.8f,.14f);
            Box(bottle,foot+V.up*2.15f,2.52f,1.3f,.21f);
            for(int j=0;j<=i;j++)Box(line,foot+new V((j-i*.5f)*.49f,2.37f,-.12f),.2f,.86f,.04f);
        }
        Bake("Event bay signs",cut);
        Pass();
        hillGate=Bake("Pass", cut).gameObject;
        Brook();
        Banks();
        Bake("Rill", cut);
        Waterworks();
        Bake("Svit intake",cut);
        WestDepot();
        Terraces();
        Waterfront();
        FinishGround();
    }
}
