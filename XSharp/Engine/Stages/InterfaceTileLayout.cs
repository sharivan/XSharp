using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;

namespace XSharp.Engine.Stages;

public enum InterfaceTileResources { Custom, GameplayForeground, GameplayBackground }

/// <summary>Menu tile storage uses the very same scenes, blocks, maps and tiles as
/// gameplay. An asset sheet and palette may be prepared during level loading.</summary>
public sealed class InterfaceTileLayout(int sceneRows, int sceneColumns) : Layout(sceneRows, sceneColumns)
{
    public InterfaceTileResources ResourceSource { get; set; }
    public ITexture PreparedTilemap { get; set; }
    public Palette PreparedPalette { get; set; }
    public override Palette Palette => ResourceSource switch
    {
        InterfaceTileResources.GameplayForeground => Engine.ForegroundPalette,
        InterfaceTileResources.GameplayBackground => Engine.BackgroundPalette,
        _ => PreparedPalette
    };
    public override ITexture Tilemap => ResourceSource switch
    {
        InterfaceTileResources.GameplayForeground => Engine.ForegroundTilemap,
        InterfaceTileResources.GameplayBackground => Engine.BackgroundTilemap,
        _ => PreparedTilemap
    };
    public override void Render(IRenderTarget target)
    {
        if (Tilemap == null || Palette == null) return;
        // Grid rendering uses the interface transform, never the gameplay camera.
        for (int row = 0; row < SceneRowCount; row++)
            for (int column = 0; column < SceneColCount; column++)
            {
                var scene = this[row, column];
                if (scene == null) continue;
                if (!scene.Tessellated) scene.Tessellate();
                var box = Functions.GetSceneBoundingBoxFromPos(Functions.GetSceneLeftTop(row, column));
                scene.RenderLayer(0, Tilemap, Palette, FadingControl, box);
                scene.RenderLayer(1, Tilemap, Palette, FadingControl, box);
            }
    }
}
