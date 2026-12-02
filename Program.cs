using LifeSim;
using LifeSim.Engine;

if (args.Length == 2 && args[0] == "--render-probe")
{
    RenderProbe.Run(args[1]);
    return;
}
if (args.Contains("--engine-smoke"))
{
    FoundationSmoke.Run();
    return;
}
Console.WriteLine("Life Sim — engine foundation");
Console.WriteLine("Run with --engine-smoke to exercise the world persistence foundation.");
