using UnityEngine;
using System.Collections.Generic;
using System.IO;
using V = UnityEngine.Vector3;

public partial class MeshBatch
{
    readonly List<V> points = new();
    readonly List<Color32> colors = new();
    readonly List<int> indices = new();
    List<V> imported;
    List<Vector2> atlas;
    public byte surface = 255;
    public static Color32 Ink(int c, byte a = 255)
    {
        Color s = new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, a);
        return QualitySettings.activeColorSpace == ColorSpace.Linear ? s.linear : s;
    }
    void Add(V p, Color32 c)
    {
        points.Add(p);
        colors.Add(c);
    }
    public void Face(int color, V a, V b, V c, V d)
    {
        FaceTint(Ink(color, surface), a, b, c, d);
    }
    protected void FaceTint(Color32 col, V a, V b, V c, V d)
    {
        int i = points.Count;
        Add(a, col);
        Add(b, col);
        Add(c, col);
        Add(d, col);
        indices.Add(i);
        indices.Add(i + 1);
        indices.Add(i + 2);
        indices.Add(i);
        indices.Add(i + 2);
        indices.Add(i + 3);
    }
    public void Box(int c, V p, float w, float h, float l, float angle = 0)
    {
        var rot = Quaternion.Euler(0, angle, 0);
        V x = rot * V.right * w * .5f, z = rot * V.forward * l * .5f, y = V.up * h;
        V a = p - x - z, b = p - x + z, e = p + x + z, d = p + x - z;
        Face(c, a + y, b + y, e + y, d + y);
        Face(c, d, e, b, a);
        Face(c, a, a + y, d + y, d);
        Face(c, b, b + y, a + y, a);
        Face(c, e, e + y, b + y, b);
        Face(c, d, d + y, e + y, e);
    }
    public void Segment(int c, V a, V b, float w, float h = 0)
    {
        V r = V.Cross(V.up, b - a).normalized * w * .5f, y = V.up * h;
        Face(c, a - r + y, b - r + y, b + r + y, a + r + y);
        if (h > 0)
        {
            Face(c, a + r, b + r, b + r + y, a + r + y);
            Face(c, b - r, a - r, a - r + y, b - r + y);
            Face(c, a - r, a - r + y, a + r + y, a + r);
            Face(c, b + r, b + r + y, b - r + y, b - r);
        }
    }
    public void Load(string asset, V offset, int civilian=0,int racing=0,bool plain=false,int dye=0)
    {
        using var file = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(asset).bytes));
        uint magic=file.ReadUInt32();
        bool mapped=magic==0x32315653; // SV12, normals + normalized 16-bit UVs
        if(mapped)atlas??=new List<Vector2>();
        bool pressed=mapped||magic==0x39565753; // SWV9
        if(pressed) imported??=new List<V>();
        else file.BaseStream.Position=0;
        while (file.BaseStream.Position < file.BaseStream.Length)
        {
            int id = file.ReadInt32();
            byte finish=surface;
            if(pressed)
            {
                finish=(byte)((uint)id>>24);
                id&=0xffffff;
                if(dye!=0 && finish==215 && (id==0xf43321||id==0x04cbb7||id==0xffb514||id==0x2257ba||id==0xc0ec28))id=dye;
                if(finish>=220)
                {
                    if(civilian!=0||plain&&!mapped){file.BaseStream.Position+=48;continue;}
                    finish-=10;
                }
                if(racing!=0 && (id==0xffb514 || id==0x04cbb7))id=racing;
                if(civilian!=0 && (id==0xffb514 || id==0x2257ba))id=civilian;
            }
            // The authored garden houses use this swatch for recessed glazing.
            if(!pressed && surface==110 && id==0x24465c)finish=206;
            var col=Ink(id,finish);
            for (int i = 0; i < 3; i++)
            {
                indices.Add(points.Count + 2 - 2 * i);
                Add(offset + new V(file.ReadSingle(), file.ReadSingle(), file.ReadSingle()), col);
                if(pressed)
                {
                    while(imported.Count<points.Count-1)imported.Add(V.zero);
                    imported.Add(new V(file.ReadSByte(),file.ReadSByte(),file.ReadSByte()).normalized);
                    bool skin=file.ReadByte()!=0;
                    if(mapped){
                        var uv=new Vector2(file.ReadUInt16(),file.ReadUInt16())/65535f;
                        atlas.Add(skin?uv:Vector2.left);
                    }
                    else atlas?.Add(Vector2.left);
                }
            }
        }
    }
    public Transform Bake(string name, Material mat, bool shadows = true)
    {
        var obj = new GameObject(name);
        Mesh m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        m.SetVertices(points);
        m.SetTriangles(indices, 0);
        m.SetColors(colors);
        if(atlas!=null){m.SetUVs(1,atlas);atlas=null;}
        if(imported==null)m.RecalculateNormals();
        else
        {
            if(imported.Count!=points.Count || imported.Contains(V.zero))
            {
                m.RecalculateNormals();
                var fallback=m.normals;
                for(int i=0;i<points.Count;i++)
                    if(i>=imported.Count)imported.Add(fallback[i]);
                    else if(imported[i]==V.zero)imported[i]=fallback[i];
            }
            m.SetNormals(imported);
            imported.Clear();
        }
        obj.AddComponent<MeshFilter>().sharedMesh = m;
        var r = obj.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        if (!shadows)
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        points.Clear();
        colors.Clear();
        indices.Clear();
        return obj.transform;
    }
}
