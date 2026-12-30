using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class MeshBatch
{
    protected void TintLast(Color32 a,Color32 b,Color32 c,Color32 d){
        int i=colors.Count-4;
        colors[i]=a;colors[i+1]=b;colors[i+2]=c;colors[i+3]=d;
    }
}

public partial class Valley
{
    const int chalk=0xe7ddc1,patrol=0x284654,clay=0xc65128,gauge=0xf5ae36;
    GameObject estateFences;
    void Highlands(){
        for(int i=0;i<80;i++)if(Ridge.Open(i)){
            V a=Lift(Estate.Arc(i,30.5f)),b=Lift(Estate.Arc(i+1,30.5f));
            Segment(i%2==0?clay:chalk,a,b,.21f,.76f);
        }
        estateFences=Bake("Closed for Brick Terrace",cut).gameObject;
        // The last orchard row supplies the bottom seam at 436.
        V Land(int x,int z){
            float shoulder=SmoothStep(0,1,(Abs(x)-64)/65f);
            float old=shoulder*(8+18*PerlinNoise(x*.018f,z*.022f));
            float bluff=SmoothStep(0,1,Max((Abs(x)-89)/59f,(z-946)/68f));
            float spur=SmoothStep(0,1,(16-Abs(x))/15f)*SmoothStep(0,1,(842-z)/46f);
            float y=(bluff*31+spur*14)*(.43f+PerlinNoise(x*.031f,z*.026f));
            // Low, irregular banks outside the switchbacks. Keep the entire
            // shoulder flat including the diagonals of the four metre grid.
            if(x>0 && z<878){
                float gap=Abs(x-Ridge.X(1,z))-Ridge.Half(1,z)*Sqrt(1+Pow(Ridge.Gradient(z),2));
                y+=SmoothStep(0,1,(gap-10)/14f)*SmoothStep(0,1,(878-z)/35f)*5*PerlinNoise(x*.047f,z*.03f);
            }
            return P(x,z,Lerp(old,y,SmoothStep(0,1,(z-436)/18f))-.074f);
        }
        // The grass-to-ballast transition uses vertex colour, keeping it
        // continuous across batch boundaries and independent of texture density.
        Color32 GroundTint(int x,int z){
            float q=SmoothStep(0,1,Min((z-439)/45f,(765-z)/75f))*SmoothStep(0,1,(-x+12*Sin(z*.07f))/28f);
            var grass=Ink(0x929e56,20);
            Color32 c=Color32.Lerp(grass,Ink(0xb7a381,20),q);
            return c;
        }
        for(int z=436;z<1036;z+=4){
            surface=20;
            for(int x=-156;x<156;x+=4){
                Face(0xffffff,Land(x,z),Land(x,z+4),Land(x+4,z+4),Land(x+4,z));
                TintLast(GroundTint(x,z),GroundTint(x,z+4),GroundTint(x+4,z+4),GroundTint(x+4,z));
            }
            if(z%48==24)RidgeBatch("High meadow",cut,true);
        }
        Bake("Divide",cut,false);
        for(int s=-1;s<=1;s+=2){
            V Toe(int j)=>Estate.Arc((s==1?27:68)-j,30.5f);
            V Lip(int j)=>V.Lerp(Ridge.Edge(s,426,-1),Ridge.Edge(s,426,1),j/15f);
            for(int i=0;i<15;i++)Paving(Toe(i),Lip(i),Lip(i+1),Toe(i+1));
            for(int t=-1;t<=1;t+=2){
                V a=Ridge.Mouth(s,t),b=Ridge.Edge(s,426,t);
                Shoulder(a,b,t,400);
                V sign=Lift(b)+V.right*t*1.25f;
                Box(iron,sign,.14f,3,.14f);
                Box(s<0?clay:patrol,sign+V.up*1.62f,1.98f,1.39f,.13f);
                for(int k=0;k<(s<0?2:3);k++)
                    Segment(chalk,sign+new V(-.78f+k*.52f,1.9f,-.09f),sign+new V(-.32f+k*.52f,2.77f,-.09f),.2f,.055f);
            }
            for(int z=426;z<882;z++){
                V a=Ridge.Edge(s,z,-1),b=Ridge.Edge(s,z+1,-1),c=Ridge.Edge(s,z+1,1),d=Ridge.Edge(s,z,1);
                Paving(a,b,c,d);
                int begin=Cursor;
                Shoulder(a,b,-1,z);
                if(s==1&&(z>=Spur.End&&z<Spur.Tail||z>=Spur.Nose&&z<Spur.Start))ClassicOnly(begin);
                Shoulder(d,c,1,z);
                if(z%7<3&&Ridge.Half(s,z)>3.9f)Segment(chalk,Lift((a+d)/2,.022f),Lift((b+c)/2,.022f),.11f);
                if(z%34==0)Beacon(Lift(s>0?c:b)+V.right*s*.88f,s);
                if(z%45==0)RidgeBatch(s>0?"Pine divide":"Kiln road",cut);
            }
            RidgeBatch("Summit approach",cut);
        }
        for(int i=0;i<160;i++){
            V a=Ridge.Crest(i,-1),b=Ridge.Crest(i+1,-1),c=Ridge.Crest(i+1,1),d=Ridge.Crest(i,1);
            Paving(a,b,c,d);
            Shoulder(a,b,-1,900+i);Shoulder(d,c,1,900+i);
            if(i%7<3)Segment(chalk,Lift((a+d)/2,.022f),Lift((b+c)/2,.022f),.1f);
        }
        Bake("Radio saddle",cut);
        foreach(int z in new[]{461,602,706,829,843,855}){
            int s=z==855?-1:1;
            for(int t=-1;t<=1;t+=2){
                V p=Lift(Ridge.Edge(s,z,t))+V.right*t*.63f;
                Box(patrol,p,.16f,2.52f,.16f);
                Box(z==461||z==855?chalk:gauge,p+V.up*1.35f,.2f,1.22f,.62f);
                if(z==461||z==855)Box(patrol,p+V.up*1.89f,.22f,.21f,.65f);
            }
        }
        Verges();
        Benches();
        ScaleHouse();
        Mast();
        for(int z=442;z<882;z+=5){
            int k=Clamp(z+RoundToInt(R(-2,2)),440,880);
            for(int j=-1;j<=1;j+=2){
                float x=Ridge.Edge(1,k,j).x+j*R(8,15);
                int first=Cursor;
                if(x>16&&x<89)Tree(x,k,R(4,11),Land(RoundToInt(x),k).y-Height(k));
                if(j<0&&k>557&&k<647)ClassicOnly(first);
                if(k>710){
                    x=Ridge.Edge(-1,k,j).x+j*R(9,15);
                    if(x< -16&&x> -89)Tree(x,k,R(4,10));
                }
            }
            if(z%40==37)RidgeBatch("Highland firs",cut);
        }
        for(int i=0;i<=160;i+=3){
            var v=Ridge.Crest(i,i%2==0?2.54f:-2.42f);
            Tree(v.x,v.z,R(5,12));
        }
        surface=255;Bake("Crest grove",cut);
    }
    static V Lift(V a,float h=0)=>P(a.x,a.z,h);
    void Paving(V a,V b,V c,V d){
        surface=18;
        Face(0x747881,Lift(a),Lift(b),Lift(c),Lift(d));
        surface=255;
    }
    void Shoulder(V a,V b,int t,int z){
        V outwards=V.Cross(V.up,b-a).normalized*t;
        V A(float x,float h=0)=>Lift(a+outwards*x,h);
        V B(float x,float h=0)=>Lift(b+outwards*x,h);
        surface=19;
        Segment(0x57595a,A(-.17f,.012f),B(-.17f,.012f),.34f);
        Segment(chalk,A(-.45f,.022f),B(-.45f,.022f),.11f);
        bool scales=a.x<0&&z>=610&&z<634;
        bool bank=a.x>0&&z>603&&z<665&&t<0;
        float height=scales?1.06f:bank?2.32f:.18f;
        Segment(0xbab1a1,A(.17f,-.11f),B(.17f,-.11f),.34f,height+.11f);
        surface=255;
        if(scales||bank){
            Segment(scales&&z%4<2?gauge:chalk,A(.17f,height),B(.17f,height),.37f,.09f);
            if(z%4==0)Box(iron,A(.15f,.03f),.08f,height,.066f);
        }else{
            Segment(metal,A(.12f,.46f),B(.12f,.46f),.15f,.24f);
            if(z%3==0){
                Box(iron,A(.11f),.14f,.78f,.15f);
                Box(z%6==0?clay:chalk,A(.12f,.68f),.18f,.18f,.17f);
            }
        }
    }
    void Beacon(V p,int s){
        Box(iron,p,.14f,5.55f,.14f);
        Box(iron,p+new V(-s*.77f,5.48f,0),1.72f,.1f,.14f);
        surface=204;Box(chalk,p+new V(-s*1.42f,5.23f,0),.64f,.25f,.42f);surface=255;
    }
    void Benches(){
        for(int z=450;z<740;z+=4){
            V Cut(int k,int j,int n){
                float bench=SmoothStep(0,1,Min((k-450)/49f,(740-k)/58f));
                float x=Ridge.Edge(-1,k,-1).x-5-j*6-n*2-2*PerlinNoise(k*.18f,j);
                return P(x,k,-.16f+bench*(j*4.8f+n*(4.9f+PerlinNoise(j,k*.2f))));
            }
            for(int j=0;j<3;j++){
                V a=Cut(z,j,0),b=Cut(z+4,j,0),c=Cut(z+4,j,1),d=Cut(z,j,1);
                surface=19;
                for(int q=0;q<4;q++){
                    float f=q*.25f,g=f+.25f;
                    Face(q==2?0xa2876e:q==0?0xb99c7e:0xd3b995,V.Lerp(a,d,f),V.Lerp(a,d,g),V.Lerp(b,c,g),V.Lerp(b,c,f));
                }
                Face(0xb7a381,d,Cut(z,j+1,0),Cut(z+4,j+1,0),c);
                if(j==2&&z%12==2)Tree(d.x-2,z,R(3,8),d.y-Height(z));
            }
            if(z%48==46)Bake("Cut limestone",cut);
        }
        Bake("High benches",cut);surface=255;
    }
    void ScaleHouse(){
        // Twin gravity bins and enclosed conveyor on the east edge of the working apron.
        void Silo(float x,int z){
            Shade(x,z,5,5,4,.54f);
            V foot=P(x,z);
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
                Box(iron,foot+new V(2*s,-.32f,2*t),.31f,8,.31f);
            V Rim(int i,float r,float h)=>foot+new V(Cos(i*PI/12)*r,h,Sin(i*PI/12)*r);
            for(int i=0;i<24;i++){
                void Band(float a,float b,float r,float u,int tone)=>
                    Face(tone,Rim(i,r,a),Rim(i,u,b),Rim(i+1,u,b),Rim(i+1,r,a));
                Band(3,7,.6f,3,metal);
                Band(7,11,3,3,chalk);Band(11,13,3,3,clay);Band(13,15,3,3,chalk);
                Band(15,16,3,.43f,patrol);
                Segment(iron,Rim(i,3.15f,7),Rim(i+1,3.15f,7),.12f,.15f);
            }
            for(int k=0;k<34;k++)Box(iron,foot+new V(-3.04f,k*.43f,0),.18f,.07f,.77f);
            Box(iron,foot+V.up*16,.85f,.57f,.85f);
        }
        Silo(-31,508);Silo(-31,516);
        Segment(patrol,P(-31,508,16),P(-5,498,7),2.22f,1.1f);
        for(int i=0;i<6;i++){
            var p=V.Lerp(P(-31,508,16),P(-5,498,7),i/6f);
            Box(iron,P(p.x,p.z),.33f,p.y-Height(p.z),.34f);
        }
        void Shed(int x,int z,int length,int tone){
            Shade(x,z,9,length,4,.56f);
            V at=P(x,z);
            Box(cement,at-V.up*.8f,9.6f,1.55f,length+.7f);
            Box(tone,at+V.up*.69f,9,5,length);
            for(int i=-length/2;i<length/2;i+=4){
                V bay=at+new V(-4.52f,.75f,i+2);
                Box(iron,bay,.18f,4.2f,3.5f);
                for(int j=0;j<9;j++)Box(metal,bay+new V(-.12f,j*.41f,0),.13f,.375f,3.18f);
                surface=205;Box(chalk,bay+V.up*4.25f,.19f,.43f,3.68f);surface=255;
            }
            for(int s=-1;s<=1;s+=2){
                V a=at+new V(5*s,5.63f,-length*.5f-.5f),b=at+new V(0,7,-length*.5f-.5f);
                V d=V.forward*(length+1);
                if(s==1)Face(patrol,b,b+d,a+d,a);else Face(patrol,a,a+d,b+d,b);
                for(int k=0;k<=length;k+=2)Segment(metal,a+V.forward*k,b+V.forward*k,.086f,.056f);
                Segment(iron,a,a+d,.19f,.2f);
                for(int j=0;j<2;j++)Segment(tone,a+d*j,b+d*j,.19f,.18f);
            }
        }
        Shed(-4,500,20,clay);Shed(-42,620,16,0xcdab73);
        // The covered transfer belt visibly connects the quarry cut and twin bins.
        V Belt(float u)=>V.Lerp(P(-86,508,8),P(-31,508,12),u);
        Segment(patrol,Belt(0),Belt(1),2.6f,1.3f);
        Segment(0xb7c4c6,Belt(0)+V.up*1.31f,Belt(1)+V.up*1.31f,2.77f,.19f);
        for(int i=0;i<22;i++){
            V a=Belt(i/22f),b=Belt((i+1)/22f);
            for(int k=-1;k<=1;k+=2){
                V off=V.forward*k*1.37f;
                Segment(gauge,a+off,b+off+V.up*1.3f,.14f,.12f);
                Segment(iron,a+off,b+off,.16f,.18f);
            }
        }
        foreach(int x in new[]{-83,-36}){
            float h=Belt((x+86)/55f).y-Height(508);
            Box(iron,P(x,508),.6f,h,2.3f);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<2;j++){
                V a=P(-52+s*(Ridge.throat+.35f),610+24*j);
                Box(patrol,a,.49f,4.45f,.48f);
                for(int k=0;k<4;k++)Box(gauge,a+V.up*(.55f+k*.72f),.51f,.31f,.52f);
                surface=204;Box(chalk,a+V.up*4.46f,.48f,.31f,.49f);surface=255;
                if(s>0)Box(patrol,a+new V(-Ridge.throat-.35f,4,0),5,.65f,.4f);
            }
        }
        Bake("Twin lime kilns and weighbridge",cut);
    }
    void Verges(){
        // Localized scree, stock piles, survey markers and grass at the cut.
        for(int z=436;z<874;z+=2){
            bool pit=z>463&&z<708;
            foreach(int s in new[]{-1,1})for(int t=-1;t<=1;t+=2){
                int first=Cursor;
                V a=Ridge.Edge(s,z,t),b=Ridge.Edge(s,z+2,t);
                V u=V.right*t;
                surface=19;
                V A=Lift(a,-.045f),B=Lift(b,-.045f);
                float r=pit&&s<0?R(1.7f,3.8f):R(.95f,1.9f);
                if(t>0)Face(0xb2a58b,A,B,B+u*r,A+u*r);
                else Face(0xb2a58b,A+u*r,B+u*r,B,A);
                surface=255;
                if(z%6==0)Shade(a.x,z,.22f,1.1f,2.65f,.34f);
                if(s<0&&pit){
                    if(z%4==0&&t<0){
                        for(int j=0;j<6;j++){
                            float n=R(.3f,1.2f);
                            Box(j%2==0?0xa69178:0xc2b39f,A+u*R(2,4)+V.forward*R(-1,1),n,n*.48f,n*.75f,R(0,70));
                        }
                    }
                    if(t>0 && z%10==0 && (z<495||z>571&&z<601||z>656)){
                        float x=a.x+7;
                        Shade(x,z,4,4,3,.6f);
                        for(int j=0;j<12;j++){
                            V Foot(int i)=>P(x+Cos(i*PI/6)*4,z+Sin(i*PI/6)*4,-.14f);
                            V top=P(x+.4f,z,3.3f);
                            Face(j%3==0?0x96836c:0xafa292,Foot(j),top,top,Foot(j+1));
                        }
                    }
                }else if(z%6==0){
                    float x=a.x+t*R(3.8f,6.8f);
                    if(Abs(x)>17&&Abs(x)<89)Tree(x,z,R(1,3.2f));
                }
                if(s==1&&t<0&&z>=564&&z<=640)ClassicOnly(first);
            }
            if(z%48==0)RidgeBatch("Verge planting",cut);
        }
        Bake("Scale approaches",cut);
        for(int z=534;z<=554;z+=4){
            V at=P(-11,z);
            for(int i=0;i<3;i++)Box(i==2?chalk:clay,at+V.up*i*.84f,4,.8f,3.8f);
            Shade(at.x,z,4,4,2,.56f);
        }
        Bake("Sorted blocks",cut);
    }
    void Mast(){
        V at=P(4,922);
        V Leg(int i,int k)=>at+new V(Cos(i*PI/2)*(3-k*.23f),k*3,Sin(i*PI/2)*(3-k*.23f));
        for(int i=0;i<4;i++)for(int k=0;k<11;k++){
            int paint=k%4<2?clay:chalk;
            Segment(paint,Leg(i,k),Leg(i,k+1),.29f,.19f);
            Segment(paint,Leg(i,k),Leg(i+1,k+1),.14f,.104f);
            Segment(paint,Leg(i,k),Leg(i+1,k),.12f,.16f);
        }
        Box(chalk,at+V.up*32,1,3,1);
        surface=204;Box(clay,at+V.up*35,.6f,.68f,.6f);surface=255;
        Box(patrol,at+V.right*9,8,3.5f,6);
        Box(chalk,at+V.right*9+V.up*3.48f,8.5f,.27f,6.45f);
        Bake("Radio relay",cut);
    }
}
