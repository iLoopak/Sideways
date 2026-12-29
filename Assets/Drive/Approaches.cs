using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Valley
{
    static float Rise(float a,float b,float z)=>SmoothStep(0,1,InverseLerp(a,b,z));

    // The stations follow the existing metre samples. Width and height are
    // evaluated at both ends so a change of batch never opens a crack.
    static float WalkWidth(int s,float z)=>Rise(s<0?237:242,s<0?251:256,z);
    static V GardenEdge(int s,int z,float offset,float h)=>
        P(Estate.Edge(s,z,false)+s*offset,z,h);

    void Footway(int side,int station)
    {
        float Start(int z)=>WalkWidth(side,z);
        V At(int z,float offset,float h)=>GardenEdge(side,z,offset,h);
        void Pair(int z,int c,float lo,float hi,float y,float top,float nextLo,float nextHi,float nextY,float nextTop){
            V a=At(z,lo,y),b=At(z+1,nextLo,nextY),d=At(z,hi,top),e=At(z+1,nextHi,nextTop);
            if(side>0)Face(c,a,b,e,d);else Face(c,d,e,b,a);
        }
        int i=station;
        float f=Start(i),g=Start(i+1);
        float C(float t)=>.29f+1.81f*t;
        float H(float t)=>Lerp(-.04f,.15f,t);
        float D(float t)=>Lerp(-.205f,-.044f,t);
        surface=19;
        // Taper the stone margin into a kerb, leaving a continuous wet channel.
        Pair(i,0x988971,.0f,.05f,0,H(f),0,.05f,0,H(g));
        Pair(i,0xcac0a6,.05f,.29f,H(f),H(f),.05f,.29f,H(g),H(g));
        Pair(i,0xbbae96,.29f,C(f),H(f),H(f),.29f,C(g),H(g),H(g));
        Pair(i,0x897d67,C(f),C(f)+.07f,H(f),-.05f,C(g),C(g)+.07f,H(g),-.05f);
        Pair(i,0x878844,C(f)+.07f,C(f)+.59f,-.05f,D(f),C(g)+.07f,C(g)+.59f,-.05f,D(g));
        Pair(i,0x61583a,C(f)+.59f,C(f)+1.04f,D(f),D(f),C(g)+.59f,C(g)+1.04f,D(g),D(g));
        Pair(i,0x78813c,C(f)+1.04f,C(f)+1.86f,D(f),-.02f,C(g)+1.04f,C(g)+1.86f,D(g),-.02f);
        Pair(i,0x899553,C(f)+1.86f,C(f)+2.82f,-.02f,-.23f,C(g)+1.86f,C(g)+2.82f,-.02f,-.23f);
        surface=255;
        if(i%2==0&&f>.23f)Segment(0x887f71,At(i,.29f,H(f)+.007f),At(i,C(f),H(f)+.007f),.027f);
        if(f<=.32f){
            float RailHeight(float t)=>.53f-.35f*Rise(.06f,.38f,t);
            Segment(0xb9c3c4,At(i,0,RailHeight(f)),At(i+1,0,RailHeight(g)),.12f,.28f);
            Box(metal,At(i,0,-.17f),.14f,RailHeight(f)+.42f,.14f);
        }
        if(i==(side<0?241:246)){
            Box(basalt,At(i,.95f,-.24f),1.25f,.31f,.42f);
            for(int j=0;j<7;j++)Box(iron,At(i,.49f+j*.14f,.07f),.079f,.04f,.44f);
        }
    }

    void OrchardGate(){
        var saved=Random.state;
        Random.InitState(1801);
        for(int s=-1;s<=1;s+=2){
            for(int z=220;z<282;z++){
                float walk=WalkWidth(s,z);
                V q=GardenEdge(s,z,1.71f+walk*1.81f,0);
                if(z<248||z%5<=2){
                    for(int j=0;j<4;j++)Grass(q.x+s*R(.12f,.63f),z+R(-.25f,.25f),-.054f);
                    if(z%3==0)Sedge(q.x,z,R(.6f,1.1f));
                }
                if(z>=249&&z<277&&(s<0||z<257||z>266)){
                    float height=.18f+.74f*Rise(249,260,z)*(1-Rise(271,277,z));
                    V A(int i,float y)=>GardenEdge(s,i,2.77f,y);
                    Segment(0x887760,A(z,-.17f),A(z+1,-.17f),.44f,height+.16f);
                    Segment(0xdac6a0,A(z,height),A(z+1,height),.54f,.115f);
                    if(z%4==0)Box(tile,A(z,height-.16f),.47f,.41f,.49f);
                    if(z%3!=1)Tree(q.x+s*.55f,z,R(1.42f,2.8f));
                }
            }
        }
        // A timber waiting shelter at the first streetlight, on a level plinth.
        V foot=P(9.8f,262);
        V At(float x,float y,float z)=>foot+new V(x,y,z);
        Box(0xada18d,At(-.55f,-.47f,0),3.7f,.63f,6);
        for(int j=-1;j<=1;j++){
            Box(patrol,At(.98f,.15f,j*2.15f),.11f,2.63f,.12f);
            if(j!=0)Box(patrol,At(-.86f,.15f,j*2.15f),.11f,2.42f,.12f);
        }
        for(int j=0;j<14;j++)Box(j%3==0?0x945030:0xa7663b,At(.96f,.17f+j*.155f,0),.09f,.14f,4.27f);
        Box(iron,At(.22f,.17f,0),.38f,.46f,3.8f);
        Box(0xd68c4e,At(.16f,.61f,0),.55f,.11f,3.97f);
        for(int j=0;j<14;j++){
            float x=-1.24f+j*.19f;
            Box(j%3==0?0x994633:tile,At(x,2.77f-.31f*Abs(x),0),.21f,.16f,5.25f);
        }
        Box(iron,At(-1.16f,.02f,-2.62f),.09f,2.55f,.09f);
        Box(gauge,At(-1.16f,1.95f,-2.62f),.58f,.64f,.09f);
        Box(teal,At(-1.16f,2.11f,-2.68f),.38f,.21f,.04f);
        surface=204;Box(line,At(-.55f,2.36f,0),.11f,.08f,2.47f);surface=255;
        Shade(foot.x,262,2.2f,4.7f,1.6f,.68f);
        Bake("Orchard halt",cut);
        Random.state=saved;
    }

    // Crown a low, planted spoil bank behind a stone drainage channel.
    // Always use the actual shoulder samples, including the flared curves.
    void Cutting(V a,V b,int side,float riseA,float riseB,int tint,bool alongX=false){
        V direction=alongX?V.forward:V.right;
        V A(float x,float y)=>Lift(a+direction*(side*x),y);
        V B(float x,float y)=>Lift(b+direction*(side*x),y);
        void Strip(int colour,V l,V m,V n,V r){
            if((side>0)!=alongX)Face(colour,l,m,n,r);else Face(colour,r,n,m,l);
        }
        surface=19;
        Strip(0x938776,A(.25f,.01f),B(.25f,.01f),B(.91f,-.044f),A(.91f,-.044f));
        Strip(0x615e4c,A(.91f,-.044f),B(.91f,-.044f),B(1.16f,-.045f),A(1.16f,-.045f));
        Strip(0xb7aa8c,A(1.16f,-.045f),B(1.16f,-.045f),B(1.41f,.09f),A(1.41f,.09f));
        Strip(tint,A(1.41f,.09f),B(1.41f,.09f),B(2.83f,riseB*.76f),A(2.83f,riseA*.76f));
        Strip(tint,A(2.83f,riseA*.76f),B(2.83f,riseB*.76f),B(4.14f,riseB),A(4.14f,riseA));
        Strip(tint,A(4.14f,riseA),B(4.14f,riseB),B(6.76f,-.22f),A(6.76f,-.22f));
        surface=255;
    }

    void Cuttings(){
        Random.InitState(1812);
        // Orchard trees gradually give way to a terraced cut on the west.
        // On the east the bank stays green and the birch scrub thickens.
        for(int s=-1;s<=1;s+=2){
            for(int t=-1;t<=1;t+=2){
                int end=s<0?488:492;
                V VergeAt(int z,float dx,float h)=>Lift(Ridge.Edge(s,z,t)+V.right*t*dx,h);
                float Earth(int k)=>Rise(426,438,k)*(1-Rise(end-15,end,k))
                    *(.33f+1.24f*PerlinNoise(k*.076f,4+s+t*.35f));
                for(int z=426;z<end;z++){
                    float y=Earth(z);
                    bool limeCut=s<0&&z>452;
                    Cutting(Ridge.Edge(s,z,t),Ridge.Edge(s,z+1,t),t,y,Earth(z+1),limeCut?0xa38e66:0x849044);
                    V rim=VergeAt(z,3.8f,y);
                    Shade(rim.x,z,1.3f,.6f,2,.34f);
                    if(z%5<3){
                        for(int k=0;k<4;k++)Grass(rim.x+t*R(-.53f,.22f),z+R(-.22f,.22f),y-.13f);
                        if(!limeCut&&z%3==0)Tree(rim.x,z,R(1.32f,3.6f),y);
                    }
                    if(limeCut&&t<0&&z%3==0){
                        surface=19;
                        Outcrop(rim.x,z,R(.83f,1.38f),R(1.2f,2.1f),R(1.25f,2.5f),y-.51f);
                        surface=255;
                    }
                    if(z%12==6&&z<453){
                        V v=VergeAt(z,6.8f,0);
                        Tree(v.x,z,R(5.3f,8));
                    }
                }
            }
            Bake(s<0?"Quarry orchard":"Upper cutting",cut);
        }
        // Stepped pier wall on the uphill side, limestone copings bedded
        // into the slope. Allow the works entrance to open up again.
        for(int z=429;z<460;z++){
            V Wall(int k,float h)=>Lift(Ridge.Edge(-1,k,-1)-V.right*1.72f,h);
            float cap=.34f+1.49f*Rise(429,441,z)*(1-Rise(449,460,z));
            surface=19;
            for(int j=0;j<4;j++){
                float h=.25f*cap;
                Segment((j+z)%3==0?0xaa9077:0xb8a38b,Wall(z,h*j-.025f),Wall(z+1,h*j-.025f),.61f,h-.008f);
            }
            Segment(lime,Wall(z,cap-.04f),Wall(z+1,cap-.04f),.71f,.116f);
            if(z%6==0)Box(basalt,Wall(z,-.11f),.92f,cap+.23f,.74f);
            surface=255;
        }
        Bake("Stone wall below kilns",cut);
    }

    void Landings(){
        // Work from the bridge abutments outwards. Keep the landings
        // behind the inside bend of the guardrail and clear of the deck.
        for(int x=214;x<=540;x+=326){
            int accent=x==214?teal:copper;
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                float nose=t>0?-40:-58;
                V At(float dx,float z,float h=0)=>P(x+s*dx,nose+t*z,h);
                surface=19;
                Box(0x918678,At(13,1.41f,-.31f),10, .45f,3.6f);
                for(int j=0;j<11;j++)Box(0xcbbba1,At(8.5f+j,1.49f,.136f),.976f,.037f,3.49f);
                for(int j=0;j<4;j++)Box(0xab997f,At(13,3.34f+j*.34f,.09f-.065f*j),9.5f,.07f,.345f);
                surface=255;
                for(int j=0;j<4;j++){
                    V post=At(8.4f+3.1f*j,.03f,.14f);
                    Box(iron,post,.115f,1.12f,.115f);
                    Box(accent,post+V.up*.95f,.175f,.2f,.175f);
                }
                for(int j=0;j<3;j++)Segment(iron,At(8.35f,.03f,.48f+.34f*j),At(17.76f,.03f,.48f+.34f*j),.069f,.065f);
                Box(basalt,At(8.44f,2,-.18f),.93f,1.57f,.96f);
                Box(lime,At(8.44f,2,1.38f),1.04f,.16f,1.05f);
                Box(accent,At(8.44f,2,1.53f),.52f,.29f,.52f);
                surface=204;Box(chalk,At(8.44f,2,1.82f),.47f,.29f,.47f);surface=255;
                Box(iron,At(8.44f,2,2.11f),.63f,.12f,.63f);
                V seat=At(14.55f,2.48f,.17f);
                Box(iron,seat,2.36f,.42f,.44f);
                for(int j=-1;j<=1;j++)Box(0xb3683c,seat+new V(0,.42f,.207f*j),2.57f,.083f,.18f);
                // Willow groups and low beds are set back from the rail.
                for(int j=0;j<11;j++){
                    V p=At(10.2f+j*.78f,5.08f+R(-.48f,.54f));
                    if(j%3==1)Tree(p.x,p.z,R(1.55f,3.28f));
                    for(int i=0;i<5;i++)Sedge(p.x+R(-.54f,.54f),p.z+R(-.47f,.47f),R(.68f,1.3f));
                }
                V elm=At(t==s?21:23,5.3f);
                Tree(elm.x,elm.z,R(6,9));
                Shade(x+s*12,nose+2*t,9,2,1.9f,.46f);
            }
            Bake("Lockside steps",cut);
        }
        for(int t=-1;t<=1;t+=2){
            for(int x=338;x<393;x++){
                V a=Quays.Edge(2,x,t),b=Quays.Edge(2,x+1,t);
                float Bank(int k)=>Rise(338,351,k)*(1-Rise(378,393,k));
                Cutting(a,b,t,Bank(x),Bank(x+1),0x838746,true);
                if(Abs(x-364)<6)continue;
                V q=a+V.forward*t*4.12f;
                if(x%4==0)Tree(x,q.z,R(1.33f,3.8f),Bank(x));
                if(x%3!=0)for(int j=0;j<4;j++)Grass(x+R(-.26f,.26f),q.z+R(-.21f,.31f),Bank(x)-.11f);
                if(x%11==0)Tree(x,q.z+t*3,R(4.2f,6.65f));
            }
        }
        Bake("Arcade banks",cut);
        // Low stone toe tying the factory apron to the footpath on the outside of the bend.
        for(int x=85;x<132;x++){
            V Wall(int k,float h)=>Quays.Edge(0,k,1)+new V(0,h,1.52f);
            float cap=.15f+.71f*Rise(85,99,x)*(1-Rise(114,132,x));
            surface=19;
            Segment(0xa7886e,Wall(x,-.11f),Wall(x+1,-.11f),.61f,cap+.1f);
            Segment(lime,Wall(x,cap),Wall(x+1,cap),.72f,.1f);
            surface=255;
            V p=Wall(x,0);
            if(x%4==0)Tree(x,p.z+1.1f,R(1.75f,3.1f));
            for(int j=0;j<4;j++)Grass(x+R(-.27f,.27f),p.z-R(.37f,.93f),-.1f);
        }
        Bake("Wharf footings",cut);
    }
}
