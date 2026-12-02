using System;
using System.IO;
using System.Text.Json;
namespace LifeSim.Engine;

public sealed record WorldSnapshot(int Version, Guid WorldId, long Tick, Entity[] Entities);
public static class WorldStore
{
    public static void Save(string path, Simulation world)
    {
        path = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var snapshot = new WorldSnapshot(1, world.WorldId, world.Tick, System.Linq.Enumerable.ToArray(world.Entities));
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
            {
                JsonSerializer.Serialize(stream, snapshot);
                stream.Flush(true);
            }
            File.Move(temp, path, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
    public static Simulation Load(string path)
    {
        using var stream = File.OpenRead(path);
        var snapshot = JsonSerializer.Deserialize<WorldSnapshot>(stream) ?? throw new InvalidDataException("Empty snapshot.");
        if (snapshot.Version != 1 || snapshot.Entities is null) throw new InvalidDataException("Unsupported snapshot.");
        var world = new Simulation(snapshot.WorldId, snapshot.Tick);
        foreach (var entity in snapshot.Entities) world.Add(entity);
        return world;
    }
}
