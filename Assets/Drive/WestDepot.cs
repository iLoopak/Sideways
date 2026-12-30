using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Valley
{
    const int iron=0x303d44, cement=0xb6ab92, brick=0xa45639, bottle=0x246158, tile=0xae4731;
    public bool freightOpen {get;private set;}
    GameObject closure,hillGate;
    bool estateOpen;
    public void Access(int id)
    {
        banksOpen=id==4||Quays.Event(id);
        if(quayFence)quayFence.SetActive(!banksOpen);
        estateRace=id==Estate.Id;
        estateOpen=id==4||id==Chain.Id||id>=Estate.Id&&id<=Ridge.Race;
        hillGate.SetActive(!estateOpen);
        if(estateFences)estateFences.SetActive(id==Estate.Id);
        freightOpen=id==4 || id==Freight.Id;
        closure.SetActive(!freightOpen);
    }
    static bool Crossing(float z)=>Abs(z-10)<Freight.Width||Abs(z+14)<Freight.Width;
    void WestDepot()
    {
        var old=Random.state;
        Random.InitState(1958);
        for(int z=-38;z<28;z++)
            if(!Crossing(z+.5f))Rail(P(-81,z),P(-81,z+1));
        Bake("West boundary",cut);
        foreach(int z in new[]{10,-14})
            for(int i=-7;i<7;i++)Box(i%2==0?red:line,P(-81,z+i+.5f,.39f),.18f,.54f,1);
        // Keep the permanent rail out of the retractable gate mesh.
        closure=Bake("Closed event access",cut).gameObject;
        DepotGround();
        DepotRoad();
        Workshops();
        DepotRails();
        Bake("West freight",cut);
        DepotPlanting();
        Random.state=old;
    }
    void DepotGround()
    {
        V LandPoint(int x,int z)
        {
            float y=Height(z)-.09f;
            if(z>=44)y+=SmoothStep(0,1,(z-44)/45f)*(4+17*PerlinNoise(x*.023f,z*.03f));
            if(z<=-42 && z>=-56)y-=3;
            y+=SmoothStep(0,1,(-x-256)/39f)*SmoothStep(0,1,(z+32)/20f)*(6+9*PerlinNoise(x*.045f,z*.037f));
            if(z< -70)y+=SmoothStep(0,1,(-70-z)/32f)*11;
            return new V(x,y,z);
        }
        surface=60;
        for(int x=-344;x< -72;x+=2)
            for(int z=-122;z<152;z+=2){
                if(x>=-140 && z>=-90 && z<44)continue;
                Face(0x899547,LandPoint(x,z),LandPoint(x,z+2),LandPoint(x+2,z+2),LandPoint(x+2,z));
            }
        surface=170;
        Mark(-237,-49,214,16,0x227e89,-.68f);
        surface=255;
        for(int x=-342;x< -85;x+=4){
            Box(0x776b59,P(x,-40.7f,-2.62f),4,.1f+2.7f,1.3f);
            Box(cement,P(x,-40.7f,.17f),4,.12f,1.5f);
            if(x%8==-6)Rail(P(x,-40,.26f),P(x+8,-40,.26f));
        }
        Bake("Freight valley",cut);
    }
    void DepotRoad()
    {
        for(int i=1;i<Freight.axis.Count;i++)
        {
            V A(float x,float y=0)=>Freight.At(i-1,x,y);
            V B(float x,float y=0)=>Freight.At(i,x,y);
            void Ribbon(int c,float x,float u,float h=0,float rise=0)
            {
                if(x>u)Face(c,A(u,h+rise),B(u,h+rise),B(x,h),A(x,h));
                else Face(c,A(x,h),B(x,h),B(u,h+rise),A(u,h+rise));
            }
            surface=10;
            Ribbon(tar,-7,7);
            surface=255;
            for(int s=-1;s<=1;s+=2)
            {
                Ribbon(0x44484a,s*6.37f,s*6.79f,.013f);
                Ribbon(0xe4d9b6,s*6.04f,s*6.14f,.02f);
                bool kerb=Abs(i-Freight.apex[2])<36||Abs(i-Freight.apex[1])<10;
                int edge=kerb?(i%4<2?line:tile):cement;
                Ribbon(edge,s*6.8f,s*6.92f,0,.16f);
                Ribbon(edge,s*6.92f,s*7.18f,.16f);
                Ribbon(0x988f7e,s*7.18f,s*8.46f,.15f);
                Ribbon(0x766e5f,s*8.46f,s*8.48f,.15f,-.27f);
                if(i%3==0)Segment(0x5d5c51,A(s*7.2f,.156f),A(s*8.46f,.156f),.021f);
                if(i%15==4)for(int j=0;j<7;j++)
                    Segment(iron,A(s*6.4f,.02f)+(B(0)-A(0))*(j*.09f),A(s*6.76f,.02f)+(B(0)-A(0))*(j*.09f),.056f);
                if(i%2==0)Box(iron,A(s*7,.16f),.1f,.77f,.1f);
                Segment(i%18==0?yellow:0x9aa3a3,A(s*7,.56f),B(s*7,.56f),.115f,.245f);
            }
            if(i%7<3 && i>7 && i<Freight.axis.Count-8)Ribbon(0xe6ca8b,-.055f,.055f,.018f);
        }
        foreach(int z in new[]{10,-14})
        {
            for(int s=-1;s<=1;s+=2){
                Mark(-84+s*.74f,z,.41f,14,0x32353a,.009f);
                Mark(-84+s*.74f,z,.07f,14,0xd1d4ca,.029f);
                Mark(-84+s*2.35f,z,.21f,11.8f,line,.022f);
                for(int i=0;i<11;i++)Mark(-84+s*2.78f,z-5+i,.62f,.35f,yellow,.024f);
                Signal(-87,z+s*7.45f);
            }
        }
        Bake("Siding loop",cut);
    }
    void Signal(float x,float z)
    {
        Box(iron,P(x,z),.14f,3.8f,.14f);
        for(int j=0;j<4;j++)Box(j%2==1?line:red,P(x,z,.44f+j*.52f),.18f,.51f,.18f);
        Box(iron,P(x,z,2.62f),.38f,1.32f,.67f);
        for(int j=-1;j<2;j++)
            Pipe(j==-1?0x4afeb3:0x542523,P(x-.24f,z,3.27f+j*.38f),P(x+.24f,z,3.27f+j*.38f),.138f);
    }
    void Fence(float x,float z,int bays)
    {
        for(int i=0;i<=bays;i++)
        {
            Box(iron,P(x+i*3,z),.091f,1.99f,.09f);
            if(i==bays)break;
            for(int j=0;j<2;j++)Box(0x677577,P(x+i*3+1.5f,z,.31f+1.41f*j),3,.064f,.07f);
            for(int j=0;j<12;j++)Box(0x475553,P(x+i*3+j*.25f,z),.035f,1.86f,.039f);
        }
    }
    void Shed(float x,float z,int bays,float w,bool loading,int paint)
    {
        float l=6*bays,h=loading?5.4f:3.72f;
        Shade(x,z,l,w,3,.75f);
        Box(paint,P(x,z),l,h,w);
        Box(0x776455,P(x,z),l+.22f,.75f,w+.22f);
        for(int s=-1;s<=1;s+=2)
        {
            float face=z+s*w*.5f;
            for(int j=0;j<bays;j++)
            {
                float u=x-l*.5f+3+j*6;
                Box(cement,P(u-2.85f,face),.31f,h+.24f,.45f);
                bool door=loading && (j%3!=2);
                if(door){
                    Box(iron,P(u,face,.6f),4.74f,3.91f,.161f);
                    for(int k=0;k<11;k++)Box(j%2==0?bottle:0x697975,P(u,face,.72f+k*.32f),4.21f,.295f,.192f);
                    Box(cement,P(u,face+s*.7f),5.72f,.68f,1.39f);
                    for(int k=-2;k<=2;k++)Box(k%2==0?yellow:iron,P(u+k*1.1f,face+s*1.4f,.4f),1.09f,.26f,.12f);
                    Box(iron,P(u,face+s*.85f,h-.69f),5.91f,.17f,1.98f);
                }
                else{
                    Box(0x283941,P(u,face,1.21f),4.69f,1.93f,.18f);
                    for(int k=-3;k<=3;k++)for(int row=0;row<2;row++)
                        Box((k+j)%3==0?0x466175:0x82a1a5,P(u+k*.633f,face+s*.101f,1.3f+row*.88f),.56f,.793f,.08f);
                    Box(cement,P(u,face,1.14f),4.86f,.12f,.41f);
                }
                if(j%2==0)Pipe(iron,P(u+2.49f,face+s*.19f),P(u+2.49f,face+s*.19f,h),.078f);
            }
            Box(iron,P(x,face,h-.08f),l+.72f,.19f,.32f);
            float e=x+s*l*.5f;
            Face(paint,P(e,z-w*.5f,h),P(e,z+w*.5f,h),P(e,z,h+1.64f),P(e,z,h+1.64f));
            for(int i=0;i<2;i++){
                float u=e+s*(.1f+i*.12f);
                Box(i==0?cement:iron,P(u,z,1.1f),.17f,i==0?2.23f:1.92f,i==0?3.5f:3.04f);
            }
            V Roof(float u,float t)=>P(u,z+s*t*(w*.5f+.41f),h+1.72f*(1-t));
            Face(loading?0x527075:tile,Roof(x-l*.5f-.38f,0),Roof(x-l*.5f-.38f,1),Roof(x+l*.5f+.38f,1),Roof(x+l*.5f+.38f,0));
            for(int i=0;i<=bays*5;i++){
                float u=x-l*.5f+i*1.2f;
                Segment(loading?0x3e555c:0x894435,Roof(u,0),Roof(u,1),.061f,.063f);
            }
            for(int i=0;i<bays;i+=2){
                float u=x-l*.5f+3+i*6;
                Face(0x98b6b9,Roof(u-1.42f,.19f)+V.up*.04f,Roof(u-1.42f,.63f)+V.up*.04f,Roof(u+1.42f,.63f)+V.up*.04f,Roof(u+1.42f,.19f)+V.up*.04f);
            }
        }
        Box(iron,P(x,z,h+1.69f),l+.9f,.143f,.212f);
        for(int i=1;i<bays;i+=3)Box(brick,P(x-l/2+i*6,z+1,h+.65f),.72f,2.14f,.81f);
    }
    void Workshops()
    {
        // Cast concrete pads beneath loading bays, with clearance stripes at the doors.
        surface=10;
        Mark(-163,30,154,18,0x928879,-.036f);
        Mark(-135,-31,89,13,0x847b71,-.045f);
        Mark(-119,-1,49,14,0x908679,-.033f);
        Mark(-191,-5,57,15,0x968974,-.035f);
        surface=255;
        for(int i=0;i<16;i++){
            float x=-225+i*3;
            Mark(x,23, .107f,3.5f,line,-.01f);
        }
        for(int i=0;i<9;i++)
            Segment(yellow,P(-118+i*.91f,21.5f,-.01f),P(-116+i*.91f,24,-.01f),.26f);
        for(int i=0;i<5;i++){
            Pallet(-139+i*1.25f,1.6f,i%2==0?4:7);
            Pallet(-166-i*1.25f,-6,i%2==0?5:3);
        }
        void Cargo(float x,float z,int paint,float y=0)
        {
            Shade(x,z,6,2.4f,2,.81f);
            Box(paint,P(x,z,y),6,2.5f,2.4f);
            for(int i=-9;i<=9;i++)Box(paint,P(x+i*.31f,z,y+.11f),.11f,2.31f,2.49f);
            for(int j=-1;j<2;j+=2){
                Box(iron,P(x+3*j,z,y+.12f),.11f,2.28f,2.28f);
                for(int k=-1;k<=1;k++)Box(cement,P(x+3.09f*j,z+k*.81f,y+.18f),.08f,2.16f,.068f);
                Box(line,P(x+2.18f*j,z,y+1.79f),.81f,.33f,2.52f);
            }
        }
        Cargo(-186,22.5f,brick);
        Cargo(-193,22.5f,bottle);
        Cargo(-157,-27,0x39536a);
        Cargo(-157,-27,0xc45c29,2.5f);
        Cargo(-165,-27,bottle);
        Cargo(-199,-4,0x355360);
        Cargo(-201,-7,brick);
        Cargo(-100,0,brick);
        Bake("Dispatch",cut);
        Load("Vodarna",P(-215,-2));
        Shade(-215,-2,6,6,3,.94f);
        Shed(-122,-1,4,7,true,brick);
        Shed(-181,-6.5f,3,5.6f,false,0xe3c184);
        Shed(-154,33,8,9,true,brick);
        Shed(-211,31,6,9,true,0xc7976b);
        Shed(-103,29,3,7,false,0xf1d5a5);
        Shed(-130,-33,6,7,false,brick);
        Fence(-195,24,10);
        Fence(-220,-31,20);
        for(int j=0;j<8;j++){
            float x=-225+j*18;
            float z=-31.7f;
            Pipe(iron,P(x,z),P(x,z,7),.09f);
            Pipe(iron,P(x,z,7),P(x,z+2,7),.078f);
            Box(line,P(x,z+2,6.83f),.43f,.16f,.92f);
        }
    }
    void DepotRails()
    {
        void Track(int lo,int hi,float z)
        {
            Mark((lo+hi)*.5f,z,hi-lo,4,0x796757,-.036f);
            Box(iron,P(hi-1,z),.4f,1.08f,2);
            Box(red,P(hi-1,z,.9f),.59f,.39f,3.2f);
            for(int x=lo;x<hi;x++)
                Box(0x694d39,P(x+.5f,z),.25f,.114f,2.7f);
            foreach(int s in new[]{-1,1})
                Box(0x97a09f,P((lo+hi)*.5f,z+s*.746f,.114f),hi-lo,.14f,.094f);
        }
        Track(-340,-92,-60);
        Track(-340,-150,-35);
        Track(-252,-93,41);
        Load("WorksDiesel",P(-173,-35,.18f));
        for(int i=0;i<5;i++){
            int c=new[]{0x243b51,0xc2672a,0x385857,0x9a4935,0x526467}[i];
            float x=-186-13*i;
            Box(iron,P(x,-35,.59f),12.8f,.52f,2.83f);
            Box(c,P(x,-35,1.11f),12.31f,2.73f,2.64f);
            for(int j=-19;j<=19;j++)Box(c,P(x+.31f*j,-35,1.2f),.105f,2.68f,2.71f);
            for(int s=-1;s<=1;s+=2)
            {
                Box(line,P(x+4.8f*s,-35,3.13f),.87f,.34f,2.77f);
                for(int t=-1;t<=1;t+=2)Pipe(iron,P(x+s*4.4f+t*.75f,-36,.65f),P(x+s*4.4f+t*.75f,-34,.65f),.43f);
            }
        }
    }
    void DepotPlanting()
    {
        for(int i=0;i<135;i++){
            float x=R(-276,-86),z=i%2==0?R(43,44):R(-71,-63);
            Tree(x,z,R(4,12));
            if(i%27==26)Bake("Depot shelter belt",cut);
        }
        for(int i=0;i<47;i++)Tree(R(-256,-246),R(-31,34),R(3,12));
        Bake("Depot woodland",cut);
        for(int i=0;i<Freight.axis.Count;i+=2){
            for(int s=-1;s<=1;s+=2){
                V q=Freight.At(i,s*R(8.7f,9.33f));
                Grass(q.x,q.z,0);
                if(q.x< -89 && (q.x< -225 || q.z> -3 && q.z<4 || q.z< -25 && q.x> -145)){
                    if(i%6==0)Tree(q.x,q.z,R(2,5));
                    for(int j=0;j<4;j++)Grass(q.x+R(-.6f,.6f),q.z+R(-.6f,.6f),0);
                }
            }
        }
        Bake("Freight verges",cut);
    }
}
