using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Cosmetic distance to the nearest physical verge. World-oriented texels
// keep wear continuous across meshes, junctions and the bending approaches.
// Two 2048 x 512 strips, 50 cm/texel. Zero beyond the first 5 metres.
public partial class Valley
{
    void RoadSurface(){
        const int W=2048,H=1024;
        byte[] field=new byte[W*H];
        void Raster(V a,V b,bool north){
            Vector2 Texel(V p)=>north?new Vector2(2*p.z,2*(p.x+128)):new Vector2(2*(p.x+344),512+2*(p.z+186));
            Vector2 l=Texel(a),r=Texel(b),delta=r-l;
            float norm=1/Max(.00001f,delta.sqrMagnitude);
            int i0=Max(0,FloorToInt(Min(l.x,r.x)-10)),i1=Min(W-1,CeilToInt(Max(l.x,r.x)+10));
            int j0=Max(north?0:512,FloorToInt(Min(l.y,r.y)-10)),j1=Min(north?511:1023,CeilToInt(Max(l.y,r.y)+10));
            for(int j=j0;j<=j1;j++)for(int i=i0;i<=i1;i++){
                Vector2 v=new Vector2(i+.5f,j+.5f)-l;
                float t=Clamp01(Vector2.Dot(v,delta)*norm);
                float d=(v-delta*t).sqrMagnitude;
                if(d>=100)continue;
                int k=j*W+i;
                field[k]=(byte)Max(field[k],RoundToInt(255-25.5f*Sqrt(d)));
            }
        }
        void Edge(V a,V b){
            if(Max(a.z,b.z)>30)Raster(a,b,true);
            if(Min(a.z,b.z)<57)Raster(a,b,false);
        }
        void Line(int first,int end,System.Func<int,V> sample){
            V a=sample(first);
            for(int i=first+1;i<=end;i++){
                V b=sample(i);
                Edge(a,b);a=b;
            }
        }
        foreach(int s in new[]{-1,1}){
            Line(27,220,z=>new V(EdgeOrigin(z,s)+s*5.4f,0,z));
            Line(220,Estate.Crown,z=>new V(Estate.Edge(s,z,false),0,z));
            Line(283,Estate.Crown,z=>new V(Estate.Edge(s,z,true),0,z));
            for(int i=0;i<80;i++)if(s<0||!Ridge.Open(i)){
                float radius=Estate.Radius+s*Estate.Width;
                Edge(Estate.Arc(i,radius),Estate.Arc(i+1,radius));
            }
            foreach(int t in new[]{-1,1}){
                Edge(Ridge.Mouth(s,t),Ridge.Edge(s,Ridge.Base,t));
                Line(Ridge.Base,Ridge.Top,z=>Ridge.Edge(s,z,t));
            }
            Line(0,160,i=>Ridge.Crest(i,s));
            Line(0,Freight.axis.Count-1,i=>Freight.At(i,s*7));
        }
        Edge(new V(-81,0,-39.5f),new V(81,0,-39.5f));
        for(int i=-81;i<81;i++)if(Abs(i+.5f)>6&&Abs(Abs(i+.5f)-57)>6)
            Edge(new V(i,0,-29.5f),new V(i+1,0,-29.5f));
        foreach(var q in Quays.surface){
            if(q.left)Edge(q.a,q.b);
            if(q.right)Edge(q.d,q.c);
        }
        var texture=new Texture2D(W,H,TextureFormat.R8,false,true){
            wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,name="Verge distances"
        };
        texture.SetPixelData(field,0);
        texture.Apply(false,true);
        Shader.SetGlobalTexture("_RoadMargin",texture);
    }
}
