using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
namespace LifeSim.Engine;

// Reference rasterizer. Clip in homogeneous coordinates before dividing by W.
public sealed class SoftwareRenderer : IRenderBackend
{
    private readonly record struct ClipVertex(Vector4 Point, Vector2 UV, Vector3 Normal)
    {
        public static ClipVertex Lerp(ClipVertex a, ClipVertex b, float t) =>
            new(Vector4.Lerp(a.Point,b.Point,t),Vector2.Lerp(a.UV,b.UV,t),Vector3.Lerp(a.Normal,b.Normal,t));
    }
    private readonly TextureCatalog textures;
    private readonly byte[] pixels;
    private readonly float[] depth;
    public int Width { get; }
    public int Height { get; }
    public Camera Camera { get; set; }
    public SoftwareRenderer(int width, int height, Camera camera, TextureCatalog? textures = null)
    {
        if (width <= 0 || height <= 0 || width > 4096 || height > 4096)
            throw new ArgumentOutOfRangeException();
        Width = width; Height = height; Camera = camera;
        this.textures = textures ?? new TextureCatalog();
        pixels = new byte[checked(width * height * 3)];
        depth = new float[width * height];
    }
    public void Draw(RenderFrame frame)
    {
        Array.Clear(pixels);
        Array.Fill(depth, float.PositiveInfinity);
        var vp = Camera.View() * Camera.Projection((float)Width / Height);
        foreach (var instance in frame.Instances)
        {
            var origin = Camera.Relative(instance.Position);
            var mesh = instance.Visual.Mesh;
            var r = instance.Rotation;
            var rotation = Matrix4x4.CreateFromYawPitchRoll((float)(r.Y % (2*Math.PI)), (float)(r.X % (2*Math.PI)), (float)(r.Z % (2*Math.PI)));
            var material = instance.Visual.Material;
            var texture = material.ColorTexture is null ? null : textures.Get(material.ColorTexture);
            for (int i = 0; i < mesh.Indices.Count; i += 3)
            {
                var polygon = new List<ClipVertex>(3);
                for (int j = 0; j < 3; j++)
                {
                    var vertex = mesh.Vertices[mesh.Indices[i+j]];
                    polygon.Add(new ClipVertex(Vector4.Transform(new Vector4(Vector3.Transform(vertex.Position,rotation)+origin,1),vp),
                        vertex.UV,Vector3.TransformNormal(vertex.Normal,rotation)));
                }
                for (int plane = 0; plane < 6 && polygon.Count > 0; plane++)
                    polygon = Clip(polygon, plane);
                for (int j = 1; j+1 < polygon.Count; j++)
                    Raster(polygon[0], polygon[j], polygon[j+1], material, texture);
            }
        }
    }
    private static float Distance(Vector4 v, int plane) => plane switch
    {
        0 => v.X + v.W, 1 => v.W-v.X, 2 => v.Y+v.W,
        3 => v.W-v.Y, 4 => v.Z, _ => v.W-v.Z
    };
    private static List<ClipVertex> Clip(List<ClipVertex> input, int plane)
    {
        var output = new List<ClipVertex>();
        var a = input[^1]; float da = Distance(a.Point, plane);
        foreach (var b in input)
        {
            float db = Distance(b.Point, plane);
            if ((da >= 0) != (db >= 0))
                output.Add(ClipVertex.Lerp(a,b,da/(da-db)));
            if (db >= 0) output.Add(b);
            a=b; da=db;
        }
        return output;
    }
    private Vector3 Screen(Vector4 v) => new(
        (v.X/v.W*.5f+.5f)*Width, (.5f-v.Y/v.W*.5f)*Height, v.Z/v.W);
    private static float Edge(Vector3 a, Vector3 b, float x, float y) =>
        (b.X-a.X)*(y-a.Y)-(b.Y-a.Y)*(x-a.X);
    private void Raster(ClipVertex va, ClipVertex vb, ClipVertex vc, SurfaceMaterial material, TextureData? texture)
    {
        var ca=va.Point; var cb=vb.Point; var cc=vc.Point;
        if (ca.W <= 0 || cb.W <= 0 || cc.W <= 0) return;
        var a=Screen(ca); var b=Screen(cb); var c=Screen(cc);
        float area=Edge(a,b,c.X,c.Y);
        if (!float.IsFinite(area) || MathF.Abs(area)<1e-6f) return;
        int x0=Math.Max(0,(int)MathF.Floor(MathF.Min(a.X,MathF.Min(b.X,c.X))));
        int x1=Math.Min(Width-1,(int)MathF.Ceiling(MathF.Max(a.X,MathF.Max(b.X,c.X))));
        int y0=Math.Max(0,(int)MathF.Floor(MathF.Min(a.Y,MathF.Min(b.Y,c.Y))));
        int y1=Math.Min(Height-1,(int)MathF.Ceiling(MathF.Max(a.Y,MathF.Max(b.Y,c.Y))));
        for(int y=y0;y<=y1;y++) for(int x=x0;x<=x1;x++)
        {
            float u=Edge(b,c,x+.5f,y+.5f)/area;
            float v=Edge(c,a,x+.5f,y+.5f)/area;
            float w=Edge(a,b,x+.5f,y+.5f)/area;
            if(u<0 || v<0 || w<0) continue;
            float z=u*a.Z+v*b.Z+w*c.Z;
            int p=y*Width+x;
            if(!float.IsFinite(z) || z<0 || z>1 || z>=depth[p]) continue;
            depth[p]=z;
            float ia=u/ca.W, ib=v/cb.W, ic=w/cc.W;
            float sum=ia+ib+ic;
            var uv=(va.UV*ia+vb.UV*ib+vc.UV*ic)/sum;
            var normal=(va.Normal*ia+vb.Normal*ib+vc.Normal*ic)/sum;
            float light=.25f;
            if (normal.LengthSquared()>1e-12f)
                light += .75f*Math.Max(0,Vector3.Dot(Vector3.Normalize(normal),Vector3.Normalize(new Vector3(.3f,.8f,1))));
            var color=texture?.Sample(uv) ?? Vector3.One;
            pixels[p*3]=(byte)Math.Clamp(material.Red*color.X*light,0,255);
            pixels[p*3+1]=(byte)Math.Clamp(material.Green*color.Y*light,0,255);
            pixels[p*3+2]=(byte)Math.Clamp(material.Blue*color.Z*light,0,255);
        }
    }
    public byte[] CopyPixels() => (byte[])pixels.Clone();
    public float DepthAt(int x,int y)
    {
        if(x<0 || x>=Width || y<0 || y>=Height) throw new ArgumentOutOfRangeException();
        return depth[y*Width+x];
    }
    public void WritePpm(string path)
    {
        using var stream=File.Create(path);
        var header=System.Text.Encoding.ASCII.GetBytes($"P6\n{Width} {Height}\n255\n");
        stream.Write(header); stream.Write(pixels);
    }
    public void Dispose() { }
}
