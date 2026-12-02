using System;
using System.IO;
namespace LifeSim.Engine;
public static class FoundationSmoke
{
    public static void Run()
    {
        var directory = Path.Combine(Path.GetTempPath(), "lifesim-" + Guid.NewGuid().ToString("N"));
        try
        {
            var world = new Simulation(Guid.NewGuid());
            var id = Guid.NewGuid();
            world.Add(new Entity(id, "test.stone", new Position(0, 0, 0)));
            using (var host = new EngineHost(world, TimeSpan.FromMilliseconds(20)))
            {
                host.Start(); world.Move(id, new Position(1, 2, 3)); host.Tick(); host.Tick();
            }
            var path = Path.Combine(directory, "world.json");
            WorldStore.Save(path, world);
            var loaded = WorldStore.Load(path);
            if (loaded.WorldId != world.WorldId || loaded.Tick != 2 || loaded.Entities.Count != 1 ||
                loaded.Entities[0] != world.Entities[0]) throw new InvalidOperationException("Round trip failed.");
            Console.WriteLine("Foundation round trip passed.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
