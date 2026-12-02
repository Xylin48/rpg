using System;
using System.Numerics;
namespace LifeSim.Engine;

public sealed record Camera(Position Origin, float Yaw, float Pitch, float FieldOfView, float Near, float Far)
{
    public Matrix4x4 View()
    {
        if (!Origin.IsFinite || !float.IsFinite(Yaw) || !float.IsFinite(Pitch) || Math.Abs(Pitch) >= Math.PI / 2)
            throw new ArgumentException("Invalid camera pose.");
        var forward = new Vector3(MathF.Sin(Yaw)*MathF.Cos(Pitch), MathF.Sin(Pitch), -MathF.Cos(Yaw)*MathF.Cos(Pitch));
        return Matrix4x4.CreateLookAt(Vector3.Zero, forward, Vector3.UnitY);
    }
    public Matrix4x4 Projection(float aspect)
    {
        if (!float.IsFinite(aspect) || aspect <= 0 || !float.IsFinite(FieldOfView) ||
            FieldOfView <= 0 || FieldOfView >= MathF.PI || !float.IsFinite(Near) ||
            !float.IsFinite(Far) || Near <= 0 || Far <= Near) throw new ArgumentException("Invalid camera projection.");
        return Matrix4x4.CreatePerspectiveFieldOfView(FieldOfView, aspect, Near, Far);
    }
    public Vector3 Relative(Position position)
    {
        var v = new Vector3((float)(position.X-Origin.X), (float)(position.Y-Origin.Y), (float)(position.Z-Origin.Z));
        if (!float.IsFinite(v.X) || !float.IsFinite(v.Y) || !float.IsFinite(v.Z)) throw new ArgumentException("Invalid relative position.");
        return v;
    }
}
