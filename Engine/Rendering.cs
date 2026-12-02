using System;
using System.Collections.Generic;
namespace LifeSim.Engine;

public sealed record RenderInstance(Guid EntityId, Position Position, VisualAsset Visual, Position Rotation = default);
public sealed record RenderFrame(Guid WorldId, long Tick, IReadOnlyList<RenderInstance> Instances);
public interface IRenderBackend : IDisposable
{
    void Draw(RenderFrame frame);
}
public sealed class RenderScene
{
    private readonly VisualCatalog visuals;
    public RenderScene(VisualCatalog visuals) => this.visuals = visuals ?? throw new ArgumentNullException(nameof(visuals));
    public RenderFrame Capture(Simulation world)
    {
        var instances = new List<RenderInstance>();
        foreach (var entity in world.Entities)
            instances.Add(new RenderInstance(entity.Id, entity.Position, visuals.Get(entity.Asset), entity.Rotation));
        return new RenderFrame(world.WorldId, world.Tick, instances.AsReadOnly());
    }
}
