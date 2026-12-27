using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Keep the pristine Blender mesh untouched. Split long panel triangles locally
// so dents and narrow paint transfers can follow broad, originally flat doors.
sealed class Bodywork
{
    readonly MeshFilter filter;
    readonly Mesh source,skin;
    readonly V[] vertices;
    readonly Color32[] colors;
    readonly List<Vector4> marks=new();
    readonly List<V> points=new();
    readonly List<Color32> ink=new();
    readonly List<int> indices=new();
    readonly List<Incidents.Hit> hits=new();
    public Bodywork(Transform body)
    {
        filter=body.GetComponent<MeshFilter>();
        source=filter.sharedMesh;
        vertices=source.vertices;colors=source.colors32;
        skin=new Mesh{name="Pressed panels",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        filter.sharedMesh=skin;
    }
    public void Restore()
    {
        if(filter && filter.sharedMesh==skin)filter.sharedMesh=source;
        else Object.Destroy(source);
        Object.Destroy(skin);
    }
    public void Dent(Incidents.Hit hit)
    {
        // Merge repeated strikes to the same patch.
        int i=hits.FindIndex(h=>(h.local-hit.local).sqrMagnitude<.19f);
        if(i>=0){hit.severity=Clamp01(hits[i].severity+hit.severity);hits[i]=hit;}
        else if(hits.Count<24)hits.Add(hit);
        marks.Clear();points.Clear();ink.Clear();indices.Clear();
        for(int j=0;j<vertices.Length;j+=3)
            Triangle(vertices[j+2],vertices[j+1],vertices[j],colors[j],0);
        skin.Clear();skin.SetVertices(points);skin.SetColors(ink);skin.SetUVs(0,marks);skin.SetTriangles(indices,0);skin.RecalculateNormals();
    }
    void Triangle(V a,V b,V c,Color32 paint,int depth)
    {
        V center=(a+b+c)/3;
        float ab=(b-a).sqrMagnitude,bc=(b-c).sqrMagnitude,ca=(c-a).sqrMagnitude;
        float size=Max(ab,Max(bc,ca));
        bool near=false;
        for(int i=0;i<hits.Count;i++)
            if((hits[i].local-center).magnitude<1.46f+Sqrt(size)){near=true;break;}
        if(near && size>.013f && depth<12)
        {
            if(size==bc){V old=a;a=b;b=c;c=old;}
            else if(size==ca){V old=b;b=a;a=c;c=old;}
            V mid=(a+b)*.5f;
            Triangle(a,mid,c,paint,depth+1);
            Triangle(mid,b,c,paint,depth+1);
            return;
        }
        V u=a,v=b,w=c;
        float closest=2;Incidents.Hit patch=default;
        if(near)for(int i=0;i<hits.Count;i++)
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
                return t*t*((.023f+strength*(.425f+.062f*fold))*-normal+
                    V.up*strength*(.18f+.115f*fold));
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
        marks.Add(Mark(a));marks.Add(Mark(b));marks.Add(Mark(c));
        paint.a=216;
        int n=points.Count;points.Add(u);points.Add(v);points.Add(w);
        indices.Add(n);indices.Add(n+1);indices.Add(n+2);
        ink.Add(paint);ink.Add(paint);ink.Add(paint);
    }
}
