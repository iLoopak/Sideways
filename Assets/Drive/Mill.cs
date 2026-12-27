using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // District heating crosses above the zebra crossings. Supports are
    // anchored to roofs inside existing wall footprints, never on the road.
    void Mill()
    {
        const int teal=0x287a7a, rust=0x99482e, alloy=0xb3b4a1;
        foreach(int s in new[]{-1,1})
        {
            float x=36.3f*s;
            for(int j=0;j<2;j++)
            {
                float u=x+j*.58f*s;
                int color=j==0?rust:alloy;
                Pipe(color,P(u,-9,5.25f),P(u,7,5.25f),.202f);
                for(int k=-8;k<8;k+=2)
                    Pipe(metal,P(u,k,5.25f),P(u,k+.105f,5.25f),.235f);
                for(int k=0;k<8;k++)
                {
                    float z=-9+2*k;
                    float a=4.48f,b=5.03f;
                    Pipe(teal,P(u,z,a),P(u,z+2,a),.071f,6);
                    Pipe(teal,P(u,z,a),P(u,z+1,b),.046f,6);
                    Pipe(teal,P(u,z+1,b),P(u,z+2,a),.046f,6);
                    Box(metal,P(x+.29f*s,z,4.96f),1.16f,.12f,.15f);
                }
                foreach(float end in new[]{-9f,7f})
                    Pipe(color,P(u,end,4.1f),P(u,end,5.26f),.201f);
            }

            // Pitched replacement glazing in the two daylit sheds.
            foreach(float z in new[]{12f,-14f})
                for(int j=-1;j<=1;j+=2)
                {
                    float c=32*s+j*3.075f;
                    for(int t=-1;t<=1;t+=2)
                    {
                        V a=P(c+1.24f*t,z-2.95f,4.61f),b=P(c,z-2.95f,5.42f);
                        V run=V.forward*5.9f;
                        Face(t==1?0x759999:0x537888,a,b,b+run,a+run);
                        Face(metal,a,b,P(c,z-2.95f,4.61f),a);
                        Face(metal,a+run,b+run,P(c,z+2.95f,4.61f),a+run);
                        for(int k=0;k<=8;k++)
                        {
                            V offset=run*(k/8f);
                            Pipe(0x445861,a+offset,b+offset,.039f,5);
                        }
                    }
                    Pipe(alloy,P(c,z-3,5.42f),P(c,z+3,5.42f),.062f,6);
                }
            // Painted keep-clear boxes in front of the north receiving doors.
            for(int j=0;j<2;j++)
            {
                float c=s*(47+j*22);
                Mark(c,21.5f,7.2f,.09f,0xd18d37);
                for(int k=-1;k<=1;k+=2)Mark(c+k*3.57f,23.7f,.09f,4.4f,0xd18d37);
                for(int k=-3;k<3;k++)
                    Segment(0xc18939,P(c+k,21.5f,.019f),P(c+k+1,25.6f,.019f),.122f);
            }
            // Steel bridge piers carry a weathered steam header along the mill wall.
            for(int j=0;j<8;j++)
            {
                float u=s*(40+5*j);
                Box(metal,P(u,27.28f),.25f,3.8f,.34f);
                Box(0x6a8381,P(u,26.99f,3.71f),.28f,.22f,1.51f);
                for(int k=0;k<2;k++)
                {
                    V q=P(u,26.58f+k*.52f,4.14f);
                    Pipe(k==0?0xaf5433:0xc2b7a0,q,q+V.right*s*5,.219f,12);
                    Pipe(metal,q,q+V.right*s*.14f,.27f,12);
                }
            }
        }
        // Old bay stencils on the loading slabs. Each number faces the lane.
        surface=248;
        foreach(int s in new[]{-1,1})
            foreach(int t in new[]{-1,1})
            {
                float x=s*19, z=t*10.1f;
                void Digit(int step,int value)
                {
                    int mask=new[]{63,6,91,79,102}[value];
                    V At(float dx,float dz)=>P(x+t*(dx+step*.94f),z+t*dz,.029f);
                    for(int i=0;i<7;i++)
                    {
                        if((mask&(1<<i))==0)continue;
                        float side=i==1 || i==2 ? .59f : -.59f;
                        float level=i==1 || i==5 ? .52f : -.52f;
                        if(i==0 || i==3 || i==6)
                        {
                            float y=i==0?1.12f:i==3?-1.12f:0;
                            Segment(0xe4cf99,At(-.57f,y),At(.57f,y),.22f);
                        }
                        else Segment(0xe4cf99,At(side,level-.44f),At(side,level+.44f),.24f);
                    }
                }
                Digit(-1,0);Digit(1,(s==1?2:0)+(t==1?2:1));
                for(int j=-1;j<=1;j+=2)
                    Mark(x+j*2.15f,z,.084f,3.8f,0xddb462,.023f);
            }
        surface=255;

        // Timber and steel siding on the west boundary. Cross ties terminate
        // inside the outboard verge, leaving the inset yard rails driveable.
        for(int i=-24;i<=23;i++)
        {
            if(Crossing(i))continue;
            Box(0x72523b,P(-84,i),3.12f,.15f,.23f);
            if(i%8==0)
            {
                Box(metal,P(-80.98f,i),.18f,2.1f,.18f);
                Box(0xffbf3d,P(-80.92f,i,1.33f),.25f,.37f,.26f);
            }
        }
        foreach(int s in new[]{-1,1})
            for(int i=-24;i<24;i++){
                bool flat=Crossing(i+.5f);
                Box(0xabb1a6,P(-84+s*.74f,i+.5f,flat?.012f:.15f),.14f,flat?.014f:.15f,1);
            }
        // Flush turntable fragments at the rail siding. Keep the centre
        // open and the old radial bolts visually distinct from active lines.
        foreach(var p in new[]{P(-63,-13),P(-63,13),P(-52,0),P(57,0)})
        {
            Pipe(0x383e41,p,p+V.up*.012f,1.32f,32);
            Pipe(0x796f63,p+V.up*.012f,p+V.up*.018f,1.21f,32);
            Pipe(0x424e52,p+V.up*.018f,p+V.up*.022f,.98f,32);
            for(int j=0;j<18;j++)
            {
                V q=p+new V(Cos(j*PI/9),0,Sin(j*PI/9))*1.09f;
                Pipe(0xc7b99f,q+V.up*.018f,q+V.up*.035f,.055f,6);
            }
            for(int j=0;j<8;j++)
            {
                float a=j*PI*.25f;
                V q=p+new V(Cos(a),0,Sin(a))*1.55f;
                Segment(0xd79c3a,q+V.up*.021f,V.LerpUnclamped(p,q,1.28f)+V.up*.021f,.23f);
            }
        }
    }
}
