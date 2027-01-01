using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Functions;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Engine.World;

public class ForegroundLayout : Layout
{
    public override Palette Palette => Engine.RenderForegroundPalette ?? Engine.ForegroundPalette;

    public override ITexture Tilemap => Engine.ForegroundTilemap;

    internal ForegroundLayout(int sceneRowCount, int sceneColCount) : base(sceneRowCount, sceneColCount)
    {
    }

    public override void Render(IRenderTarget target)
    {
    }

    public void Render(int layer)
    {
        RenderGrid(this, layer);
        if (layer == 0 && Visible && DownLayerVisible)
            foreach (var sprite in StaticPoses)
                if (sprite.Alive && sprite.Visible)
                    sprite.Render(Engine);
    }

    internal static void RenderGrid(Layout grid, int layer, int extraX = 0)
    {
        if (!grid.Visible || layer == 0 && !grid.DownLayerVisible || layer == 1 && !grid.UpLayerVisible || grid.Tilemap == null || grid.Palette == null) return;
        var camera = Engine.Camera;
        if (camera == null)
            return;

        Vector offset = (extraX, 0);
        Vector screenLT = camera.LeftTop + offset;
        Vector screenRB = camera.RightBottom + offset;

        Cell start = GetSceneCellFromPos(screenLT);
        Cell end = GetSceneCellFromPos(screenRB);

        for (int col = start.Col; col <= end.Col + 1; col++)
        {
            if (col < 0 || col >= grid.SceneColCount)
                continue;

            for (int row = start.Row; row <= end.Row + 1; row++)
            {
                if (row < 0 || row >= grid.SceneRowCount)
                    continue;

                Scene scene = grid[row, col];
                if (scene != null)
                {
                    var sceneLT = GetSceneLeftTop(row, col);
                    Box sceneBox = GetSceneBoundingBoxFromPos(sceneLT);
                    scene.RenderLayer(layer, grid.Tilemap, grid.Palette, grid.FadingControl, sceneBox - offset);
                }
            }
        }
    }
}