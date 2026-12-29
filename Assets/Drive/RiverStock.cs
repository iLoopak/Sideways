using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Both double-ended cab and launches are in metres, nose along local +Z.
// Model origins are the rail head and the loaded waterline respectively.
sealed class RiverStock : MeshBatch
{
    const int black=0x202c38, steel=0x647283, trim=0xabb7b5, cream=0xffe7b6,
        red=0xca3527, wine=0x842b30, glass=0x284352, teak=0xb96b3e;

    // Rounded pressed steel corners, also used to taper the hull.
    static V Rim(int i,float y,float x,float front,float rear,float radius){
        int k=i%16;
        float a=(k/4+(k%4)/3f)*PI*.5f;
        return new V((k<8?1:-1)*(x-radius)+radius*Sin(a),y,
            (k<4||k>=12?front-radius:rear+radius)+radius*Cos(a));
    }
    void Shell(params (int color,float y,float w,float f,float r,float bevel)[] rings){
        V At(int n,int j){
            var (_,y,w,f,r,b)=rings[n];
            return Rim(j,y,w,f,r,b);
        }
        for(int j=0;j<16;j++){
            for(int n=1;n<rings.Length;n++)
                Face(rings[n].color,At(n-1,j),At(n-1,j+1),At(n,j+1),At(n,j));
            int t=rings.Length-1;
            V c=V.up*rings[t].y;
            Face(rings[t].color,c,At(t,j),At(t,j+1),c);
        }
    }

    public Transform MotorCoach(Material mat,out Transform lamps){
        // High barrel roof and low sill of a single-unit local.
        Shell((0,.82f,1.28f,6.42f,-6.42f,.38f),
              (wine,1.17f,1.46f,6.59f,-6.59f,.42f),
              (red,1.72f,1.46f,6.59f,-6.59f,.42f),
              (cream,1.81f,1.46f,6.59f,-6.59f,.42f),
              (red,1.94f,1.46f,6.59f,-6.59f,.42f),
              (cream,3.01f,1.46f,6.42f,-6.42f,.42f),
              (wine,3.09f,1.50f,6.46f,-6.46f,.43f),
              (steel,3.24f,1.44f,6.42f,-6.42f,.4f),
              (trim,3.46f,1.19f,6.27f,-6.27f,.4f),
              (0xced0c1,3.57f,.74f,6.08f,-6.08f,.35f));
        Box(black,new V(0,.61f,0),2.48f,.32f,12.41f);
        Box(steel,new V(0,.22f,-.2f),2.13f,.46f,4.54f);
        for(int s=-1;s<=1;s+=2){
            for(int j=-2;j<=2;j++){
                float z=j*1.41f;
                void Strip(int c,float x,float h,float w,float length)=>Box(c,new V(s*x,h,z),.026f,w,length);
                Strip(black,1.466f,2,.87f,1.27f);
                surface=212;Strip(j%2==0?0x386077:glass,1.485f,2.055f,.75f,1.16f);
                surface=213;Strip(0xe4b879,1.49f,2.75f,.05f,1.08f);surface=255;
                Strip(trim,1.5f,2.61f,.038f,1.23f);
            }
            Box(black,new V(s*1.22f,.33f,0),.15f,.09f,5.6f);
            for(int d=-1;d<=1;d+=2){
                void Panel(int c,float x,float y,float z,float w,float h,float l)=>Box(c,new V(x*s,y,z*d),w,h,l);
                Panel(wine,1.466f,1,4.21f,.04f,2,1.17f);
                Panel(red,1.49f,1.06f,4.21f,.02f,1.88f,1.04f);
                Panel(glass,1.51f,1.96f,4.21f,.03f,.77f,.74f);
                Panel(trim,1.51f,1.57f,4.62f,.04f,.28f,.05f);
                Panel(black,1.31f,.68f,4.21f,.43f,.12f,1.16f);
                Panel(glass,1.47f,2,5.47f,.035f,.85f,.97f);
                Panel(black,.85f,.87f,6.68f,.4f,.36f,.42f);
                Panel(black,.85f,1.29f,6.59f,.33f,.31f,.06f);
                V Pane(float x,float h)=>new V(s*x,h,d*(6.61f-.157f*(h-1.94f)));
                Face(glass,Pane(.045f,2),Pane(1.05f,2),Pane(1.05f,2.87f),Pane(.045f,2.87f));
                Segment(black,Pane(.25f,2.06f)+V.forward*d*.02f,Pane(.85f,2.45f)+V.forward*d*.02f,.045f,.035f);
                // Rail centre is 850 mm off axis. Inboard flange below the tread.
                for(int i=0;i<20;i++){
                    V Wheel(int k,float x,float r){
                        float a=k*PI/10;
                        return new V(x*s,.39f+r*Cos(a),4.05f*d+r*Sin(a));
                    }
                    Face(steel,Wheel(i,.78f,.39f),Wheel(i,.94f,.39f),Wheel(i+1,.94f,.39f),Wheel(i+1,.78f,.39f));
                    Face(black,Wheel(i,.94f,0),Wheel(i,.94f,.39f),Wheel(i+1,.94f,.39f),Wheel(i,.94f,0));
                    Face(black,Wheel(i,.747f,.419f),Wheel(i,.78f,.419f),Wheel(i+1,.78f,.419f),Wheel(i+1,.747f,.419f));
                }
                Panel(black,1.12f,.4f,4.05f,.24f,.2f,1.98f);
                Panel(steel,1.17f,.27f,4.05f,.23f,.31f,.37f);
            }
            Box(steel,new V(0,3.55f,s*3.93f),1.19f,.13f,.97f);
            Box(trim,new V(0,3.68f,s*3.93f),1.02f,.07f,.8f);
            Box(black,new V(0,3.01f,s*6.49f),.58f,.26f,.13f);
            for(int k=0;k<4;k++)Box(black,new V(0,1.28f+.087f*k,s*6.6f),.93f,.048f,.04f);
            Box(steel,new V(0,.68f,s*6.72f),.32f,.21f,.61f);
            for(int i=-1;i<=1;i++)Box(trim,new V(s*(.87f+i*.21f),3.49f,0),.051f,.048f,10.64f);
        }
        Box(steel,new V(0,3.56f,.3f),1.4f,.24f,2.52f);
        for(int k=0;k<15;k++)Box(black,new V(0,3.8f,-.77f+k*.15f),1.12f,.03f,.081f);
        var coach=Bake("Carmine • rail motor",mat);
        surface=213;
        for(int s=-1;s<=1;s+=2){
            Box(0xffebad,new V(.85f*s,1.34f,6.63f),.21f,.2f,.04f);
            Box(0xff2e20,new V(.85f*s,1.34f,-6.63f),.21f,.2f,.04f);
        }
        Box(cream,new V(0,3.06f,6.57f),.39f,.14f,.06f);
        lamps=Bake("Changing ends",mat,false);
        lamps.SetParent(coach,false);
        surface=255;
        return coach;
    }

    public Transform Launch(Material mat,bool tug){
        int paint=tug?0xe96027:0x10768a;
        float l=tug?1:.82f;
        Shell((0,-.41f,.68f,2.22f,-2.16f,.57f),
              (black,.05f,1.02f,2.63f,-2.44f,.98f),
              (paint,.49f,1.15f,2.96f,-2.53f,1.1f),
              (cream,.59f,1.16f,3.02f,-2.54f,1.11f),
              (black,.68f,1.17f,3.06f,-2.55f,1.13f),
              (teak,.72f,1.11f,3,-2.48f,1.09f));
        for(int i=-5;i<=5;i++)Box(0x865538,new V(i*.174f,.721f,.18f),.016f,.007f,4.32f);
        Shell((0,.73f,.86f,1.62f,-.85f,.23f),
              (cream,1.15f,.84f,1.49f,-.78f,.19f),
              (glass,1.15f+.72f*l,.79f,1.18f,-.61f,.17f),
              (paint,1.19f+.72f*l,.93f,1.36f,-.79f,.17f),
              (tug?cream:paint,1.27f+.72f*l,.85f,1.32f,-.73f,.17f));
        for(int s=-1;s<=1;s+=2){
            Box(cream,new V(.81f*s,1.13f,.32f),.074f,.72f*l,.09f);
            surface=213;
            for(int j=0;j<2;j++)
                Box(0xc28b52,new V(.825f*s,1.15f+.55f*l,j==0?-.1f:.74f),.025f,.093f,.68f);
            surface=255;
            Box(black,new V(.91f*s,.74f,-1.69f),.11f,.22f,.13f);
            Box(cream,new V(.91f*s,.94f,-1.69f),.11f,.06f,.33f);
            for(int j=0;j<3;j++)Box(black,new V(1.16f*s,.27f,-1.39f+j*1.32f),.17f,.48f,.24f);
            surface=213;Box(s==1?0x00ee99:0xff3924,new V(.81f*s,1.23f+.72f*l,.96f),.16f,.14f,.24f);surface=255;
        }
        // Quarter rails follow the actual foredeck. Brass bollard and mooring cleats.
        for(int s=-1;s<=1;s+=2){
            V previous=default;
            for(int j=0;j<=5;j++){
                float a=j*PI*.089f;
                V q=new V(s*Cos(a),1.08f,1.87f+Sin(a));
                if(j>0)Segment(trim,previous,q,.053f,.053f);
                if(j%2==0)Box(trim,q-V.up*.36f,.044f,.36f,.044f);
                previous=q;
            }
        }
        Box(black,new V(0,.73f,2.4f),.17f,.19f,.18f);
        Box(cream,new V(0,.91f,2.4f),.38f,.06f,.18f);
        // Life ring on the aft lid, with four bands of white webbing.
        V Ring(int i)=>new V(.32f*Cos(PI*i/10),tug?2.02f:1.16f,(tug?-.19f:-1.64f)+.32f*Sin(PI*i/10));
        for(int i=0;i<20;i++)Segment(i%5==1?cream:0xf9441b,Ring(i),Ring(i+1),.14f,.108f);
        if(tug){
            Box(wine,new V(0,.73f,-1.33f),.52f,1.48f,.58f);
            Box(black,new V(0,2.21f,-1.33f),.59f,.21f,.65f);
            Box(steel,new V(0,1.99f,.49f),.08f,.57f,.08f);
            surface=213;Box(0xffd98f,new V(0,2.54f,.49f),.19f,.17f,.19f);surface=255;
        }else{
            Box(black,new V(0,1.87f,.21f),1.04f,.05f,.97f);
            Box(0x759ca9,new V(0,1.92f,.21f),.96f,.03f,.88f);
            Box(trim,new V(0,1.95f,.21f),.05f,.03f,.9f);
            Box(cream,new V(0,.74f,-1.67f),1.45f,.34f,.78f);
            Box(red,new V(0,1.08f,-1.67f),1.36f,.06f,.74f);
        }
        var hull=Bake(tug?"Ember • harbour tug":"Teal • launch",mat);
        hull.localScale=V.one*l;
        return hull;
    }
}
