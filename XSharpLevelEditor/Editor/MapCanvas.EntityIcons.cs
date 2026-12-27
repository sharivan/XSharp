using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    // Match one world cell at ordinary zooms. Bound the screen footprint so points
    // stay selectable on an overview and don't hide the work area at high zoom.
    private int IconPixels => System.Math.Clamp(2 * (int)MathF.Round(8 * Zoom), 16, 40);

    private void DrawPointIcon(ViewportGraphics g, ProjectEntity entity, RectangleF bounds, bool selected)
    {
        var icon = EntityIcons.Get(entity.ClassName, IconPixels);
        g.DrawImage(icon, bounds.X, bounds.Y, bounds.Width, bounds.Height);
        if (!selected) return;
        bounds.Inflate(2 / Zoom, 2 / Zoom);
        using var contrast = new Pen(Color.FromArgb(16, 23, 33), 4 / Zoom);
        using var highlight = new Pen(Color.Yellow, 2 / Zoom);
        g.DrawRectangle(contrast, bounds.X, bounds.Y, bounds.Width, bounds.Height);
        g.DrawRectangle(highlight, bounds.X, bounds.Y, bounds.Width, bounds.Height);
    }

    private void DrawTriggerIcon(ViewportGraphics g, ProjectEntity entity, RectangleF bounds)
    {
        // Leave thin triggers, the center cross and resize handles unobstructed.
        int pixels = System.Math.Min(24, IconPixels);
        float side = pixels / Zoom, inset = 6 / Zoom;
        if (System.Math.Min(bounds.Width, bounds.Height) < 2 * (side + inset)) return;
        g.DrawImage(EntityIcons.Get(entity.ClassName, pixels), bounds.X + inset, bounds.Y + inset, side, side);
    }

    private PointF ConnectionTip(ProjectEntity target, PointF source, PointF center)
    {
        // Relationships are drawn behind entities. Terminate the arrow at the
        // near edge of a point marker so its opaque background can't hide the tip.
        if ((TriggerBounds && CameraPreview.TriggerBounds(target) != null) || EntitySprites?.Get(target, Document!.Project) != null)
            return center;
        float dx = center.X - source.X, dy = center.Y - source.Y;
        float span = MathF.Max(MathF.Abs(dx), MathF.Abs(dy));
        float gap = (IconPixels / 2 + (target.Id == SelectedEntity ? 5 : 1)) / Zoom;
        return span <= gap ? center : new(center.X - dx * gap / span, center.Y - dy * gap / span);
    }
}
