using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Drive
{
    // A pair of stage leaves above the pump house's tailwater channel.
    // The hinges are local. At zero angle their tops follow the exact
    // transverse edges and grade of the course solver at every station.
    readonly Transform[] leaf=new Transform[2];
    Transform shutter,stopLamps,goLamps;
    const int girder=0xb6532b, cap=0xf5b341, plate=0x304b56;
    static V Rim(int z,int side,float h=0)=>Ground(Spur.Outer(z)+V.right*(side==0?0:Spur.Width),h);
    static V Pivot(int i)=>Rim(i==0?Spur.Nose:Spur.Foot,0,.012f);
    static V Seam(int i)=>Rim(Spur.Joint,i,.07f);

    void BuildGallery(){
        var b=new MeshBatch();
        Transform Batch(string name){
            Transform t=b.Bake(name,valley.solid);t.SetParent(stageRoot,false);return t;
        }
        // The channel is inset into the event-only meadow mesh.
        for(int z=Spur.Foot;z<Spur.Nose;z++){
            V a=Rim(z,0,-1.87f),c=Rim(z+1,0,-1.87f);
            V e=Rim(z,1,-1.87f),d=Rim(z+1,1,-1.87f);
            b.Face(0x2a6670,a,c,d,e);
            // Mineral water discharges below the masonry lip. A narrow bright
            // line of foam breaks up the reflected shadow beneath each leaf.
            float plume=Ease(604,612,z)*Ease(620,613,z);
            V start=a+V.up*.027f;
            V next=c+V.up*.027f;
            float reach=.4f+plume*(1.9f+.6f*Sin(z*1.41f));
            b.Face(0x477f83,start,next,next+V.right*(reach+.45f),start+V.right*reach);
            if(z>=610&&z<615){
                b.Segment(plate,a+V.up*.9f,c+V.up*.9f,.83f,.22f);
                for(int line=0;line<7;line++){
                    V from=V.Lerp(a,c,line/7f)+V.up*.88f+V.right*.16f;
                    V into=from+V.right*(.54f+Sin(line*5+z)*.11f)-V.up*.83f;
                    b.Segment(line%3==0?0xcadcd3:0x74aba7,from,into,.14f,.038f);
                    b.Segment(0xa6c9bf,into,into+V.right*(.29f+.21f*Cos(13*line+z)),.124f);
                }
            }
            for(int i=0;i<4;i++){
                V s=V.Lerp(a,e,.09f+.25f*i+.065f*Sin(z*3+i*8))+V.up*.02f;
                s.z+=.48f+Cos(i*17+z*2)*.37f;
                b.Segment(i==0?0x95bfc0:i==2?0x3f7b80:0x32606b,s,s+new V(.8f+.68f*Cos(z*7+i),0,.08f),.048f);
            }
            for(int j=0;j<2;j++){
                V p=Rim(z,j,-2.16f),q=Rim(z+1,j,-2.16f);
                b.Segment(0x354348,p,q,.3f,1.33f);
                b.Segment(0x696052,p+V.up*1.33f,q+V.up*1.33f,.33f,.78f);
                b.Segment(plate,p+V.up*2.08f,q+V.up*2.08f,.48f,.1f);
            }
        }
        foreach(int z in new[]{Spur.Foot,Spur.Nose}){
            b.Segment(steel,Rim(z,0,-2.2f),Rim(z,1,-2.2f),.27f,2.2f);
            for(int j=0;j<2;j++){
                float sign=j==0?-1:1;
                if(z==Spur.Foot&&j==1)continue; // Gallery wall takes this bearing.
                V p=Rim(z,j)+V.right*(sign*.62f);
                b.Box(0x897864,p-V.up*.32f,1.18f,.89f,1.74f);
                b.Box(plate,p+V.up*.57f,1.01f,.76f,1.55f);
                b.Box(0x274048,p+V.up*1.33f,.81f,.32f,1.22f);
                b.Box(girder,p+V.up*1.65f,.67f,1.85f,.79f);
                for(int k=0;k<4;k++)b.Box(steel,p+V.up*(1.85f+k*.25f),.69f,.09f,.83f);
                b.Box(cap,p+V.up*3.46f,.83f,.16f,.92f);
                b.Box(steel,p+V.up*3.62f,.78f,.6f,.87f);
                b.Box(steel,p+V.up*4.22f,.94f,.13f,.99f);
            }
        }
        Batch("Tailrace • wet masonry and iron shoes");
        // Continuous, flush-retracting guard along the actual closed boundary.
        for(int z=Spur.Nose;z<Spur.Start;z++){
            V p=Ground(Spur.Lip(z)),q=Ground(Spur.Lip(z+1));
            if(z%2==0)b.Box(steel,p,.17f,1.08f,.19f);
            b.Segment(steel,p+V.up*.5f,q+V.up*.5f,.19f,.32f);
            b.Segment(z%4<2?cream:oxide,p+V.up*.79f,q+V.up*.79f,.28f,.22f);
        }
        shutter=Batch("Gallery • retracting fence");
        for(int phase=0;phase<2;phase++){
            foreach(int z in new[]{Spur.Nose,Spur.Foot})for(int j=0;j<2;j++){
                if(z==Spur.Foot&&j==1)continue;
                V p=Rim(z,j)+V.right*(j==0?-.62f:.62f)+V.up*3.69f;
                b.Box(phase==0?0xff4924:0x21ffae,p+V.up*.67f,1.04f,.18f,1.10f);
                b.Box(phase==0?0xffbc53:0xaaffc3,p+V.up*.86f,.61f,.07f,.65f);
                b.Box(phase==0?0xff4720:0x3beeaf,p,.84f,.47f,.92f);
                b.Box(phase==0?0xffb044:0xb3ffd9,p+V.up*.17f,.86f,.16f,.94f);
            }
            if(phase==0)stopLamps=Batch("Closed • red lenses");
            else goLamps=Batch("Cross • green lenses");
        }
        for(int n=0;n<2;n++){
            V pivot=Pivot(n);
            for(int z=n==0?Spur.Joint:Spur.Foot;z<(n==0?Spur.Nose:Spur.Joint);z++){
                V L(float x,float h=0)=>Rim(z,0,h+.012f)-pivot+V.right*x;
                V R(float x,float h=0)=>Rim(z+1,0,h+.012f)-pivot+V.right*x;
                float w=Spur.Width;
                b.Face(0x56656b,L(0),R(0),R(w),L(w));
                b.Face(0x22353c,L(0,-.18f),L(w,-.18f),R(w,-.18f),R(0,-.18f));
                b.Segment(plate,L(0),L(w),.034f,.009f);
                b.Segment(z%2==0?girder:plate,L(.04f,-.5f),L(w-.04f,-.5f),.2f,.34f);
                foreach(float x in new[]{.38f,3.21f,6.19f,w-.38f}){
                    b.Segment(plate,L(x,-.75f),R(x,-.75f),.24f,.6f);
                    b.Segment(girder,L(x,-.79f),R(x,-.79f),.47f,.1f);
                }
                for(int j=0;j<2;j++){
                    float x=j==0?.1f:w-.1f,s=j==0?1:-1;
                    b.Segment(girder,L(x,-.6f),R(x,-.6f),.34f,.78f);
                    b.Segment(cream,L(x+s*.55f),R(x+s*.55f),.14f,.02f);
                    b.Segment(0x3e4f55,L(x+s*1.22f),R(x+s*1.22f),.45f,.012f);
                    b.Segment(z%2==0?cap:steel,L(x,.18f),R(x,.18f),.39f,.11f);
                    b.Box(plate,L(x,.22f),.11f,1,.13f);
                    b.Segment(girder,L(x,.6f),R(x,.6f),.11f,.13f);
                    b.Segment(cap,L(x,1.15f),R(x,1.15f),.17f,.15f);
                }
                if(z%2==0){
                    b.Segment(cream,L(w*.5f),R(w*.5f),.12f,.017f);
                    for(int j=0;j<3;j++){
                        float x=.55f+2.9f*j;
                        b.Segment(0xd38c46,z%4==0?L(x,-.49f):L(x+2.35f,-.49f),
                            z%4==0?R(x+2.35f,-.49f):R(x,-.49f),.19f,.19f);
                    }
                }
            }
            V tip=Seam(0)-pivot-V.up*.058f;
            b.Box(steel,tip+new V(4.7f,-.84f,0),9.38f,.84f,.19f);
            for(int k=0;k<10;k++)
                b.Box(k%2==0?cap:plate,tip+new V(.47f+k*.94f,-.7f,0),.94f,.49f,.216f);
            leaf[n]=Batch(n==0?"Upstream leaf":"Downstream leaf");
            leaf[n].position=pivot;
        }
    }

    void GalleryFrame(int age){
        bool down=age>=Chain.Break;
        if(goLamps.gameObject.activeSelf!=down)goLamps.gameObject.SetActive(down);
        if(stopLamps.gameObject.activeSelf==down)stopLamps.gameObject.SetActive(!down);
        shutter.localPosition=V.down*(1.26f*Ease(Chain.Break-26,Chain.Break,age));
        for(int i=0;i<2;i++){
            float s=Clamp01((age-8-i*11f)/(Chain.Break-8-i*11f));
            float swing=1-s*s*(1.86f-.86f*s);
            leaf[i].localRotation=Quaternion.AngleAxis((i==0?1:-1)*73*swing,V.right);
        }
    }
    void FrameCrossing(){
        // World-space, position-based lead. No roll, cut or carried camera state.
        float z=car.pos.z;
        float weight=Ease(680,648,z)*Ease(552,597,z);
        if(weight<=0)return;
        float approach=Ease(610,645,z);
        float dx=Clamp((51-car.pos.x)*.46f,-6,5);
        var t=cam.transform;
        t.position+=weight*(new V(dx,-.58f,-5.8f-8.8f*approach)-t.forward*(10+24*approach));
    }
}
