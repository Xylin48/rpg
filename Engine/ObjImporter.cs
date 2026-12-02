using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
namespace LifeSim.Engine;

public static class ObjImporter
{
    private static float Number(string s) => float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
    private static int Index(string s,int count)
    {
        int i=int.Parse(s,CultureInfo.InvariantCulture);
        int resolved=i>0?i-1:i<0?count+i:-1;
        if(resolved<0 || resolved>=count) throw new FormatException("OBJ index out of range.");
        return resolved;
    }
    public static MeshData Read(TextReader reader)
    {
        var positions=new List<Vector3>();
        var normals=new List<Vector3>();
        var uv=new List<Vector2>();
        var vertices=new List<MeshVertex>();
        var indices=new List<int>();
        string? line;
        while((line=reader.ReadLine())!=null)
        {
            var parts=line.Split('#')[0].Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries);
            if(parts.Length==0) continue;
            switch(parts[0])
            {
                case "v": positions.Add(new Vector3(Number(parts[1]),Number(parts[2]),Number(parts[3]))); break;
                case "vn": normals.Add(new Vector3(Number(parts[1]),Number(parts[2]),Number(parts[3]))); break;
                case "vt": uv.Add(new Vector2(Number(parts[1]),1-Number(parts[2]))); break;
                case "f":
                    if(parts.Length<4) throw new FormatException("Face needs at least three vertices.");
                    var face=new List<(Vector3 P,Vector2 UV,Vector3? N)>();
                    for(int i=1;i<parts.Length;i++)
                    {
                        var token=parts[i].Split('/');
                        if(token.Length>3) throw new FormatException("Invalid face reference.");
                        face.Add((positions[Index(token[0],positions.Count)],
                            token.Length>1 && token[1].Length>0?uv[Index(token[1],uv.Count)]:Vector2.Zero,
                            token.Length>2 && token[2].Length>0?normals[Index(token[2],normals.Count)]:null));
                    }
                    // Fan triangulation supports convex faces; triangulate concave meshes before export.
                    for(int i=1;i+1<face.Count;i++)
                    {
                        var a=face[0]; var b=face[i]; var c=face[i+1];
                        var cross=Vector3.Cross(b.P-a.P,c.P-a.P);
                        if(!float.IsFinite(cross.LengthSquared()) || cross.LengthSquared()<=1e-20f)
                            throw new FormatException("Degenerate face.");
                        var normal=Vector3.Normalize(cross);
                        foreach(var v in new[]{a,b,c})
                        {
                            indices.Add(vertices.Count);
                            vertices.Add(new MeshVertex(v.P,v.N??normal,v.UV));
                        }
                    }
                    break;
            }
        }
        return new MeshData(vertices.ToArray(),indices.ToArray());
    }
}
