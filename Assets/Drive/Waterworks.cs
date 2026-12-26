using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Valley
{
    // Equipment stays river-side of the continuous guardrail at z = -39.5.
    void Waterworks()
    {
        const int concrete=0x9b947f, enamel=0x157578, zinc=0x9caaa8, iron=0x384554;
        void Safety(V a,V b)
        {
            for(int j=0;j<=6;j++)
                Box(yellow,V.Lerp(a,b,j/6f),.061f,1,.061f);
            for(int i=1;i<=2;i++)
                Pipe(yellow,a+V.up*i*.5f,b+V.up*i*.5f,.037f,6);
        }
        // Screened intake, maintenance gantry and three rising mains.
        for(int k=0;k<3;k++)
        {
            float x=26+2.25f*k;
            Box(concrete,P(x,-44,-1.7f),1.85f,1.52f,5.45f);
            Box(iron,P(x,-45,-.26f),1.64f,.16f,2.1f);
            for(int j=-7;j<=7;j++)
                Box(zinc,P(x+j*.1f,-45,-.095f),.039f,.05f,2.05f);
            V q=P(x,-42.9f,.53f);
            Pipe(enamel,q-V.up*.8f,q,.39f,18);
            Pipe(enamel,q,P(x,-40,.53f),.39f,18);
            for(int j=0;j<3;j++)
            {
                V flange=q+V.forward*(.29f+j*1.03f);
                Pipe(iron,flange,flange+V.forward*.11f,.451f,16);
            }
            Pipe(iron,q+V.forward*1.04f,q+V.forward*1.04f+V.up*.76f,.07f);
            for(int j=0;j<12;j++)
            {
                V Wheel(int n)=>q+new V(.32f*Cos(n*PI/6),.76f,1.04f+.32f*Sin(n*PI/6));
                Pipe(red,Wheel(j),Wheel(j+1),.043f,5);
                if(j%4==0)Pipe(red,Wheel(j),Wheel(j+6),.03f,5);
            }
        }
        Box(concrete,P(28.25f,-43.53f,-.5f),7.6f,.63f,.73f);
        Safety(P(24.5f,-43.87f,.11f),P(32,-43.87f,.11f));
        // Low head weir. A steel inspection walk spans the three sluices.
        for(int i=0;i<4;i++)
        {
            float z=-41.8f-i*4.65f;
            Box(concrete,P(-12,z,-1.9f),5.87f,2.07f,.76f);
            Box(iron,P(-12,z,.17f),1.31f,.16f,.67f);
            Box(enamel,P(-12,z,.33f),.75f,.72f,.55f);
            Box(zinc,P(-12,z,1.05f),.86f,.08f,.65f);
            if(i==3)continue;
            Box(iron,P(-12,z-2.32f,-1.32f),.67f,.98f,4.27f);
            Box(iron,P(-11.1f,z-2.32f,.11f),1.02f,.11f,4.68f);
            for(int j=0;j<29;j++)
                Box(0x899490,P(-11.1f,z-j*.16f,.22f),.98f,.038f,.099f);
            Safety(P(-10.59f,z,.21f),P(-10.59f,z-4.65f,.21f));
            Safety(P(-11.61f,z,.21f),P(-11.61f,z-4.65f,.21f));
        }
        for(int x=-78;x<80;x++)
        {
            if(Abs(x+12)<4 || Abs(x-28)<5) continue;
            float cover=PerlinNoise(x*.123f,47.26f);
            for(int j=0;j<28*Max(0,cover-.29f);j++)
            {
                V root=P(x+R(-.44f,.44f),R(-42.1f,-41.3f),-.79f);
                V top=root+new V(R(-.38f,.34f),R(.46f,1.39f),R(-.25f,.18f));
                Pipe(j%3==0?0xc0a259:0x798539,root,top,.025f,4);
                if(j%3==0) Pipe(0x82482a,top,top+V.up*.195f,.052f,5);
                for(int s=-1;s<=1;s+=2)
                {
                    V tip=V.Lerp(root,top,.73f)+new V(.28f*s,0,.24f);
                    Face(0x919646,root,root+V.right*.11f,tip,tip);
                }
            }
        }
        // Enamel chevrons and alternating concrete reflector blocks.
        for(int x=-76;x<78;x+=6)
        {
            Box(0xd3cbb6,P(x,-39.62f),.26f,.96f,.21f);
            Box(0xe94726,P(x,-39.62f,.72f),.27f,.16f,.23f);
        }
        for(int i=0;i<3;i++)
        {
            float x=i==0?30:i==1?11:-11;
            Box(iron,P(x,-39.84f),.078f,1.85f,.078f);
            Box(i==1?0xab4a23:enamel,P(x,-39.84f,1.17f),1.6f,.83f,.11f);
            for(int j=0;j<=i;j++)
                Box(line,P(x+(j-i*.5f)*.32f,-39.91f,1.31f),.15f,.56f,.038f);
        }
    }
}
