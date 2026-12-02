using System;
using System.IO;
using System.Numerics;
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
                host.Start(); world.Move(id, new Position(1, 2, 3));
                var loop = new FixedStepLoop(host);
                if (loop.Advance(TimeSpan.FromMilliseconds(45), 1) != 1 ||
                    loop.Backlog != TimeSpan.FromMilliseconds(25) ||
                    loop.Advance(TimeSpan.Zero, 2) != 1 ||
                    loop.Backlog != TimeSpan.FromMilliseconds(5))
                    throw new InvalidOperationException("Fixed step scheduling failed.");
            }
            world.Rotate(id, new Position(.1,.2,.3));
            var path = Path.Combine(directory, "world.json");
            WorldStore.Save(path, world);
            var loaded = WorldStore.Load(path);
            if (loaded.WorldId != world.WorldId || loaded.Tick != 2 || loaded.Entities.Count != 1 ||
                loaded.Entities[0] != world.Entities[0]) throw new InvalidOperationException("Round trip failed.");
            assets.Validate(loaded);
            using var ppm = new MemoryStream(new byte[]{80,54,10,49,32,49,10,50,53,53,10,10,128,255});
            var texture = PpmImporter.Read(ppm);
            if (texture.Sample(new Vector2(-.5f,1.5f)) != new Vector3(10,128,255)/255f)
                throw new InvalidOperationException("Texture import or repeat sampling failed.");
            var provenance = new ProvenanceCatalog();
            var entry = new AssetProvenance("test.stone","Engine test","generated","test fixture","","");
            provenance.Register(entry);
            using var manifest = new MemoryStream();
            provenance.Write(manifest); manifest.Position=0;
            if (ProvenanceCatalog.Read(manifest).Get(entry.Key)!=entry)
                throw new InvalidOperationException("Asset manifest round trip failed.");
            var visuals = new VisualCatalog(assets);
            var vertices = new[] {
                new MeshVertex(Vector3.Zero, Vector3.UnitZ, Vector2.Zero),
                new MeshVertex(Vector3.UnitX, Vector3.UnitZ, Vector2.UnitX),
                new MeshVertex(Vector3.UnitY, Vector3.UnitZ, Vector2.UnitY)
            };
            var mesh = new MeshData(vertices, new[] {0,1,2});
            var imported = ObjImporter.Read(new StringReader("v 0 0 0\nv 1 0 0\nv 1 1 0\nv 0 1 0\nf -4 -3 -2 -1"));
            if (imported.Indices.Count != 6 || imported.Vertices[0].Normal != Vector3.UnitZ)
                throw new InvalidOperationException("OBJ import failed.");
            visuals.Register(new VisualAsset("test.stone", mesh, new SurfaceMaterial("test.surface", null, null)));
            var camera = new Camera(new Position(1000000000, 0, 0), 0, 0, MathF.PI/3, .1f, 1000);
            if (camera.Relative(new Position(1000000001,0,-2)) != new Vector3(1,0,-2) ||
                Vector3.Transform(new Vector3(0,0,-2), camera.View()).Z >= 0 ||
                camera.Projection(4f/3).M11 <= 0)
                throw new InvalidOperationException("Camera math failed.");
            var input = new InputFrame(new[]{"move"}, new[]{"move"}, Array.Empty<string>(), 2, -1);
            if (!input.Held("move") || !input.Pressed("move") || input.Released("move"))
                throw new InvalidOperationException("Input state failed.");
            var scene = new RenderScene(visuals);
            var frame = scene.Capture(loaded);
            loaded.Move(id, new Position(2,2,3));
            if (frame.Instances.Count != 1 || frame.Instances[0].EntityId != id || frame.Instances[0].Rotation != new Position(.1,.2,.3) ||
                frame.Instances[0].Position != new Position(1,2,3) ||
                scene.Capture(loaded).Instances[0].Position != new Position(2,2,3))
                throw new InvalidOperationException("Render snapshot failed.");
            if (loaded.Query(new Position(0,0,0), new Position(4,4,4)).Count != 1 ||
                !loaded.Remove(id) || loaded.Query(new Position(0,0,0), new Position(4,4,4)).Count != 0)
                throw new InvalidOperationException("Spatial reload/removal failed.");
            Console.WriteLine("Foundation round trip and spatial checks passed.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }
}
