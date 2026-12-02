using System;
using System.Collections.Generic;
namespace LifeSim.Engine;

public sealed class InputFrame
{
    private readonly HashSet<string> held, pressed, released;
    public float MouseX { get; }
    public float MouseY { get; }
    public InputFrame(IEnumerable<string> held, IEnumerable<string> pressed, IEnumerable<string> released, float mouseX, float mouseY)
    {
        if (!float.IsFinite(mouseX) || !float.IsFinite(mouseY)) throw new ArgumentException("Invalid pointer delta.");
        this.held = new(held, StringComparer.Ordinal);
        this.pressed = new(pressed, StringComparer.Ordinal);
        this.released = new(released, StringComparer.Ordinal);
        MouseX = mouseX; MouseY = mouseY;
    }
    public bool Held(string action) => held.Contains(action);
    public bool Pressed(string action) => pressed.Contains(action);
    public bool Released(string action) => released.Contains(action);
}
public interface IInputBackend : IDisposable
{
    InputFrame Poll();
}
