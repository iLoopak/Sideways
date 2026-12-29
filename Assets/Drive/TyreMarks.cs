using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Drive
{
    // One slot per historical flush (up to seven pending strips plus two
    // wheel contacts). Eight consecutive slots share a draw. Replacing a
    // slot removes only its own quads, preserving the 160-flush lifetime.
    const int Flushes=160, Group=8;
    readonly TreadPage[] rubber=new TreadPage[Flushes/Group];
    int cursor,count,gear;

    sealed class TreadPage
    {
        const int Capacity=9*4;
        readonly V[] corners=new V[Capacity*Group];
        readonly Color32[] pressure=new Color32[Capacity*Group];
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        int filled;
        public TreadPage(Material tread){
            var obj=new GameObject("Rubber");
            mesh=new Mesh{name="Tyre strips"};
            mesh.MarkDynamic();
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=tread;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.enabled=false;
            int[] indices=new int[corners.Length/4*6];
            for(int i=0,v=0;i<indices.Length;i+=6,v+=4){
                indices[i]=indices[i+3]=v;indices[i+1]=v+1;
                indices[i+2]=indices[i+4]=v+2;indices[i+5]=v+3;
            }
            mesh.SetVertices(corners);
            mesh.SetColors(pressure);
            mesh.SetTriangles(indices,0,false);
        }
        public void Add(int slot,int strip,byte alpha,V a,V b,V c,V d){
            int k=slot*Capacity+strip*4;
            corners[k]=a;corners[k+1]=b;corners[k+2]=c;corners[k+3]=d;
            var colour=new Color32(255,255,255,alpha);
            for(int j=0;j<4;j++)pressure[k+j]=colour;
        }
        public void Flush(int slot,int size){
            // Collapse unused triangles to a local point. Avoid including
            // world origin in the bounds of a partly populated page.
            int first=slot*Capacity;
            int end=filled==0?corners.Length:first+Capacity;
            for(int k=first+4*size;k<end;k++)corners[k]=corners[first];
            filled=Mathf.Max(filled,slot+1);
            mesh.SetVertices(corners);
            mesh.SetColors(pressure);
            mesh.RecalculateBounds();
            renderer.enabled=true;
        }
        public void Clear(){renderer.enabled=false;filled=0;}
    }

    System.Collections.IEnumerator PrimeTyres(){
        // Use the real mesh layout, blend state, particle streams and MSAA
        // during the opening view. Both draws have zero opacity. No readback.
        var page=rubber[0]=new TreadPage(tread);
        V p=cam.transform.position+cam.transform.forward*2;
        V a=cam.transform.right*.012f,b=cam.transform.up*.012f;
        page.Add(0,0,0,p-a-b,p-a+b,p+a+b,p+a-b);
        page.Flush(0,1);
        mist.Emit(new ParticleSystem.EmitParams{
            position=p,startLifetime=1,startSize=.02f,startColor=Color.clear
        },1);
        yield return new WaitForEndOfFrame();
        page.Clear();
        mist.Clear();
    }
}
