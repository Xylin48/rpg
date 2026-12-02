using System;
using System.Numerics;
namespace LifeSim.Engine;
public static class RenderProbe
{
    public static void Run(string output)
    {
        var assets=new AssetRegistry();
        assets.Register(new AssetDefinition("probe.triangle",new Position(2,2,1),1));
        var visuals=new VisualCatalog(assets);
        var mesh=new MeshData(new[]{
            new MeshVertex(new Vector3(-1,-1,0),Vector3.UnitZ,Vector2.Zero),
            new MeshVertex(new Vector3(1,-1,0),Vector3.UnitZ,Vector2.UnitX),
            new MeshVertex(new Vector3(0,1,0),Vector3.UnitZ,Vector2.UnitY)
        },new[]{0,1,2});
        visuals.Register(new VisualAsset("probe.triangle",mesh,new SurfaceMaterial("probe",null,null)));
        var world=new Simulation(Guid.NewGuid());
        var id=Guid.NewGuid();
        world.Add(new Entity(id,"probe.triangle",new Position(0,0,-3)));
        var scene=new RenderScene(visuals);
        using var renderer=new SoftwareRenderer(320,240,new Camera(new Position(0,0,0),0,0,MathF.PI/3,.1f,100));
        renderer.Draw(scene.Capture(world));
        var near=renderer.DepthAt(160,120);
        if(!float.IsFinite(near)) throw new InvalidOperationException("Visible triangle missing.");
        world.Add(new Entity(Guid.NewGuid(),"probe.triangle",new Position(0,0,-6)));
        renderer.Draw(scene.Capture(world));
        if(renderer.DepthAt(160,120)!=near) throw new InvalidOperationException("Depth ordering failed.");
        renderer.WritePpm(output);
        world.Move(id,new Position(0,0,3));
        renderer.Draw(scene.Capture(world));
        if(renderer.DepthAt(160,120)<=near) throw new InvalidOperationException("Behind-camera clipping failed.");
        Console.WriteLine("Render probe passed.");
    }
}
