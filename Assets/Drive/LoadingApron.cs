using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // Flush hardware only. Service strips follow the expansion joints where
    // concrete loading pads meet the tar, outside the intended clipping line.
    void LoadingApron()
    {
        foreach (int side in new[] { -1, 1 })
            foreach (int end in new[] { -1, 1 })
            {
                float x = side * 13, z = end * 14;
                Mark(x,z,.29f,14,0x353435,.014f);
                for (int j = 0; j < 14; j++)
                {
                    float v = z - 6.5f + j;
                    Mark(x,v,.239f,.95f,0x786e62,.018f);
                    for (int k = -4; k <= 4; k++)
                        Mark(x,v+k*.102f,.172f,.054f,0x343233,.021f);
                }
                Mark(x + side * .56f,z,.09f,14,0xd18d37);
                for (int i = 0; i < 10; i++)
                {
                    float v = z - 6.6f + i * 1.4f;
                    Segment(0xedb449,P(x+side*.56f,v,.022f),P(x+side*1.35f,v+.78f,.022f),.138f);
                }
                // Bolt-down steel access covers for the buried steam mains.
                float u = side * 10.96f, w = end * 8.19f;
                Pipe(0x363536,P(u,w,.004f),P(u,w,.014f),.54f,24);
                Pipe(0x776b59,P(u,w,.014f),P(u,w,.02f),.48f,24);
                Pipe(0x49474a,P(u,w,.02f),P(u,w,.026f),.392f,24);
                for (int i = -3; i <= 3; i++)
                    Mark(u + i * .092f,w,.03f,.62f-.029f*i*i,0x8c8171,.03f);
                for (int j = 0; j < 12; j++)
                    Box(0x2d3539,P(u+.435f*Sin(j*PI/6),w+.435f*Cos(j*PI/6),.02f),.054f,.006f,.054f);
            }

        // Two separate insulated runs with flanges and an expansion loop.
        for (int i = 0; i < 2; i++)
        {
            float x = -20.6f - i * .64f;
            int c = i == 0 ? 0xb8915e : 0x98afb1;
            V a = P(x,28,2.4f), b = P(x,33,2.4f), d = P(x,37,2.4f);
            Pipe(c,a,b,.22f);
            Pipe(c,b,b+V.up*1.26f,.22f);
            Pipe(c,b+V.up*1.26f,d+V.up*1.26f,.22f);
            Pipe(c,d+V.up*1.26f,d,.22f);
            Pipe(c,d,P(x,39.6f,2.4f),.22f);
            for (int j = 0; j < 9; j++)
            {
                float z = 28.5f + j*1.21f;
                V q = P(x,z,z>33 && z<37 ? 3.66f : 2.4f);
                Pipe(metal,q,q+V.forward*.081f,.253f);
            }
        }
        // Ribbed standing-seam roof on the old loading shelter, behind the wall.
        const float u0 = -12.64f, z0 = 28.85f;
        for (int i = -1; i <= 1; i++)
            for (int side = -1; side <= 1; side += 2)
                Box(0x495d5a,P(u0+i*3.4f,z0+side*.74f),.134f,2.96f,.134f);
        Box(0x683c2c,P(u0,z0,2.92f),7.8f,.17f,2.04f);
        Box(0x9e4735,P(u0,z0,3.09f),7.87f,.11f,2.12f);
        for (int j = -11; j <= 11; j++)
            Box(0xc86743,P(u0+j*.346f,z0,3.2f),.05f,.045f,2.12f);
        for (int j = -2; j <= 2; j++)
            Pallet(u0 + j * 1.22f,z0,j % 2 == 0 ? 6 : 3);
        Shade(u0,z0,7.8f,2.05f,1.28f,.74f);
    }
}
