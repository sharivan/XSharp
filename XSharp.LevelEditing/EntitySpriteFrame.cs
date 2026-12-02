namespace XSharp.LevelEditing;

/// <summary>CPU-only editor presentation. The pivot is the entity origin within the image.</summary>
public sealed record EntitySpriteFrame(int Width, int Height, double PivotX, double PivotY, uint[] Pixels)
{
    public static EntitySpriteFrame Compose(IEnumerable<(EntitySpriteFrame Frame, double X, double Y)> layers)
    {
        var values = layers.ToArray();
        int left = (int) System.Math.Floor(values.Min(v => v.X - v.Frame.PivotX)), top = (int) System.Math.Floor(values.Min(v => v.Y - v.Frame.PivotY));
        int right = (int) System.Math.Ceiling(values.Max(v => v.X - v.Frame.PivotX + v.Frame.Width)), bottom = (int) System.Math.Ceiling(values.Max(v => v.Y - v.Frame.PivotY + v.Frame.Height));
        int width = right - left, height = bottom - top;
        var pixels = new uint[width * height];
        foreach (var (frame, x, y) in values)
            for (int iy = 0; iy < frame.Height; iy++)
                for (int ix = 0; ix < frame.Width; ix++)
                {
                    uint color = frame.Pixels[iy * frame.Width + ix];
                    if ((color >> 24) != 0)
                        pixels[((int) System.Math.Round(y - frame.PivotY) - top + iy) * width + (int) System.Math.Round(x - frame.PivotX) - left + ix] = color;
                }
        return new(width, height, -left, -top, pixels);
    }
}
