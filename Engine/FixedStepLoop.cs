using System;
namespace LifeSim.Engine;

public sealed class FixedStepLoop
{
    private readonly EngineHost host;
    private long pending;
    public TimeSpan Backlog => TimeSpan.FromTicks(pending);
    public FixedStepLoop(EngineHost host) => this.host = host ?? throw new ArgumentNullException(nameof(host));
    public int Advance(TimeSpan elapsed, int maxSteps)
    {
        if (elapsed < TimeSpan.Zero || maxSteps <= 0) throw new ArgumentOutOfRangeException();
        pending = checked(pending + elapsed.Ticks);
        int count = 0;
        while (pending >= host.Step.Ticks && count < maxSteps)
        {
            host.Tick();
            pending -= host.Step.Ticks;
            count++;
        }
        return count;
    }
}
