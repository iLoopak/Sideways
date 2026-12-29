using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Valley
{
    GameObject quayFence;
    const int lime=0xd5c8ac,teal=0x246769,copper=0xc4532d,basalt=0x565960;
    static V Deck(V p,float y=0)=>new V(p.x,Quays.Crown(p.z)+y,p.z);
    void Waterfront(){
        var saved=Random.state;
        Random.InitState(1703);
        for(int i=0;i<10;i++)Box(i%2==0?copper:chalk,P(81,-39+i),.24f,.83f,1);
        quayFence=Bake("Close east quay for classic events",cut).gameObject;
        Floodplain();
        int station=0;
        foreach(var q in Quays.surface){
            V a=Deck(q.a),b=Deck(q.b),c=Deck(q.c),d=Deck(q.d);
            surface=18;
            Face(0x696e75,a,b,c,d);
            V start=(a+d)*.5f,end=(b+c)*.5f;
            bool bridge=start.z<= -39&&start.z>= -63;
            if(bridge){
                surface=19;
                V down=V.down*.47f;
                Face(basalt,a,d,d+down,a+down);
                Face(basalt,a,a+down,b+down,b);
                Face(basalt,d,c,c+down,d+down);
                Face(basalt,d+down,c+down,b+down,a+down);
            }
            surface=255;
            if(q.line&&station%7<3)Segment(chalk,start+V.up*.019f,end+V.up*.019f,.105f);
            if(q.left)QuayEdge(a,b,-1,station,bridge);
            if(q.right)QuayEdge(d,c,1,station,bridge);
            if(++station%68==0)Bake("Quay and coping",cut);
        }
        Bake("Bridge landings",cut);
        SpanWorks(Quays.West);SpanWorks(Quays.East);
        Viaduct();
        Port();
        Landings();
        Random.state=saved;
    }
    void Floodplain(){
        V Turf(int x,int z){
            // Taper the escarpment into the floodplain, keeping the channel
            // open even beyond the last accessible bend.
            float outer=SmoothStep(0,1,Max((x-558)/74f,(-z-167)/63f))
                *SmoothStep(0,1,(Abs(z+49)-12)/33f);
            float y=Height(z)-.09f+outer*(6+28*PerlinNoise(x*.018f,z*.023f));
            if(z>=44)y+=13*SmoothStep(0,1,(z-44)/42f)*PerlinNoise(x*.024f,z*.021f);
            if(z>= -56&&z<= -42)y-=3;
            return new V(x,y,z);
        }
        Color32 Tint(int x,int z){
            float strip=Abs(z+49);
            float town=SmoothStep(0,1,(x-140)/54f)*SmoothStep(0,1,(126-strip)/72f);
            float f=PerlinNoise(x*.038f,z*.042f);
            return Color32.Lerp(Ink(0x839347,20),Ink(0xadab79,20),town*(.22f+.74f*f));
        }
        surface=60;
        for(int x=-140;x<140;x+=4)
            for(int z=-246;z< -90;z+=4)
                Face(0x839347,Turf(x,z),Turf(x,z+4),Turf(x+4,z+4),Turf(x+4,z));
        Bake("Far bank behind the works",cut,false);
        for(int x=140;x<672;x+=4){
            surface=20;
            for(int z=-246;z<146;){
                int h=z>= -62&&z< -34?2:4;
                Face(0xffffff,Turf(x,z),Turf(x,z+h),Turf(x+4,z+h),Turf(x+4,z));
                TintLast(Tint(x,z),Tint(x,z+h),Tint(x+4,z+h),Tint(x+4,z));
                z+=h;
            }
            if(x%48==44)Bake("Alluvial lawns",cut,false);
        }
        Bake("Floodplain",cut,false);
        surface=170;
        Mark(401,-49,542,16,0x227e89,-.68f);
        Bake("Lower river",cut,false);
        for(int s=-1;s<=1;s+=2){
            for(int x=82;x<660;x+=4){
                float z=-49+s*8.15f;
                bool quay=x>=196&&x<248||x>=306&&x<402||x>=504&&x<570;
                if(quay){
                    surface=19;
                    Box(0x908675,P(x+2,z,-1.7f),4,1.82f,.9f);
                    Box(lime,P(x+2,z,.12f),4,.13f,1.03f);
                    surface=255;
                    if(Abs(x-214)>10&&Abs(x-540)>10){
                        Box(iron,P(x+1,z,.23f),.31f,.42f,.31f);
                        Box(iron,P(x+1,z,.62f),.55f,.13f,.35f);
                    }
                }else{
                    for(int i=0;i<6;i++)Box(i%2==0?0x8e8065:0xb1a78f,P(x+R(0,4),z+s*R(.12f,.62f),-.83f),R(.46f,1.29f),R(.61f,1.03f),R(.64f,1.5f),R(0,80));
                    for(int i=0;i<3;i++)Sedge(x+R(0,4),z+s*R(.76f,1.44f),R(.8f,1.52f));
                }
                if(x%56==2)Bake("Lower riverbank",cut);
            }
        }
        Bake("Quay blocks",cut);surface=255;
    }
    void QuayEdge(V a,V b,int side,int n,bool bridge){
        V outwards=V.Cross(V.up,b-a).normalized*side;
        V A(float x,float y)=>a+outwards*x+V.up*y;
        V B(float x,float y)=>b+outwards*x+V.up*y;
        bool lane=a.z< -112&&a.x>340&&a.x<393;
        bool square=a.x>=255&&a.x<=306&&a.z>4;
        surface=19;
        Segment(basalt,A(-.125f,.011f),B(-.125f,.011f),.25f);
        Segment(lime,A(-.39f,.016f),B(-.39f,.016f),.107f);
        float h=lane?.91f:.19f;
        Segment(bridge?lime:0xbeb39b,A(.17f,-.1f),B(.17f,-.1f),.34f,h+.1f);
        surface=255;
        if(lane){
            Segment(n%4<2?gauge:iron,A(.17f,h),B(.17f,h),.34f,.09f);
        }else if(bridge){
            Segment(iron,A(.14f,.95f),B(.14f,.95f),.1f,.12f);
            Segment(metal,A(.14f,.57f),B(.14f,.57f),.07f,.07f);
            Box(iron,A(.14f,.12f),.117f,.94f,.117f);
        }else if(!square){
            Segment(0x858784,A(.14f,.44f),B(.14f,.44f),.14f,.21f);
            if(n%3==0){
                Box(iron,A(.15f,.05f),.13f,.67f,.14f);
                Box(n%6==0?copper:chalk,A(.15f,.68f),.16f,.14f,.17f);
            }
        }else Box(iron,A(.17f,.15f),.18f,.54f,.18f);
        if(n%23==0&&!bridge&&!lane&&a.x>101&&Abs(a.x-364)>7&&Abs(a.z+49)>14){
            V p=A(.71f,0);
            Box(iron,p,.125f,4.87f,.125f);
            Segment(iron,p+V.up*4.77f,p+V.up*4.77f-outwards*1.35f,.13f,.11f);
            surface=204;Box(chalk,p+V.up*4.54f-outwards*1.25f,.54f,.24f,.56f);surface=255;
        }
    }
    void SpanWorks(int x){
        bool east=x==Quays.East;
        int paint=east?copper:teal;
        float reach=east?6.65f:5.66f;
        foreach(int s in new[]{-1,1}){
            V At(float z,float h)=>new V(x+s*reach,h,z);
            foreach(int z in new[]{-40,-60}){
                surface=19;Box(0xaca599,At(z,-2.36f),1.69f,2.77f,2.34f);surface=255;
                Box(paint,At(z,.4f),.68f,1.36f,.81f);
                surface=204;Box(chalk,At(z,1.76f),.62f,.35f,.78f);surface=255;
            }
            if(east){
                V Arch(float u)=>At(-40-u,1.48f+5.23f*Sin(u*PI/20));
                for(int j=0;j<20;j++){
                    Segment(paint,Arch(j),Arch(j+1),.47f,.54f);
                    if(j%2==0)Box(iron,At(-40-j,.15f),.12f,Arch(j).y,.14f);
                    if(s>0&&j>=6&&j<=14&&j%4==2)Box(paint,P(x,-40-j,Arch(j).y),2*reach,.26f,.34f);
                }
            }else{
                for(int j=0;j<10;j++){
                    float a=-40-2*j;
                    Segment(paint,At(a,.12f),At(a-2,.12f),.29f,.22f);
                    Segment(paint,At(a,2.36f),At(a-2,2.36f),.28f,.22f);
                    Segment(paint,At(a,j%2==0?.24f:2.39f),At(a-2,j%2==0?2.39f:.24f),.18f,.21f);
                    Box(paint,At(a,.16f),.19f,2.28f,.19f);
                }
                Box(paint,At(-60,.16f),.19f,2.28f,.19f);
            }
            Segment(iron,At(-39,-.43f),At(-63,-.43f),.41f,.59f);
        }
        for(int z=-39;z>=-63;z-=2)Box(metal,P(x,z,-.47f),reach*2,.24f,.29f);
        Bake(east?"Vermilion bow":"Lock lattice",cut);
    }
    void Viaduct(){
        // A masonry railway crossing spans three roads and the existing watercourse.
        int[] spans={44,6,-36,-62,-91,-119,-129,-166,-212};
        for(int j=0;j<spans.Length;j++){
            float z=spans[j];
            surface=19;
            Box(0x9b8168,P(364,z,-1),7.3f,8.35f,2.4f);
            Box(lime,P(364,z,6.54f),7.62f,.62f,2.82f);
            Box(basalt,P(364,z,-.19f),7.78f,.75f,2.89f);
            if(j==0)continue;
            float length=spans[j-1]-z;
            for(int i=0;i<24;i++){
                V Arch(int n,float x,bool top=false){
                    float t=n/24f;
                    return new V(x,top?8.23f:3.34f+3.51f*Sqrt(Max(0,4*t*(1-t))),z+length*t);
                }
                Face(0x8c7c69,Arch(i,360.5f),Arch(i,367.5f),Arch(i+1,367.5f),Arch(i+1,360.5f));
                foreach(float x in new[]{360.5f,367.5f}){
                    Face(0xad8363,Arch(i,x),Arch(i+1,x),Arch(i+1,x,true),Arch(i,x,true));
                    Segment(i%2==0?lime:0xb8a28b,Arch(i,x),Arch(i+1,x),.33f,.51f);
                }
            }
            surface=255;
            Box(iron,new V(364,8.2f,z+length/2),7.67f,.33f,length);
            for(int s=-1;s<=1;s+=2){
                Box(metal,new V(364+s*.85f,8.71f,z+length/2),.12f,.18f,length);
                Box(iron,new V(364+s*3.54f,9.12f,z+length/2),.09f,.12f,length);
            }
            for(int k=0;k<length;k++){
                Box(0x835b44,new V(364,8.5f,z+k),3.12f,.22f,.28f);
                if(k%2==0)for(int s=-1;s<=1;s+=2)Box(iron,new V(364+s*3.55f,8.49f,z+k),.08f,.69f,.08f);
            }
            if(j%2==0)Bake("Arcade spans",cut);
        }
        foreach(int s in new[]{-1,1}){
            for(int i=0;i<6;i++)Box(i%2==0?iron:gauge,P(364+s*3.68f,-126.7f+i*1.08f,5.6f),.25f,.42f,1.08f,0);
            surface=204;Box(chalk,P(364+s*2,-124,6.01f),.27f,.15f,1.54f);surface=255;
        }
        Bake("Freight viaduct",cut);
    }
    void Port(){
        // Street fronts face the water. Buildings and sheds are set back from
        // the sight triangle at both island noses.
        void House(int x,int z,int bays,int floors,int tone,int s){
            int w=4*bays;
            float h=3.22f*floors+.66f;
            V At(float dx,float dz,float y=0)=>P(x+dx,z+dz*s,y);
            Shade(x,z,w,10,3.8f,.59f);
            surface=19;
            Box(basalt,At(0,0,-.17f),w+.18f,.76f,10.26f);
            surface=tone==0xc59273||tone==0xe2c891? (byte)19 : (byte)110;
            Box(tone,At(0,0,.57f),w,h,10);
            surface=19;
            Box(lime,At(0,0,h+.5f),w+.56f,.3f,10.47f);
            for(int side=-1;side<=1;side+=2){
                V a=At(-w*.5f-.44f,side*5.45f,h+.81f),b=At(-w*.5f-.44f,0,h+3.16f);
                V d=V.right*(w+.88f);
                if(side*s==1)Face(0x964d36,a,a+d,b+d,b);else Face(0xb76641,b,b+d,a+d,a);
                for(int k=0;k<=w;k+=2)Segment(0x804d3f,a+V.right*k,b+V.right*k,.073f,.058f);
                V g=At(w*.5f*side,0,h+.72f);
                Face(tone,g+V.forward*5,g+V.up*2.39f,g+V.up*2.39f,g-V.forward*5);
            }
            surface=255;
            Box(brick,At(w*.28f,2.1f,h+1.32f),.98f,2.81f,1.12f);
            Box(basalt,At(w*.28f,2.1f,h+4.09f),1.11f,.19f,1.23f);
            for(int i=0;i<bays;i++){
                float dx=2+4*i-w*.5f;
                for(int k=0;k<floors;k++){
                    float y=1.27f+k*3.22f;
                    Box(lime,At(dx,5.05f,y-.11f),2.27f,2.1f,.14f);
                    surface=205;Box(0x416477,At(dx,5.15f,y),1.93f,1.82f,.12f);surface=255;
                    Box(chalk,At(dx,5.23f,y),.097f,1.84f,.07f);
                    Box(chalk,At(dx,5.23f,y+1.19f),1.95f,.088f,.073f);
                }
                if(i==0||floors==1)Box(teal,At(dx,5.21f,.31f),2.39f,2.83f,.18f);
                else Box(i%2==0?copper:teal,At(dx,5.7f,3.17f),3.38f,.19f,1.43f);
            }
        }
        House(126,6,5,2,0xbc8065,-1);
        House(162,10,4,2,0xcfb685,-1);
        surface=19;
        Box(0xb8aa92,P(284,18,-.21f),57,.18f,23);
        for(int x=257;x<311;x++){
            V Apron(int k,float z)=>new V(k,-.022f,z);
            Face(0xb8aa92,Apron(x,Quays.Edge(0,x,1).z),Apron(x,18),Apron(x+1,18),Apron(x+1,Quays.Edge(0,x+1,1).z));
        }
        for(int i=0;i<17;i++)Box(0x958d7c,P(260+i*3,20,-.026f),.065f,.01f,18);
        surface=255;
        House(267,28,4,2,0xb5774e,-1);House(284,29,4,3,0xe2c891,-1);House(302,27,4,2,0xad6d56,-1);
        for(int i=0;i<4;i++){
            int x=267+i*11;
            Tree(x,19,6);
            if(i!=0){
                V stall=P(x-4,17);
                Box(teal,stall,2.85f,.97f,1.42f);
                foreach(int end in new[]{-1,1})Box(iron,stall+V.right*end*1.3f,.073f,2.38f,.073f);
                for(int j=-3;j<=3;j++)Box(j%2==0?chalk:copper,stall+V.up*2.35f+V.right*j*.48f,.48f,.16f,2.36f);
            }
            Box(basalt,P(x,19),2,.46f,1.67f);
            Box(0x718033,P(x,19,.44f),1.84f,.47f,1.51f);
            Box(0x7d5039,P(x+3,18),2.32f,.48f,.64f);
        }
        Bake("Linden market",cut);
        House(285,-143,4,1,0xc88360,1);
        House(342,-153,6,2,0xa9634c,1);
        House(384,-104,5,2,0xbf7952,-1);
        House(425,-167,7,2,0xab6443,1);
        House(475,-131,5,1,0xb48066,1);
        House(456,-5,6,3,0xc59273,-1);
        House(499,7,5,2,0xb6745e,-1);
        Bake("Bonded stores",cut);
        for(int i=0;i<2;i++){
            V foot=P(321+13*i,-65);
            Box(iron,foot,3,.6f,3);
            Box(copper,foot,.87f,7,.87f);
            Box(teal,foot+V.up*5,2.2f,1.98f,2.68f);
            for(int s=-1;s<=1;s+=2){
                V a=foot+V.up*6.8f+V.right*s*.47f;
                Segment(gauge,a,a+V.up*3+V.forward*12,.32f,.51f);
                Segment(gauge,a+V.up*4,a+V.up*3+V.forward*12,.14f,.22f);
                Box(gauge,a,.13f,4,.17f);
            }
            Box(iron,foot+V.forward*12+V.up*6,.085f,4,.085f);
        }
        Bake("Quayside derricks",cut);
        for(int x=98;x<602;x+=4){
            if(Abs(x-364)<9)continue;
            float north=Quays.North(x)+Quays.Half(0,x);
            float south=Quays.Lane(x)-Quays.Half(2,x);
            if((x<242||x>319)&&Abs(x-126)>12&&Abs(x-162)>11&&Abs(x-456)>14&&Abs(x-499)>12)Tree(x,north+R(8,15),R(4,10));
            if(x>238&&(x<303||x>498))Tree(x,south-R(9,15),R(5,12));
            if(x<189||x>237&&x<295||x>400&&x<501){
                if(north> -20)Tree(x,-38,R(1,4));
                Tree(x,-61,R(2,5));
            }
            if(x%48==2)Bake("Poplar walk",cut);
        }
        // A narrow river walk links the steps, market and lock. Follow the
        // road edge at the steepest parts, leaving room for the abutments.
        for(int x=107;x<520;x++){
            if(x>=186&&x<242||Abs(x-364)<6)continue;
            V Walk(int k,float offset){
                float bank=Max(-38.2f,Quays.Edge(0,k,-1).z-4.1f);
                return new V(k,-.035f,bank+offset);
            }
            surface=19;
            Face(lime,Walk(x,-1),Walk(x,1),Walk(x+1,1),Walk(x+1,-1));
            surface=255;
            if(x%27==1){
                Box(iron,Walk(x,1.37f),1.87f,.38f,.46f);
                Box(0x98603f,Walk(x,1.37f)+V.up*.37f,2,.095f,.56f);
            }
            if(x%11==0)Tree(x,Walk(x,-2).z,R(3,6));
            if(x%52==0)Bake("Promenade",cut);
        }
        for(int row=0;row<3;row++){
            for(int x=row==0?116:252;x<517;x+=3){
                if(Abs(x-364)<8||row==0&&(x>184&&x<244||x>250&&x<314))continue;
                int side=row==0?1:-1;
                V q=Quays.Edge(row,x,side);
                float room=row==1?q.z-Quays.Edge(2,x,1).z:15;
                if(room<12||row==2&&x>351&&x<377)continue;
                float z=q.z+side*R(2.4f,4.4f);
                if(row==2&&x>454&&x<490)continue;
                if(x%5<2)Tree(x,z,R(1.3f,3.8f));
                for(int j=0;j<4;j++)Sedge(x+R(-1,1),z+R(-.68f,.68f),R(.46f,1.1f));
                if(x%39<3)Bake("Verge planting",cut);
            }
            Bake("River gardens",cut);
        }
        // Real roadside finish boards. No projected course graphics.
        foreach(int x in new[]{141,165,227,476}){
            for(int s=-1;s<=1;s+=2){
                V p=Quays.Edge(0,x,s)+V.forward*s*.69f;
                Box(iron,p,.13f,2.61f,.13f);
                Box(x==141||x==227?teal:chalk,p+V.up*1.35f,.2f,1.32f,.77f);
                Box(copper,p+V.up*1.93f,.23f,.25f,.8f);
            }
        }
        Bake("Quay boards",cut);
    }
}
