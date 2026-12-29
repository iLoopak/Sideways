using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class MeshBatch
{
    protected void Building(string asset,V at,float yaw)
    {
        int first=points.Count;
        Load(asset,V.zero);
        var q=Quaternion.Euler(0,yaw,0);
        for(int i=first;i<points.Count;i++)points[i]=at+q*points[i];
    }
}

public partial class Valley
{
    void Terraces()
    {
        var saved=Random.state;
        Random.InitState(1934);
        V Ground(int x,int z){
            float loft=SmoothStep(0,1,Max((Abs(x)-64)/65f,(z-436)/64f))*(8+18*PerlinNoise(x*.018f,z*.022f));
            float old=heights[Cell(Clamp(x,-Radius,Radius),Last)]+Max(0,Abs(x)-Radius)*.19f-Height(Last);
            float h=Lerp(old,loft-.074f,Rise(244,260,z));
            // The outgoing road bends away from the frozen watershed row.
            if(z<272){
                float gap=Abs(x-Estate.Centre(1,z))-6.35f;
                h=Lerp(h,Lerp(-.33f,-.074f,Rise(244,258,z)),Rise(244,248,z)*(1-Rise(2.4f,7,gap)));
            }
            return P(x,z,h);
        }
        surface=60;
        for(int z=244;z<436;z+=2){
            for(int x=-140;x<140;){
                int dx=z<260&&x>= -72&&x<72?1:2;
                Face(0x929e56,Ground(x,z),Ground(x,z+2),Ground(x+dx,z+2),Ground(x+dx,z));
                x+=dx;
            }
            if(z%52==50)Bake("Orchard bank",cut);
        }
        surface=255;
        // A ribbon is ordered left to right when looking along the road.
        void Street(V a,V b,V c,V d,int station,bool left=true,bool right=true)
        {
            V Lift(V p,float h)=>P(p.x,p.z,h);
            surface=11;
            Face(tar,Lift(a,0),Lift(b,0),Lift(c,0),Lift(d,0));
            surface=255;
            void Edge(V start,V end,V opp,V next,bool backward)
            {
                V outward=(start-opp).normalized,other=(end-next).normalized;
                V A(float x,float h)=>Lift(start+outward*x,h);
                V B(float x,float h)=>Lift(end+other*x,h);
                void Band(float x,float y,float h,float k,int color){
                    if(backward)Face(color,A(x,h),B(x,h),B(y,k),A(y,k));
                    else Face(color,A(y,k),B(y,k),B(x,h),A(x,h));
                }
                Band(-.39f,0,.012f,.012f,0x535553);
                Band(-.66f,-.54f,.017f,.017f,0xe9dfbd);
                if(station<261){
                    Footway(backward?-1:1,station);return;
                }
                bool corner=station>=395 || Abs(station-348)<8;
                Band(0,.05f,0,.155f,0x978e7c);
                Band(.05f,.29f,.155f,.155f,corner&&station%4<2?tile:0xe2d6bc);
                Band(.29f,2.1f,.15f,.15f,station%3==0?0xb7aa96:0xbeb39f);
                Band(2.1f,2.14f,.15f,-.16f,0x837564);
                if(station%2==0)Segment(0x847968,A(.3f,.156f),A(2.1f,.156f),.022f);
                if(station%12==1)for(int j=1;j<=6;j++)
                    Segment(iron,V.Lerp(A(-.35f,.022f),B(-.35f,.022f),j*.11f),V.Lerp(A(-.06f,.022f),B(-.06f,.022f),j*.11f),.067f);
            }
            if(left)Edge(a,b,d,c,false);
            if(right)Edge(d,c,a,b,true);
            if(station%7<3 && (station<264 || station>290))
                Segment(line,Lift((a+d)/2,.023f),Lift((b+c)/2,.023f),.103f);
        }
        for(int z=220;z<Estate.Crown;z++){
            V E(int s,int k,bool inner=false)=>new(Estate.Edge(s,k,inner),0,k);
            if(z<Estate.Fork)Street(E(-1,z),E(-1,z+1),E(1,z+1),E(1,z),z);
            else{
                Street(E(-1,z),E(-1,z+1),E(-1,z+1,true),E(-1,z,true),z,true,z>=283);
                Street(E(1,z,true),E(1,z+1,true),E(1,z+1),E(1,z),z,z>=283,true);
                if(z<283){
                    for(int s=-1;s<=1;s+=2)Segment(cement,E(s,z,true)+V.up*Height(z),E(s,z+1,true)+V.up*Height(z+1),.19f,.16f);
                }
            }
            if(z%36==35)Bake("Terrace kerbs",cut);
        }
        for(int i=0;i<80;i++){
            V A(int k,int s)=>Estate.Arc(k,Estate.Radius+s*Estate.Width);
            Street(A(i,-1),A(i+1,-1),A(i+1,1),A(i,1),386+i,true,!Ridge.Open(i));
        }
        Bake("Hall crescent",cut);
        for(int side=-1;side<=1;side+=2){
            for(int z=225;z<277;z+=4){
                float x=Estate.Edge(side,z,false)+side*R(4,8);
                if(side>0&&z>=257&&z<=265)x+=6;
                float grade=z>=244?Ground(RoundToInt(x),z).y-Height(z):0;
                Tree(x,z,R(5,9),grade);
            }
            for(int j=0;j<7;j++){
                int z=285+j*16;
                float edge=side*Estate.Edge(side,z,false);
                for(int d=-8;d<=8;d++)edge=Max(edge,side*Estate.Edge(side,z+d,false));
                float x=(edge+11.5f)*side;
                Garden(x,z,side,(j+(side>0?1:0))%3!=0);
                if(j%2==1)Bake("Garden pairs",cut);
            }
            for(int z=252;z<386;z+=19){
                float x=Estate.Edge(side,z,false)+side*1.7f;
                Box(iron,P(x,z),.135f,5.6f,.135f);
                Box(iron,P(x-side*.47f,z,5.54f),1.05f,.14f,.18f);
                surface=204;
                Box(line,P(x-side*.91f,z,5.32f),.46f,.23f,.31f);
                surface=255;
            }
            for(int z=295;z<383;z+=9){
                float x=Estate.Edge(side,z,true)-side*3.8f;
                Tree(x,z,R(4.1f,6.32f));
            }
            Bake("Linden walk",cut);
        }
        for(int j=0;j<4;j++)Garden(-9,304+20*j,-1,j%2==0,true);
        for(int z=290;z<390;z+=3){
            Tree(3.1f+R(-.4f,.4f),z,R(2,5));
            Segment(0xb69b77,P(1,z,.042f),P(1,z+3,.042f),1.68f);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<3;j++){
                float x=s*(4+j*3);
                Box(brick,P(x,394),2.9f,.53f,2.1f);
                Box(0x61772a,P(x,394,.53f),2.67f,.55f,1.9f);
            }
            Tree(s*6,389,7);
            Tree(s*10,383,6);
        }
        Bake("Allotments",cut);
        // House pictogram on the uphill approach, paired with the split signs.
        float signX=Estate.Edge(1,238,false)+.95f;
        for(int s=-1;s<=1;s+=2)Box(iron,P(signX+s,238),.11f,2.4f,.11f);
        Box(line,P(signX,238,1.43f),3.37f,1.87f,.18f);
        Box(bottle,P(signX,237.89f,1.51f),3.2f,1.72f,.06f);
        Box(line,P(signX-.61f,237.84f,1.86f),1.25f,.73f,.05f);
        Box(bottle,P(signX-.58f,237.81f,1.86f),.34f,.45f,.05f);
        for(int s=-1;s<=1;s+=2){
            Segment(tile,P(signX-.61f+s*.76f,237.78f,2.56f),P(signX-.61f,237.78f,3.01f),.16f,.14f);
            Segment(line,P(signX+.87f+s*.38f,237.78f,2.55f),P(signX+.87f,237.78f,2.96f),.13f,.12f);
        }
        Box(line,P(signX+.87f,237.78f,1.85f),.14f,1.12f,.09f);
        Square();
        for(int z=253;z<426;z+=8){
            for(int s=-1;s<=1;s+=2){
                int x=s*(65+RoundToInt(R(0,24)));
                Tree(x,z,R(6,13),Ground(x,z).y-Height(z));

            }
            if(z%48==45)Bake("Hill orchard",cut);
        }
        Bake("Upper gardens",cut);
        OrchardGate();
        Highlands();
        Cuttings();
        Random.state=saved;
    }
    void Garden(float x,float z,int side,bool villa,bool central=false)
    {
        V At(float outwards,float along,float y=0)=>P(x+side*outwards,z+along,y);
        Box(0x827565,At(0,0,-.55f),13,.83f,14);
        surface=110;
        Building(villa?"RoseVilla":"ElmPair",At(0,0),side*90);
        surface=255;
        for(int k=-1;k<=1;k+=2){
            Box(0x7d8c42,At(-6.3f,k*3.5f,-.207f),4.4f,.35f,6);
            Box(0x8c7b65,At(-8.2f,k*3.8f,-.22f),.42f,.57f,5.3f);
            for(int i=1;i<=5;i++){
                V a=At(-8.2f,k*(i+.33f),.28f);
                Box(i%2==0?0x54652f:0x627333,a,.75f,R(.62f,.91f),1.19f);
                Box(0x899141,a+V.up*.64f,.68f,.13f,1.15f);
            }
        }
        float road=central?3:Estate.Edge(side,z,false);
        float start=x-side*5.6f;
        Box(cement,P((road+side*2+start)/2,z,.046f),Abs(start-road)-1.96f,.085f,1.55f);
        Box(iron,At(-8,1,.07f),.09f,1.24f,.09f);
        Box(tile,At(-8,1,1),.31f,.31f,.42f);
        Tree(x-side*6.4f,z-4.9f,R(3,5));
    }
    void Square()
    {
        surface=110;
        Building("ReadingHall",P(0,425),0);
        surface=255;
        Box(0x908476,P(0,425,-.49f),19,.53f,10);
        for(int j=0;j<6;j++)Box(j%2==0?cement:0xad9b81,P(0,418+j,-.24f),21,.37f,1.01f);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<5;j++)Box(0xad6741,P(s*5,419+j*.13f,.19f),3,.14f,.11f);
            for(int t=-1;t<=1;t+=2)Box(iron,P(5*s+t,419.25f),.15f,.35f,.53f);
            Tree(s*11,420,6);
            Tree(s*14,386,5);
            for(int i=0;i<3;i++){
                if(i==2)Tree(s*39,416,7);
                Box(brick,P(s*(11+1.23f*i),418-i*1.1f,-.21f),1.29f,1.04f,1.06f);
                Box(cement,P(s*(11+1.23f*i),418-i*1.1f,.83f),1.31f,.106f,1.11f);
            }
            if(s==1)for(int j=0;j<8;j++){
                V a=Estate.Arc(32+j*2,30.96f);
                Box(iron,P(a.x,a.z,.15f),.135f,.96f,.135f);
                Box(yellow,P(a.x,a.z,.91f),.148f,.086f,.148f);
            }
            Box(iron,P(s*1.4f,285),.11f,1.95f,.11f);
            Box(bottle,P(s*1.4f,285,1.4f),2.52f,1.21f,.15f);
            for(int t=-1;t<=1;t+=2)
                Segment(line,P(s*.87f,284.91f,2+t*.44f),P(s*1.89f,284.91f,2),.15f,.13f);
        }
        Bake("Reading room",cut);
    }
}
