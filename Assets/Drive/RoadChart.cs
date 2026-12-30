using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Valley
{
    // One cartographic sample per metre. Sample the live roads, including
    // both bridge decks, then punch out the fixed factory obstacles.
    internal Texture2D Chart(out RoadGuide guide){
        const int W=RoadChart.Width,H=RoadChart.Height;
        var pixels=new Color32[W*H];
        Color32 land=new(12,21,24,255),field=new(15,35,30,255),pit=new(42,29,21,255);
        Color32 road=new(131,156,149,255),water=new(6,84,126,255);
        int At(int x,int z)=>x-RoadChart.Left+(z-RoadChart.Bottom)*W;
        for(int j=0;j<H;j++){
            int z=RoadChart.Bottom+j;
            for(int i=0;i<W;i++){
                int x=RoadChart.Left+i;
                float high=Land(x,z);
                Color32 c=Color32.Lerp(land,field,Clamp01(high/35));
                if(z>440)c=Color32.Lerp(c,pit,Clamp01(1-Vector2.Distance(new Vector2(x,z),new Vector2(-68,651))/150)*.8f);
                if(z>=-57&&z< -41 || z>=52&&z<104&&Abs(x-Beck(z))<4.65f)c=water;
                else if(z>30&&high%5<.13f)c=Color32.Lerp(c,road,.092f);
                if(x%50==0||z%50==0)c=Color32.Lerp(c,road,.062f);
                pixels[j*W+i]=c;
            }
        }
        Color32 bridge=new(255,215,155,255);
        void Surface(int x,int z){
            if(!Paved(new V(x+.5f,0,z+.5f)))return;
            pixels[At(x,z)]=z>=-57&&z< -41?bridge:road;
        }
        for(int x=-255;x<562;x++){
            int first=x< -81?-31:x<81?-40:-160;
            for(int z=first;z<28;z++)Surface(x,z);
        }
        for(int z=28;z<=Ridge.Top+Ridge.Radius+6;z++)
            for(int x=-136;x<136;x++)Surface(x,z);
        foreach(var wall in walls){
            int x0=Max(RoadChart.Left,FloorToInt(wall.min.x)),x1=Min(RoadChart.Left+W,CeilToInt(wall.max.x));
            for(int z=Max(RoadChart.Bottom,FloorToInt(wall.min.z));z<Min(RoadChart.Bottom+H,CeilToInt(wall.max.z));z++)
                for(int x=x0;x<x1;x++)pixels[At(x,z)]=new Color32(34,48,48,255);
        }
        guide=new RoadGuide(pixels,road,bridge);
        void RailLine(int x,int z,int dx,int dz,int n){
            for(int i=0;i<n;i++){
                var c=i%6<3?new Color32(198,166,126,255):new Color32(72,59,53,255);
                for(int j=-1;j<=1;j++)pixels[At(x+dx*i+dz*j,z+dz*i+dx*j)]=c;
            }
        }
        RailLine(-340,-60,1,0,432);RailLine(-340,-35,1,0,190);RailLine(-252,41,1,0,159);
        RailLine(364,-212,0,1,256);
        var tex=new Texture2D(W,H,TextureFormat.RGBA32,true){name="Svit road survey",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
    }
}

static class RoadChart
{
    public const int Width=1024,Height=1200,Left=-384,Bottom=-216;
    public static Rect Crop(Vector2 center,float scale,Rect area){
        float w=area.width/scale/Width,h=area.height/scale/Height;
        return new Rect((center.x-Left)/Width-w*.5f,(center.y-Bottom)/Height-h*.5f,w,h);
    }
    public static Vector2 Point(V p)=>new(p.x,p.z);
    public static Vector2 Plot(Vector2 p,Vector2 center,float scale,Rect area)
        =>area.center+new Vector2(p.x-center.x,center.y-p.y)*scale;
}

// A pin builds one reverse flood of the survey. At driving speed we only
// read the next 65 cells. Leaving the suggested street needs no reroute.
// Never feed this approximate walking grid into steering or gate checks.
sealed class RoadGuide
{
    const int W=RoadChart.Width;
    // 0 off road, 1 unvisited, 2 destination, 3..10 predecessor directions.
    readonly byte[] flow=new byte[W*RoadChart.Height];
    readonly int[] offsets={1,-1,W,-W,W+1,W-1,-W+1,-W-1};
    readonly int[] queue;
    int count;

    public RoadGuide(Color32[] pixels,Color32 asphalt,Color32 deck){
        int n=0;
        for(int i=0;i<flow.Length;i++){
            var c=pixels[i];
            if(!(c.r==asphalt.r&&c.g==asphalt.g&&c.b==asphalt.b)&&
               !(c.r==deck.r&&c.g==deck.g&&c.b==deck.b))continue;
            flow[i]=1;
            n++;
        }
        queue=new int[n];
    }
    public int Closest(V p){
        int x=FloorToInt(p.x)-RoadChart.Left,z=FloorToInt(p.z)-RoadChart.Bottom;
        if(x<8||x>=W-8||z<8||z>=RoadChart.Height-8)return -1;
        int cell=x+z*W;
        if(flow[cell]>1)return cell;
        int best=-1,dist=65;
        for(int j=-7;j<=7;j++)for(int i=-7;i<=7;i++){
            int q=cell+i+j*W,d=i*i+j*j;
            if(d<dist&&flow[q]>1){best=q;dist=d;}
        }
        return best;
    }
    public Vector2 Position(int cell)=>new(cell%W+.5f+RoadChart.Left,cell/W+.5f+RoadChart.Bottom);
    public int Next(int cell)=>cell<0||flow[cell]<3?-1:cell-offsets[flow[cell]-3];
    public void Pin(V destination){
        while(count>0)flow[queue[--count]]=1;
        int first=FloorToInt(destination.x)-RoadChart.Left+(FloorToInt(destination.z)-RoadChart.Bottom)*W;
        if(flow[first]==0)return;
        flow[first]=2;
        queue[count++]=first;
        for(int i=0;i<count;i++){
            int cell=queue[i];
            for(int j=0;j<8;j++){
                int next=cell+offsets[j];
                if(flow[next]!=1)continue;
                if(j>=4&&(flow[cell+offsets[j%2]]==0||flow[cell+offsets[j<6?2:3]]==0))continue;
                flow[next]=(byte)(3+j);
                queue[count++]=next;
            }
        }
    }
}
