using System;
using System.Collections.Generic;
namespace LifeSim.Engine;

public sealed record AssetDefinition(string Key, Position Dimensions, double Mass);
public sealed class AssetRegistry
{
    private readonly Dictionary<string, AssetDefinition> definitions = new(StringComparer.Ordinal);
    public void Register(AssetDefinition asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (string.IsNullOrWhiteSpace(asset.Key) || !asset.Dimensions.IsFinite ||
            asset.Dimensions.X <= 0 || asset.Dimensions.Y <= 0 || asset.Dimensions.Z <= 0 ||
            !double.IsFinite(asset.Mass) || asset.Mass < 0)
            throw new ArgumentException("Invalid asset definition.");
        definitions.Add(asset.Key, asset);
    }
    public AssetDefinition Get(string key) => definitions[key];
    public bool Contains(string key) => definitions.ContainsKey(key);
    public void Validate(Simulation world)
    {
        foreach (var entity in world.Entities) Get(entity.Asset);
    }
}
