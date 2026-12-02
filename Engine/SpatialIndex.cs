using System;
using System.Collections.Generic;
using System.Linq;
namespace LifeSim.Engine;

internal sealed class SpatialIndex
{
    private const double CellSize = 16;
    private readonly Dictionary<(long, long, long), HashSet<Guid>> cells = new();
    private static long Axis(double v) => checked((long)Math.Floor(v / CellSize));
    private static (long,long,long) Cell(Position p) => (Axis(p.X), Axis(p.Y), Axis(p.Z));
    public void Add(Entity e)
    {
        var key = Cell(e.Position);
        if (!cells.TryGetValue(key, out var ids)) cells.Add(key, ids = new());
        ids.Add(e.Id);
    }
    public void Remove(Entity e)
    {
        var key = Cell(e.Position);
        var ids = cells[key]; ids.Remove(e.Id);
        if (ids.Count == 0) cells.Remove(key);
    }
    public void Move(Entity old, Entity next)
    {
        if (Cell(old.Position) == Cell(next.Position)) return;
        Add(next); Remove(old);
    }
    public IEnumerable<Guid> Candidates(Position min, Position max)
    {
        var lo = Cell(min); var hi = Cell(max);
        foreach (var pair in cells)
        {
            var (x,y,z) = pair.Key;
            if (x >= lo.Item1 && x <= hi.Item1 && y >= lo.Item2 && y <= hi.Item2 &&
                z >= lo.Item3 && z <= hi.Item3)
                foreach (var id in pair.Value) yield return id;
        }
    }
    public static void Validate(Position p) { _ = Cell(p); }
}
