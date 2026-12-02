using System;
using System.Collections.Generic;
namespace LifeSim.Engine;

public interface IEngineSystem
{
    void Initialize(Simulation world);
    void Update(Simulation world, TimeSpan step);
    void Shutdown();
}
public sealed class EngineHost : IDisposable
{
    private readonly List<IEngineSystem> systems = new();
    private int initialized;
    private bool started, disposed, faulted;
    public Simulation World { get; }
    public TimeSpan Step { get; }
    public EngineHost(Simulation world, TimeSpan step)
    {
        World = world ?? throw new ArgumentNullException(nameof(world));
        if (step <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(step));
        Step = step;
    }
    public void Register(IEngineSystem system)
    {
        if (started || disposed || faulted) throw new InvalidOperationException();
        ArgumentNullException.ThrowIfNull(system);
        if (systems.Contains(system)) throw new ArgumentException("Already registered.");
        systems.Add(system);
    }
    public void Start()
    {
        if (started || disposed || faulted) throw new InvalidOperationException();
        started = true;
        try { foreach (var system in systems) { system.Initialize(World); initialized++; } }
        catch { faulted = true; throw; }
    }
    public void Tick()
    {
        if (!started || disposed || faulted) throw new InvalidOperationException();
        try { foreach (var system in systems) system.Update(World, Step); World.Advance(); }
        catch { faulted = true; throw; }
    }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        var errors = new List<Exception>();
        while (initialized > 0)
        {
            try { systems[--initialized].Shutdown(); }
            catch (Exception e) { errors.Add(e); }
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }
}
