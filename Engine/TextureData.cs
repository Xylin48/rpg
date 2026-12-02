using System;
using System.Collections.Generic;
using System.Numerics;
namespace LifeSim.Engine;

public sealed class TextureData
{
    private readonly byte[] pixels;
    public int Width { get; }
    public int Height { get; }
    public TextureData(int width, int height, byte[] rgb)
    {
        if (width <= 0 || height <= 0 || rgb.Length != checked(width * height * 3))
            throw new ArgumentException("Invalid RGB texture.");
        Width = width; Height = height; pixels = (byte[])rgb.Clone();
    }
    public Vector3 Sample(Vector2 uv)
    {
        if (!float.IsFinite(uv.X) || !float.IsFinite(uv.Y)) throw new ArgumentException("Invalid UV.");
        int x = Math.Min(Width-1, (int)((uv.X-MathF.Floor(uv.X))*Width));
        int y = Math.Min(Height-1, (int)((uv.Y-MathF.Floor(uv.Y))*Height));
        int p = (y*Width+x)*3;
        return new Vector3(pixels[p],pixels[p+1],pixels[p+2])/255f;
    }
}
public sealed class TextureCatalog
{
    private readonly Dictionary<string,TextureData> textures = new(StringComparer.Ordinal);
    public void Register(string key, TextureData texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Missing texture key.");
        textures.Add(key,texture);
    }
    public TextureData Get(string key) => textures[key];
}
