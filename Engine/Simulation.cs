using System;
using System.Collections.Generic;
using System.Linq;
namespace LifeSim.Engine;

public readonly record struct Position(double X, double Y, double Z)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}
public sealed record Entity(Guid Id, string Asset, Position Position)
{
    public Position Rotation { get; init; }
}
public sealed class Simulation
{
    private readonly Dictionary<Guid, Entity> entities = new();
    private readonly SpatialIndex spatial = new();
    public Guid WorldId { get; }
    public long Tick { get; private set; }
    public Simulation(Guid worldId, long tick = 0)
    {
        if (worldId == Guid.Empty || tick < 0) throw new ArgumentException("Invalid world identity or clock.");
        WorldId = worldId; Tick = tick;
    }
    public IReadOnlyList<Entity> Entities => entities.Values.OrderBy(e => e.Id).ToArray();
    public void Add(Entity entity)
    {
        if (entity.Id == Guid.Empty || string.IsNullOrWhiteSpace(entity.Asset) || !entity.Position.IsFinite || !entity.Rotation.IsFinite)
            throw new ArgumentException("Invalid entity.");
        SpatialIndex.Validate(entity.Position);
        entities.Add(entity.Id, entity);
        spatial.Add(entity);
    }
    public void Move(Guid id, Position position)
    {
        if (!position.IsFinite) throw new ArgumentException("Invalid position.");
        SpatialIndex.Validate(position);
        var old = entities[id];
        var next = old with { Position = position };
        spatial.Move(old, next);
        entities[id] = next;
    }
    public void Rotate(Guid id, Position radians)
    {
        if (!radians.IsFinite) throw new ArgumentException("Invalid rotation.");
        entities[id] = entities[id] with { Rotation = radians };
    }
    public bool Remove(Guid id)
    {
        if (!entities.TryGetValue(id, out var entity)) return false;
        spatial.Remove(entity); return entities.Remove(id);
    }
    public IReadOnlyList<Entity> Query(Position min, Position max)
    {
        if (!min.IsFinite || !max.IsFinite || min.X > max.X || min.Y > max.Y || min.Z > max.Z)
            throw new ArgumentException("Invalid query bounds.");
        return spatial.Candidates(min, max).Select(id => entities[id]).Where(e =>
            e.Position.X >= min.X && e.Position.X <= max.X &&
            e.Position.Y >= min.Y && e.Position.Y <= max.Y &&
            e.Position.Z >= min.Z && e.Position.Z <= max.Z).OrderBy(e => e.Id).ToArray();
    }
    internal void Advance() => Tick = checked(Tick + 1);
}
