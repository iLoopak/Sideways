using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    // Ridge festival scenery. All moving parts are built once and animation
    // is a pure function of the same course tick as the contact shapes.
    Transform stageRoot,signal;
    readonly Transform[] shutters=new Transform[18],stone=new Transform[Chain.Stones],chips=new Transform[38];
    readonly V[] hinges=new V[18];
    readonly float[] bearings=new float[18];
    int lastBurst,soundState,oldBars;
    volatile float bell,clack,panFx,rumbleFx,settleFx;
    static V Ground(V p,float y=0)=>Valley.P(p.x,p.z,y);
    const int steel=0x293d42,oxide=0xb94326,cream=0xfbe9bc,zinc=0x709183;
    static void Rock(MeshBatch b,V p,float w,float h,float depth,int seed,bool bush=false){
        // Three irregular fractured rings, pale sedimentary cap and darker foot.
        int[] stonework=bush?new[]{0x738644,0x879941,0x526732,0x4e692a,0x617b31,0x699141}:new[]{0x8e7962,0xa39378,0xb49675,0xc0ad8e,0x897961,0xbda387};
        V Vertex(int j,int layer){
            j%=8;
            float a=j*PI*.25f+seed*.8f+.17f*layer;
            float r=(.89f+.11f*Sin(j*14+seed))*(layer==0?.93f:layer==1?1.06f:.71f);
            return p+new V(w*r*Sin(a),h*(layer==0?-.13f:layer==1?.39f+.18f*Cos(j*2.7f):.93f+.1f*Sin(j*8+seed)),depth*r*Cos(a));
        }
        for(int i=0;i<8;i++){
            for(int j=0;j<2;j++)b.Face(stonework[(seed+i+j*3)%6],Vertex(i,j),Vertex(i+1,j),Vertex(i+1,j+1),Vertex(i,j+1));
            b.Face(bush?0x94a64e:seed%2==0?0xc7b394:0xd9c8a9,Vertex(i,2),Vertex(i+1,2),p+V.up*h,p+V.up*h);
            b.Face(0x756047,Vertex(i+1,0),Vertex(i,0),p,p);
        }
    }
    void BuildStage(){
        stageRoot=new GameObject("Chain Reaction • quarry theatre").transform;
        stageRoot.SetParent(raceRoot,false);
        var b=new MeshBatch();
        Transform Bake(string label,bool road=false){
            var t=b.Bake(label,road?valley.cut:valley.solid);t.SetParent(stageRoot,false);return t;
        }
        // Separate 72 m apron with a raised stone splitter between the branches.
        for(int z=Spur.End;z<Spur.Start;z++){
            V a=Ground(Spur.Outer(z),.006f),c=Ground(Spur.Outer(z+1),.006f);
            bool island=z>=Spur.Tail&&z<Spur.Nose;
            V d=Ground(island?Spur.Inner(z):Spur.Lip(z),.006f);
            V e=Ground(island?Spur.Inner(z+1):Spur.Lip(z+1),.006f);
            b.surface=18;b.Face(0x817d73,a,c,e,d);
            b.surface=255;
            for(int edge=0;edge<(island?2:1);edge++){
                int s=edge==0?1:-1;V l=edge==0?a:d,r=edge==0?c:e;
                b.Segment(0xb9ac91,l,r,.38f,.17f);
                b.Segment(cream,l+V.right*(s*.52f),r+V.right*(s*.52f),.105f,.026f);
                b.Segment(0x554f49,l+V.right*(s*.26f),r+V.right*(s*.26f),.13f,.019f);
                if(z%4==0){
                    b.Box(steel,l,.14f,.89f,.13f);
                    b.Box(cream,l+V.up*.69f,.18f,.18f,.17f);
                }
                b.Segment(edge==0?zinc:steel,l+V.up*.51f,r+V.up*.51f,.17f,.22f);
            }
            if(island){
                V x=Ground(Spur.Lip(z)),q=Ground(Spur.Lip(z+1));
                b.Face(0xa58c67,d,e,q,x);
                if(z%2==0)Rock(b,d+V.right*.88f,.72f,.67f,1.08f,z);
            }
            // Staggered courses of cut stone backed by a planted bank. Use
            // the actual curve normal at the return so the curb stays clear.
            float Height(int at)=>.3f+Ease(570,586,at)*(1-Ease(612,631,at))*(1.71f+.43f*Sin(at*.52f));
            V Bank(int at,float dx,float h)=>Ground(Spur.Outer(at),h)-V.right*dx;
            float y=Height(z),ny=Height(z+1);
            void Skin(int tint,float x,float height,float rise,float xx,float hh,float rr){
                V L(int k,float dx,float h,float r)=>Bank(k,dx,h+r*Height(k));
                b.Face(tint,L(z,x,height,rise),L(z,xx,hh,rr),L(z+1,xx,hh,rr),L(z+1,x,height,rise));
            }
            Skin(0x756957,.43f,-.2f,0,.81f,0,1);
            for(int course=0;course<4;course++){
                float t=course/4f;
                var start=Bank(z,.39f+.38f*t,y*t);
                var end=Bank(z+1,.39f+.38f*t,ny*t);
                b.Segment((z+course*3)%5==0?0xaa9678:course==0?0x897961:0x9a896d,
                    V.Lerp(start,end,.012f),V.Lerp(start,end,.99f),.1f,Min(y,ny)*.233f);
            }
            b.Segment(0xd0bea1,Bank(z,.78f,y),Bank(z+1,.78f,ny),.49f,.13f);
            Skin(0xa99877,.8f,-.03f,1,1.3f,0,1);
            Skin(0x84934a,1.3f,0,1,3.8f,.41f,1);
            Skin(0x899850,3.8f,.41f,1,8.2f,-.29f,0);
            if(z>572&&z<624&&z%5==1){
                V root=Bank(z,2.7f,y+.08f);
                for(int j=0;j<7;j++){
                    float u=j*2.7f;
                    Rock(b,root+new V(Cos(u)*.6f,.16f,Sin(u)*.77f),.37f,.45f,.46f,z+j,true);
                }
            }
            if(z>580&&z<616&&z%7==0){
                V root=Bank(z,5.1f,y*.65f);
                Rock(b,root,1.55f,1.5f+Sin(z),2.73f,z);
                Rock(b,root-V.right*1.07f,1.21f,2.62f+Cos(z),1.68f,z+3);
            }
        }
        Bake("Stonecut link • grouted shoulders",true);
        // Pump gallery on the actual island. Brick piers, louvres and a folded zinc roof.
        for(int z=593;z<=611;z+=3){
            V foot=Valley.P(57.7f,z);
            b.Box(0x83533a,foot,4.14f,3.17f,3.08f);
            b.Box(0xb9a588,foot,4.55f,.52f,3.1f);
            foreach(int s in new[]{-1,1}){
                V side=foot+V.right*(2.1f*s);
                b.Box(0x233d40,side+V.up*.99f,.14f,1.63f,2.2f);
                for(int k=0;k<6;k++)b.Box(zinc,side+V.up*(1.12f+.25f*k),.25f,.082f,2.13f);
                b.Box(0xd0b58a,side+V.forward*1.37f,.37f,3.17f,.33f);
                V ridge=foot+V.up*4.11f,edge=foot+V.right*(2.54f*s)+V.up*3.13f;
                for(int j=0;j<6;j++){
                    V dz=V.forward*(j*.51f-1.6f),run=V.forward*.56f;
                    V l=s==1?ridge:edge,r=s==1?edge:ridge;
                    b.Face(j%2==1?0x467069:0x507e74,l+dz,l+dz+run,r+dz+run,r+dz);
                    b.Segment(steel,l+dz,r+dz,.052f,.05f);
                }
                b.Box(steel,edge-V.up*.15f,.14f,.18f,3.21f);
            }
            b.Box(steel,foot+V.up*4.06f,.32f,.17f,3.1f);
        }
        foreach(int z in new[]{591,613}){
            b.Box(cream,Valley.P(57.7f,z,3.1f),4.09f,.48f,.19f);
            b.Box(steel,Valley.P(57.7f,z,3.57f),2.52f,.31f,.2f);
        }
        foreach(int x in new[]{56,59}){
            b.Box(oxide,Valley.P(x,602,3.5f),.69f,2.06f,.75f);
            b.Box(cream,Valley.P(x,602,5.48f),.86f,.18f,.93f);
            b.Box(steel,Valley.P(x,602,5.66f),.54f,.03f,.63f);
            b.Box(steel,Valley.P(x,602,3.39f),1.01f,.43f,1.18f);
            for(int j=0;j<6;j++)b.Box(0x963c26,Valley.P(x,602,3.96f+.24f*j),.72f,.046f,.76f);
        }
        foreach(int z in new[]{Spur.Nose,Spur.Tail}){
            V p=Ground(Spur.Lip(z));
            b.Box(steel,p,.63f,2.2f,.47f);
            for(int j=0;j<6;j++)b.Box(j%2==0?cream:oxide,p+V.up*(.33f*j+.1f),.77f,.31f,.5f);
        }
        for(int side=-1;side<=1;side+=2){
            V p=Ground(Ridge.Edge(1,Ridge.Finish,side));
            b.Box(steel,p,.19f,3.77f,.19f);
            for(int j=0;j<6;j++)for(int k=0;k<2;k++)
                b.Box((j+k)%2==0?cream:steel,p+new V((k-.5f)*.38f,1.28f+j*.38f,0),.38f,.38f,.2f);
        }
        for(int z=595;z<=610;z+=7){
            b.Box(steel,Valley.P(56.13f,z,3.51f),1.03f,.15f,1.85f);
            b.Box(0x709299,Valley.P(56.13f,z,3.65f),.86f,.054f,1.7f);
            for(int j=-1;j<2;j++)b.Box(steel,Valley.P(56.13f,z+.54f*j,3.71f),1,.045f,.059f);
            b.Box(steel,Valley.P(55.29f,z),.13f,3.14f,.15f);
        }
        Bake("Copper roof • vent gallery");
        // Painted timber flats follow the original shoulder at metre stations.
        for(int i=0;i<shutters.Length;i++){
            int z=Spur.Start-i;
            V u=Ground(Spur.Lip(z)),v=Ground(Spur.Lip(z-1));
            float w=(u-v).magnitude;
            hinges[i]=(u+v)*.5f;bearings[i]=Atan2(u.z-v.z,v.x-u.x)*Rad2Deg;
            float h=i%6==0?3.46f:3.14f;
            b.Box(0x6a4130,V.zero,w,.51f,.37f);
            for(int k=0;k<6;k++){
                float x=(k-2.5f)*w/6;
                b.Box(k%2==0?0xbc4a2d:0x9c3821,new V(x,.5f,0),w*.158f,h-.5f,.19f);
                b.Box(cream,new V(x,1.06f+.14f*(i%2==0?k:5-k),0),w*.161f,.44f,.212f);
                if(k%2==0)b.Box(0x814827,new V(x,.34f,.03f),w*.046f,.47f,.37f);
            }
            b.Box(0x643a24,new V(-w*.45f,0,0),.16f,h,.38f);
            b.Box(0xead8ae,V.up*.46f,w,.11f,.3f);
            b.Box(0x192f35,V.up*2.48f,w,.42f,.22f);
            for(int k=0;k<3;k++)b.Box(0x638384,new V((k-1)*w*.29f,2.54f,0),w*.24f,.28f,.245f);
            b.Box(steel,V.up*3.01f,w+.045f,.18f,.55f);
            b.Box(zinc,V.up*3.17f,w+.045f,.092f,.59f);
            shutters[i]=Bake("Timber flat");
        }
        // A stage bluff at Bell Bend, outside the right guardrail.
        for(int z=475;z<=492;z+=2){
            V p=Ground(Ridge.Edge(1,z,-1));
            Rock(b,p-V.right*3.35f,3.22f,3.6f+Cos(z)*.4f,2.7f,z);
            Rock(b,p-V.right*6.66f,4.8f,6.52f+Cos(z)*1.46f,3.3f,z+3);
            for(int i=0;i<3;i++)Rock(b,p-V.right*(.6f+.24f*i),.57f,.6f+.34f*i,.93f,z+i);
        }
        Bake("Bell Bend • limestone shelves");
        for(int j=0;j<stone.Length;j++){
            float r=Chain.Size(j);
            Rock(b,V.down*r*.43f,r,r*1.55f,r,31+j);
            stone[j]=Bake("Stage stone");
        }
        for(int j=0;j<chips.Length;j++){
            if(j<4){
                if(j<2)b.Box(j==0?0xd09050:oxide,V.zero,.085f,.093f,j==0?1.11f:.68f);
                else Rock(b,V.zero,.26f,.39f,.29f,j+4);
                chips[j]=Bake("Splinter");
            }else chips[j]=Instantiate(chips[j%4],stageRoot);
        }
        foreach(int z in new[]{638,620,487,480}){
            V p=Ground(SpurOrRock(z));
            b.Box(0xffaa26,p+V.up*3.5f-.38f*V.right,.44f,.23f,.45f);
        }
        signal=Bake("Stage beacons");
        static V SpurOrRock(int z)=>z>600?Spur.Lip(z):Ridge.Edge(1,z,-1);
        foreach(int z in new[]{638,620,487,480}){
            V point=Ground(SpurOrRock(z))-.38f*V.right;
            b.Box(steel,point,.09f,3.53f,.09f);
            b.Box(steel,point+V.up*3.37f,.49f,.15f,.52f);
        }
        Bake("Beacon stands");
    }
    void OpenStage(){
        if(!stageRoot)BuildStage();
        valley.ShowSpur(true);Spur.Set(true);
        stageRoot.gameObject.SetActive(true);
        lastBurst=oldBars=soundState=0;
    }
    void CloseStage(){
        if(!stageRoot)return;
        stageRoot.gameObject.SetActive(false);
        valley.ShowSpur(false);Spur.Set(false);
        bell=clack=rumbleFx=settleFx=0;
        var main=mist.main;main.simulationSpeed=1;
    }
    void OnDestroy(){if(stageRoot)Spur.Set(false);}
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    void StageFrame(){
        var a=trial.arcade;
        int now=trial.duel.ticks,age=a.Age;
        int gate=a.gallery.Age(now),fall=a.scree.Age(now);
        int hit=a.last==null?-10000:age-a.last.impact;
        bool wood=a.last==a.gallery;
        bool warning=age>=0&&hit<0;
        signal.gameObject.SetActive(warning&&age%44<28);
        for(int i=0;i<shutters.Length;i++){
            float seconds=Max(0,(gate-Chain.Break+13-Abs(i-8)*2.1f)/180f);
            float t=Clamp01(seconds*1.13f);
            float travel=1-Pow(1-t,2.35f);
            V p=hinges[i]-V.right*(travel*(hinges[i].x-Spur.Outer(Spur.Start-i).x+2.25f+i%3*.44f));
            p.z+=Sin(i*13.4f)*travel*.73f;
            p.y=Valley.Height(p.z)+Sin(t*PI)*(2.96f+.4f*(i%5))+t*.62f;
            float angle=Min(1,t*1.45f)*(85+Sin(i*2.1f)*19);
            shutters[i].SetPositionAndRotation(p,Quaternion.Euler(angle,bearings[i]+t*Cos(i*7)*60,Sin(i*8)*Sin(t*PI)*64));
        }
        for(int j=0;j<stone.Length;j++){
            float arrival=Chain.Landing(j),t=Clamp01((fall-arrival+130)/130f);
            float land=Max(0,(fall-arrival)/180f),r=Chain.Size(j);
            V p=Chain.Stone(j);
            float leave=Ease(Chain.Release(j)-12,Chain.Release(j)+38,fall);
            p.x=Lerp(57.9f+j*.37f,p.x,t);
            p.z+=Cos(j*2.6f)*(1-t)*4;
            p.y=Valley.Height(p.z)+r*.53f+(1-t*t)*(5.7f+j*.35f)+Abs(Sin(land*13))*Exp(-4.7f*land)*.8f-leave*2.34f;
            stone[j].SetPositionAndRotation(p,Quaternion.Euler((t-1)*260,j*53+t*112,(1-t)*210));
        }
        bool strike=lastBurst!=a.burstAt;
        if(strike)lastBurst=a.burstAt;
        if(FloorToInt(a.charge)>oldBars)bell=.45f;
        oldBars=FloorToInt(a.charge);
        if(age>=0){
            V origin=wood?hinges[8]:Ground(Chain.Stone(2));
            panFx=Clamp(V.Dot(origin-root.position,cam.transform.right)*.084f,-.82f,.82f);
            if(soundState<a.shots*2-1){soundState=a.shots*2-1;bell=1;}
            rumbleFx=warning?Ease(-158,-5,hit):0;
            if(hit>=0&&soundState<a.shots*2){
                soundState=a.shots*2;clack=1;settleFx=1;
                for(int j=0;j<14;j++){
                    V p=wood?hinges[j+2]:Ground(Chain.Stone(j%Chain.Stones));
                    Puff(p,wood?-1:1,wood?.85f:1.35f,j);
                }
            }
            if(strike){clack=.8f;for(int j=0;j<4;j++)Puff(Ground(a.burst),1,.95f,j);}
            if(hit>0&&hit<79){
                float amplitude=.063f*Exp(-hit*.058f);
                cam.transform.position+=amplitude*(cam.transform.right*Sin(hit*.52f)+cam.transform.up*Cos(hit*.4f));
            }
        }
        for(int i=0;i<chips.Length;i++){
            Transform t=chips[i];
            float seconds=(hit-i%15)/180f;
            bool live=seconds>0&&seconds<1.53f&&((i%4<2)==wood);
            if(t.gameObject.activeSelf!=live)t.gameObject.SetActive(live);
            if(!live)continue;
            float d=1-Exp(-3*seconds);
            V p=wood?hinges[i%18]:Ground(Chain.Stone(i%6));
            p.x+=d*(wood?-1:1)*(1+i%8);
            p.z+=d*Sin(i*17)*4;
            float y=1+seconds*(3.3f+.55f*(i%7)-7.4f*seconds);
            t.position=Ground(p,Max(.05f,y));
            float spin=Min(1,seconds);
            t.localRotation=Quaternion.Euler(spin*540,i*53+spin*540,spin*366);
            t.localScale=V.one*Clamp01((1.53f-seconds)*2.5f);
        }
    }
    void Puff(V p,float side,float scale,int j){
        mist.Emit(new ParticleSystem.EmitParams{position=p+V.up*.6f,velocity=new V(side*(j%4+.6f),1.2f+j%3,Sin(j*3)*2),
            startSize=(3.1f+j%3)*scale,startLifetime=.65f+.27f*(j%4),startColor=new Color(.91f,.8f,.59f,.61f)},2);
    }
}
