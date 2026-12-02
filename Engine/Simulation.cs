using System;
using System.Collections.Generic;
using System.Linq;
namespace LifeSim.Engine;

public readonly record struct Position(double X, double Y, double Z)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}
public sealed record Entity(Guid Id, string Asset, Position Position);
public sealed class Simulation
{
    private readonly Dictionary<Guid, Entity> entities = new();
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
        if (entity.Id == Guid.Empty || string.IsNullOrWhiteSpace(entity.Asset) || !entity.Position.IsFinite)
            throw new ArgumentException("Invalid entity.");
        entities.Add(entity.Id, entity);
    }
    public void Move(Guid id, Position position)
    {
        if (!position.IsFinite) throw new ArgumentException("Invalid position.");
        entities[id] = entities[id] with { Position = position };
    }
    public bool Remove(Guid id) => entities.Remove(id);
    internal void Advance() => Tick = checked(Tick + 1);
}
