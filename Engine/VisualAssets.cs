using System;
using System.Collections.Generic;
using System.Numerics;
namespace LifeSim.Engine;

public readonly record struct MeshVertex(Vector3 Position, Vector3 Normal, Vector2 UV);
public sealed class MeshData
{
    public IReadOnlyList<MeshVertex> Vertices { get; }
    public IReadOnlyList<int> Indices { get; }
    public MeshData(MeshVertex[] vertices, int[] indices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        ArgumentNullException.ThrowIfNull(indices);
        if (vertices.Length == 0 || indices.Length == 0 || indices.Length % 3 != 0)
            throw new ArgumentException("Expected indexed triangles.");
        foreach (var v in vertices)
            if (!Finite(v.Position) || !Finite(v.Normal) || !float.IsFinite(v.UV.X) || !float.IsFinite(v.UV.Y))
                throw new ArgumentException("Nonfinite vertex.");
        foreach (int index in indices)
            if (index < 0 || index >= vertices.Length) throw new ArgumentException("Invalid vertex index.");
        Vertices = Array.AsReadOnly((MeshVertex[])vertices.Clone());
        Indices = Array.AsReadOnly((int[])indices.Clone());
    }
    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
}
public sealed record SurfaceMaterial(string Key, string? ColorTexture, string? NormalTexture, byte Red = 180, byte Green = 170, byte Blue = 150);
public sealed record VisualAsset(string AssetKey, MeshData Mesh, SurfaceMaterial Material);
public sealed class VisualCatalog
{
    private readonly Dictionary<string, VisualAsset> visuals = new(StringComparer.Ordinal);
    private readonly AssetRegistry assets;
    public VisualCatalog(AssetRegistry assets) => this.assets = assets ?? throw new ArgumentNullException(nameof(assets));
    public void Register(VisualAsset visual)
    {
        ArgumentNullException.ThrowIfNull(visual);
        ArgumentNullException.ThrowIfNull(visual.Mesh);
        ArgumentNullException.ThrowIfNull(visual.Material);
        if (string.IsNullOrWhiteSpace(visual.Material.Key)) throw new ArgumentException("Missing material key.");
        assets.Get(visual.AssetKey);
        visuals.Add(visual.AssetKey, visual);
    }
    public VisualAsset Get(string key) => visuals[key];
}
