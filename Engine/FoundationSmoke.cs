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
            var assets = new AssetRegistry();
            assets.Register(new AssetDefinition("test.stone", new Position(1, 1, 1), 2));
            var id = Guid.NewGuid();
            world.Add(new Entity(id, "test.stone", new Position(0, 0, 0)));
            assets.Validate(world);
            world.Move(id, new Position(-17, 0, 0));
            if (world.Query(new Position(-18,-1,-1), new Position(-16,1,1)).Count != 1 ||
                world.Query(new Position(-1,-1,-1), new Position(1,1,1)).Count != 0)
                throw new InvalidOperationException("Spatial movement failed.");
            using (var host = new EngineHost(world, TimeSpan.FromMilliseconds(20)))
            {
                host.Start(); world.Move(id, new Position(1, 2, 3)); host.Tick(); host.Tick();
            }
            var path = Path.Combine(directory, "world.json");
            WorldStore.Save(path, world);
            var loaded = WorldStore.Load(path);
            if (loaded.WorldId != world.WorldId || loaded.Tick != 2 || loaded.Entities.Count != 1 ||
                loaded.Entities[0] != world.Entities[0]) throw new InvalidOperationException("Round trip failed.");
            assets.Validate(loaded);
            if (loaded.Query(new Position(0,0,0), new Position(4,4,4)).Count != 1 ||
                !loaded.Remove(id) || loaded.Query(new Position(0,0,0), new Position(4,4,4)).Count != 0)
                throw new InvalidOperationException("Spatial reload/removal failed.");
            Console.WriteLine("Foundation round trip and spatial checks passed.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
