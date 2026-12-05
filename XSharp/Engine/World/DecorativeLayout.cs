using XSharp.Engine.Graphics;
using XSharp.Graphics;
namespace XSharp.Engine.World;

/// <summary>Independent non-colliding tile grid with the owner's camera transform.
/// Prepared graphics belong to this grid and are released on level unload/device reload.</summary>
public sealed class DecorativeLayout(string name, bool background, bool aboveActors) : Layout(1, 1)
{
    public string Name { get; } = name;
    public bool Background { get; } = background;
    public bool AboveActors { get; } = aboveActors;
    internal ITexture PreparedTexture { get; set; }
    internal Palette PreparedPalette { get; set; }
    public override ITexture Tilemap => PreparedTexture;
    public override Palette Palette => PreparedPalette;
    public override void Render(IRenderTarget target)
    {
        for (int plane = 0; plane < 2; plane++)
            if (Background) BackgroundLayout.RenderGrid(this, plane); else ForegroundLayout.RenderGrid(this, plane);
    }
    internal void ReleaseGraphics() { PreparedTexture?.Dispose(); PreparedTexture = null; }
}
