using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class MeshBatch
{
    // Keep the original buffers, draw order and tree RNG. Record only the
    // triangles that occupy the new right-of-way while building the ridge.
    protected int Cursor=>indices.Count;
    readonly List<(int first,int end)> omit=new();
    protected void ClassicOnly(int first){if(indices.Count>first)omit.Add((first,indices.Count));}
    sealed class Insert {
        public MeshFilter filter;
        public Mesh classic,stage;
        public (int first,int end)[] ranges;
        public bool grade;
        public void Set(bool racing){
            if(!racing){filter.sharedMesh=classic;return;}
            if(!stage){
                stage=Object.Instantiate(classic);
                if(grade){
                    var v=stage.vertices;
                    for(int i=0;i<v.Length;i++){
                        if(v[i].z<556||v[i].z>648||v[i].x<27||v[i].x>72)continue;
                        float t=Clamp01(Min((v[i].x-27)/7,(72-v[i].x)/6));
                        t*=Clamp01(Min((v[i].z-556)/10,(648-v[i].z)/10));
                        float channel=v[i].z>=Spur.Foot&&v[i].z<=Spur.Nose&&v[i].x>=44&&v[i].x<=56?2.45f:0;
                        v[i].y=Lerp(v[i].y,Valley.Height(v[i].z)-.09f-channel,t);
                    }
                    stage.vertices=v;stage.RecalculateNormals();
                }else{
                    var tris=new List<int>(stage.triangles);
                    for(int i=ranges.Length-1;i>=0;i--)
                        tris.RemoveRange(ranges[i].first,ranges[i].end-ranges[i].first);
                    stage.SetTriangles(tris,0);
                }
            }
            filter.sharedMesh=stage;
        }
    }
    readonly List<Insert> variants=new();
    protected void RidgeBatch(string name,Material mat,bool meadow=false){
        var t=Bake(name,mat,!meadow);
        if(omit.Count==0&&!meadow)return;
        var filter=t.GetComponent<MeshFilter>();
        if(meadow&&(filter.sharedMesh.bounds.max.z<556||filter.sharedMesh.bounds.min.z>648))return;
        variants.Add(new Insert{filter=filter,classic=filter.sharedMesh,ranges=omit.ToArray(),grade=meadow});
        omit.Clear();
    }
    public void StageMeshes(bool active){foreach(var v in variants)v.Set(active);}
}

public partial class Valley
{
    Texture2D normalShade,linkShade;
    public void ShowSpur(bool enable){
        StageMeshes(enable);
        if(!normalShade)normalShade=Shader.GetGlobalTexture("_RidgeShade") as Texture2D;
        if(enable&&!linkShade){
            var mask=(byte[])ridgeShade.Clone();
            // The original atlas has shadows from trees hidden for the event.
            // Replace those contact areas only, under the new walls and piers.
            for(int j=670;j<=864;j++){
                float z=220+j*.5f;
                int station=Clamp(RoundToInt(z),Spur.End,Spur.Start);
                float left=Spur.Outer(station).x;
                float right=Spur.Lip(station).x;
                for(int i=296;i<406;i++){
                    float x=i*.5f-128;
                    if(x>right+2)continue;
                    float t=Clamp01(Min((z-556)/7,(649-z)/7))*Clamp01((x-left+17)/5);
                    float shade=.42f*Pow(Clamp01(1-Abs(x-left)/1.7f),2);
                    if(z>Spur.Tail&&z<Spur.Nose){
                        shade=Max(shade,.48f*Pow(Clamp01(1-Abs(x-left-Spur.Width)/2.3f),2));
                        if(z>590&&z<614)shade=Max(shade,.6f*Clamp01(1-Max(0,Abs(x-58.25f)-2.15f)/1.25f));
                    }
                    int k=j*512+i;
                    mask[k]=(byte)Lerp(mask[k],255*shade,t);
                }
            }
            linkShade=new Texture2D(512,1536,TextureFormat.R8,false,true){wrapMode=TextureWrapMode.Clamp};
            linkShade.SetPixelData(mask,0);linkShade.Apply(false,true);
        }
        Shader.SetGlobalTexture("_RidgeShade",enable?linkShade:normalShade);
    }
}
