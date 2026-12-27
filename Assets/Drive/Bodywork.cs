using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using System.Threading.Tasks;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Keep the pristine Blender mesh untouched. Split long panel triangles locally
// so dents and narrow paint transfers can follow broad, originally flat doors.
sealed class Bodywork
{
    readonly MeshFilter filter;
    readonly Mesh source,skin;
    readonly V[] vertices,normals;
    readonly Color32[] colors;
    readonly Vector2[] uv;
    readonly List<Vector2> mapped=new();
    // One interleaved upload. Adding individual channels to a live Mesh
    // repeatedly reallocates the stream and copies existing attributes.
    struct Vertex
    {
        public V point,normal;
        public Color32 paint;
        public Vector4 mark;
    }
    static readonly VertexAttributeDescriptor[] layout={
        new(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
        new(VertexAttribute.Normal,VertexAttributeFormat.Float32,3),
        new(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4),
        new(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,4)
    };
    static readonly VertexAttributeDescriptor[] mappedLayout={
        layout[0],layout[1],layout[2],layout[3],
        new(VertexAttribute.TexCoord1,VertexAttributeFormat.Float32,2,1)
    };
    readonly List<Vertex> output=new();
    readonly List<int> indices=new();
    readonly List<Incidents.Hit> pending=new(24);
    Incidents.Hit[] hits;
    Task work;
    bool dirty;
    // The worker owns the output buffers until its task completes. Each shell
    // has its own job so a repair can discard it without waiting for the CPU.
    public bool Busy=>work!=null;
    // Render the same vertex format from traffic entry, so the first impact
    // doesn't require a new Metal pipeline. Only the player's runtime copy.
    public static void Prepare(Transform body)
    {
        Mesh mesh=body.GetComponent<MeshFilter>().sharedMesh;
        if(!mesh.HasVertexAttribute(VertexAttribute.TexCoord0))
            mesh.SetUVs(0,new Vector4[mesh.vertexCount]);
    }
    public Bodywork(Transform body)
    {
        filter=body.GetComponent<MeshFilter>();
        source=filter.sharedMesh;
        normals=source.normals;vertices=source.vertices;colors=source.colors32;
        if(source.HasVertexAttribute(VertexAttribute.TexCoord1))uv=source.uv2;
        skin=new Mesh{name="Pressed panels",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        skin.MarkDynamic();
    }
    public void Restore()
    {
        if(filter && filter.sharedMesh==skin)filter.sharedMesh=source;
        else if(filter && filter.sharedMesh!=source)Object.Destroy(source);
        Object.Destroy(skin);
    }
    public void Dent(Incidents.Hit hit)
    {
        // Merge repeated strikes to the same patch.
        int i=pending.FindIndex(h=>(h.local-hit.local).sqrMagnitude<.19f);
        if(i>=0){hit.severity=Clamp01(pending[i].severity+hit.severity);pending[i]=hit;}
        else if(pending.Count<24)pending.Add(hit);
        dirty=true;
        if(!Busy)Schedule();
    }
    void Schedule()
    {
        dirty=false;
        hits=pending.ToArray();
        work=Task.Run(Build);
    }
    // Called only on the main thread. Keep rendering the last complete mesh.
    public void Publish()
    {
        if(work==null || !work.IsCompleted)return;
        work.GetAwaiter().GetResult();
        work=null;
        int n=output.Count;
        const MeshUpdateFlags flags=MeshUpdateFlags.DontRecalculateBounds|MeshUpdateFlags.DontValidateIndices;
        skin.SetVertexBufferParams(n,uv==null?layout:mappedLayout);
        if(uv!=null)skin.SetVertexBufferData(mapped,0,0,n,1,flags);
        skin.SetVertexBufferData(output,0,0,n,0,flags);
        skin.SetIndexBufferParams(n,IndexFormat.UInt32);
        skin.SetIndexBufferData(indices,0,0,n,flags);
        skin.subMeshCount=1;
        skin.SetSubMesh(0,new SubMeshDescriptor(0,n){vertexCount=n,bounds=source.bounds},flags);
        skin.bounds=source.bounds;
        filter.sharedMesh=skin;
        if(dirty)Schedule();
    }
    void Build()
    {
        if(output.Capacity==0)output.Capacity=System.Math.Max(32768,vertices.Length*2);
        output.Clear();mapped.Clear();
        for(int j=0;j<vertices.Length;j+=3)
            Triangle(vertices[j+2],vertices[j+1],vertices[j],normals[j+2],normals[j+1],normals[j],colors[j],0,UV(j+2),UV(j+1),UV(j));
        if(indices.Capacity<output.Count)indices.Capacity=output.Capacity;
        for(int i=indices.Count;i<output.Count;i++)indices.Add(i);
    }
    Vector2 UV(int j)=>uv==null?default:uv[j];
    void Triangle(V a,V b,V c,V na,V nb,V nc,Color32 paint,int depth,Vector2 ua,Vector2 ub,Vector2 uc)
    {
        V center=(a+b+c)/3;
        float ab=(b-a).sqrMagnitude,bc=(b-c).sqrMagnitude,ca=(c-a).sqrMagnitude;
        float size=Max(ab,Max(bc,ca));
        bool near=false;
        float spacing=.046f;
        for(int i=0;i<hits.Length;i++)
        {
            float severity=hits[i].severity;
            if((hits[i].local-center).magnitude>1.06f+.44f*severity+Sqrt(size))continue;
            near=true;
            if(severity>.1f){spacing=.013f;break;}
        }
        if(near && size>spacing && depth<12)
        {
            if(size==bc){V old=a;a=b;b=c;c=old;(na,nb,nc)=(nb,nc,na);(ua,ub,uc)=(ub,uc,ua);}
            else if(size==ca){V old=b;b=a;a=c;c=old;(na,nb,nc)=(nc,na,nb);(ua,ub,uc)=(uc,ua,ub);}
            V mid=(a+b)*.5f;
            V nm=(na+nb).normalized;
            Triangle(a,mid,c,na,nm,nc,paint,depth+1,ua,(ua+ub)*.5f,uc);
            Triangle(mid,b,c,nm,nb,nc,paint,depth+1,(ua+ub)*.5f,ub,uc);
            return;
        }
        V u=a,v=b,w=c;
        float closest=2;Incidents.Hit patch=default;
        if(near)for(int i=0;i<hits.Length;i++)
        {
            var h=hits[i];V q=center-h.local;
            bool end=h.region=="Front"||h.region=="Rear";
            if(q.sqrMagnitude<closest){closest=q.sqrMagnitude;patch=h;}
            float strength=h.severity;
            float zone=1-SmoothStep(0,1,q.magnitude/(.93f+.54f*strength));
            if(zone<=0)continue;
            V normal=end?V.forward*Sign(h.local.z):V.right*Sign(h.local.x);
            V Bend(V p)
            {
                V d=p-h.local;
                float t=1-Clamp01(d.magnitude/(1.05f+.44f*strength));
                float fold=Sin(d.y*22+5*(d.x+d.z));
                return t*t*((.023f+strength*(.341f+.039f*fold))*-normal+
                    V.up*strength*(.145f+.069f*fold));
            }
            u+=Bend(a);v+=Bend(b);w+=Bend(c);
        }
        // Panel coordinates before compression keep scratches attached to the metal.
        Vector4 Mark(V p)
        {
            if(closest>=2)return Vector4.zero;
            V d=p-patch.local;
            bool end=patch.region=="Front"||patch.region=="Rear";
            return new Vector4(end?d.x:d.z,d.y,end?d.z:d.x,1+patch.severity);
        }
        paint.a+=24;
        V face=V.Cross(v-u,w-u).normalized;
        void Emit(V p,V bent,V n)
        {
            float weight=Clamp01((p-bent).sqrMagnitude*120);
            output.Add(new Vertex{point=bent,normal=V.Lerp(n,face,weight).normalized,paint=paint,mark=Mark(p)});
        }
        if(uv!=null){mapped.Add(ua);mapped.Add(ub);mapped.Add(uc);}
        Emit(a,u,na);Emit(b,v,nb);Emit(c,w,nc);
    }
}
