using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Geometry;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

internal sealed class SdlLine(SdlEngine engine) : ILine
{
    public float Width { get; set; } = 1;
    public void Begin()
    {
    }
    public void End()
    {
    }
    public void Dispose()
    {
    }
    public void Draw(Vector2[] points, Color color)
    {
        for (int i = 1; i < points.Length; i++)
            engine.DrawLine(points[i - 1], points[i], Width, color);
    }
}
